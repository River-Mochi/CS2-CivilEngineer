// <copyright file="RoadAngleTooltipFilterSystem.Glide.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Bound movement when displaced labels return.

namespace RoadRailEngineer.Systems
{
    using Unity.Mathematics;

    public partial class RoadAngleTooltipFilterSystem
    {
        internal static bool SmoothRecovery => Mod.Settings?.RoadSmoothRecovery ?? true;

        // Smooth Glide is a responsive placement tool, not an animation.
        // Constant velocity, bounded per-update travel, and a small final
        // snap: no exponential tail or acceleration near the destination.
        private const float kGlideSpeed = 420f;
        private const float kGlideMaxStep = 12f;
        private const float kGlideSnapDistance = 6f;
        private const float kCursorClearance = 4f;
        private const float kCursorGlideSpeed = 540f;
        private const float kCursorGlideMaxStep = 18f;
        private const float kCursorSnapDistance = 12f;
        private bool m_CursorRecoveryBlockedLogged;

        private static float RecoveryStep(float distance, float scale)
        {
            if (distance <= 0f) return 0f;
            if (distance <= kGlideSnapDistance * scale) return distance;
            float dt = math.clamp(UnityEngine.Time.unscaledDeltaTime, 0f, 0.05f);
            float step = math.min(kGlideMaxStep, kGlideSpeed * dt) * scale;
            return math.min(distance, step);
        }
    }
}
