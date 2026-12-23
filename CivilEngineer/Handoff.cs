// <copyright file="Handoff.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer
{
    using System;
    using System.Reflection;
    using CS2Shared.RiverMochi;
    using UnityEngine;

    // Explicit ownership handshake with the matching HC build, outside tooltip hot paths.
    // No compile-time HC reference. An older HC cannot accidentally run two filters.
    // The third callback toggles the main panel; legacy bridge parameter names are retained.
    internal static class Handoff
    {
        private static MethodInfo? s_Release;
        private static MethodInfo? s_GetArcColor;
        private static MethodInfo? s_SetArcColor;
        private static float s_NextAttempt;
        private static bool s_WarnedMissing;
        private static bool s_WarnedIncompatible;

        internal enum DependencyStatus
        {
            Missing,
            Incompatible,
            Ready,
        }

        internal static DependencyStatus Status
        {
            get
            {
                if (Acquired) return DependencyStatus.Ready;
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (assembly.GetName().Name == "HoverColors")
                        return DependencyStatus.Incompatible;
                }
                return DependencyStatus.Missing;
            }
        }
        public static bool Acquired { get; private set; }

        internal static bool TryAcquire(Func<bool> isClutterEnabled, Action toggleClutter, Action openSettings, Func<bool> panelVisible)
        {
            if (Acquired) return true;
            float now = Time.unscaledTime;
            if (now < s_NextAttempt) return false;
            s_NextAttempt = now + 2f;
            bool foundHC = false;
            try
            {
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (assembly.GetName().Name != "HoverColors") continue;
                    foundHC = true;
                    Type? type = assembly.GetType("HoverColors.RoadEngineerBridge");
                    MethodInfo? claim = type?.GetMethod("TryClaimWithPanelState", BindingFlags.Public | BindingFlags.Static);
                    bool hasPanelState = claim != null;
                    claim ??= type?.GetMethod("TryClaim", BindingFlags.Public | BindingFlags.Static);
                    MethodInfo? release = type?.GetMethod("Release", BindingFlags.Public | BindingFlags.Static);
                    if (claim == null || release == null) continue;
                    object[] args = hasPanelState
                        ? new object[] { isClutterEnabled, toggleClutter, openSettings, panelVisible }
                        : new object[] { isClutterEnabled, toggleClutter, openSettings };
                    if (claim.Invoke(null, args) is true)
                    {
                        s_Release = release;
                        s_GetArcColor = type?.GetMethod("GetArcColor", BindingFlags.Public | BindingFlags.Static);
                        s_SetArcColor = type?.GetMethod("SetArcColor", BindingFlags.Public | BindingFlags.Static);
                        Acquired = true;
                        LogUtils.Info("[CIV] Acquired engineering tooltip ownership from HC.");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!s_WarnedIncompatible)
                {
                    s_WarnedIncompatible = true;
                    LogUtils.Warn("[CIV] Incompatible Hover Colors version detected. Update Hover Colors and restart to use Civil Engineer.", ex);
                }
                return false;
            }
            if (foundHC && !s_WarnedIncompatible)
            {
                s_WarnedIncompatible = true;
                LogUtils.Warn("[CIV] Incompatible Hover Colors version detected. Update Hover Colors and restart to use Civil Engineer.");
            }
            else if (!foundHC && !s_WarnedMissing)
            {
                s_WarnedMissing = true;
                LogUtils.Warn("[CIV] Hover Colors is not installed. Civil Engineer cannot run. Install the required Hover Colors mod and restart the game.");
            }
            return false;
        }

        internal static float[]? GetArcColor()
        {
            try { return s_GetArcColor?.Invoke(null, null) as float[]; }
            catch (Exception ex) { LogUtils.WarnOnce("arc-read", () => "[CIV] Arc preset read failed: " + ex.Message, ex); return null; }
        }

        internal static void SetArcColor(float r, float g, float b)
        {
            try { s_SetArcColor?.Invoke(null, new object[] { r, g, b }); }
            catch (Exception ex) { LogUtils.WarnOnce("arc-write", () => "[CIV] Arc preset restore failed: " + ex.Message, ex); }
        }

        internal static void Release()
        {
            try { s_Release?.Invoke(null, null); }
            catch (Exception ex) { LogUtils.Warn("[CIV] HC handoff release failed.", ex); }
            finally
            {
                Acquired = false;
                s_Release = null;
                s_GetArcColor = null;
                s_SetArcColor = null;
                s_NextAttempt = 0f;
                s_WarnedMissing = false;
                s_WarnedIncompatible = false;
            }
        }
    }
}
