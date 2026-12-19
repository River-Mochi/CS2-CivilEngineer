// <copyright file="CivilEngineerUISystem.RoadSpeed.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.UI
{
    using System.Globalization;
    using Colossal.UI.Binding;
    using Game.Common;
    using Game.Input;
    using Game.Net;
    using Game.Prefabs;
    using Game.Tools;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class CivilEngineerUISystem
    {
        // Match ASL's normal display (not its optional double-speed display).
        // Game simulation units convert at 3.6; CEN intentionally uses half that
        // for player-facing nominal speeds and prefab design-speed proxies.
        // Live lane overrides affect the speed display, not the design reference.
        private const float kNominalKmhPerSpeedUnit = 1.8f;
        private const int kMaxSpeedLanes = 128;

        private ToolRaycastSystem m_RoadSpeedRaycast = null!;
        private ValueBinding<bool> m_ShowRoadSpeed = null!;
        private ValueBinding<bool> m_ShowRoadDirection = null!;
        private ValueBinding<string> m_RoadSpeed = null!;
        private float m_RoadSpeedNextRead;
        private ValueBinding<bool> m_ShowReplaceSpeed = null!;
        private ValueBinding<string> m_ReplaceSpeedMarker = null!;
        private ValueBinding<int> m_SpeedDisplayUnits = null!;

        private void RegisterRoadSpeedBindings()
        {
            m_RoadSpeedRaycast = World.GetOrCreateSystemManaged<ToolRaycastSystem>();
            m_ShowRoadSpeed = AddValueBinding("ShowRoadSpeed", Mod.Settings?.ShowRoadSpeed ?? true);
            m_ShowRoadDirection = AddValueBinding("ShowRoadDirection", Mod.Settings?.ShowRoadDirection ?? true);
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetShowRoadDirection", SetShowRoadDirection));
            m_RoadSpeed = AddValueBinding("RoadSpeed", string.Empty);
            m_ShowReplaceSpeed = AddValueBinding("ShowReplaceSpeed", Mod.Settings?.ShowReplaceSpeed ?? true);
            m_ReplaceSpeedMarker = AddValueBinding("ReplaceSpeedMarker", string.Empty);
            m_SpeedDisplayUnits = AddValueBinding("SpeedDisplayUnits", Mod.Settings?.SpeedDisplayUnits ?? 0);
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetSpeedDisplayUnits", SetSpeedDisplayUnits));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetShowReplaceSpeed", SetShowReplaceSpeed));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetShowRoadSpeed", SetShowRoadSpeed));
        }

        private void SetShowRoadSpeed(bool show)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.ShowRoadSpeed == show) return;
            settings.ShowRoadSpeed = show;
            settings.ApplyAndSave();
            UpdateIfChanged(m_ShowRoadSpeed, show);
        }

        private void SetShowRoadDirection(bool show)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.ShowRoadDirection == show) return;
            settings.ShowRoadDirection = show;
            settings.ApplyAndSave();
            UpdateIfChanged(m_ShowRoadDirection, show);
        }

        private void SetShowReplaceSpeed(bool show)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.ShowReplaceSpeed == show) return;
            settings.ShowReplaceSpeed = show;
            settings.ApplyAndSave();
            UpdateIfChanged(m_ShowReplaceSpeed, show);
            if (!show) UpdateIfChanged(m_ReplaceSpeedMarker, string.Empty);
        }

        private void UpdateRoadSpeed()
        {
            UpdateIfChanged(m_ShowRoadDirection, Mod.Settings?.ShowRoadDirection ?? true);
            bool show = Mod.Settings?.ShowRoadSpeed ?? true;
            bool marker = Mod.Settings?.ShowReplaceSpeed ?? true;
            UpdateIfChanged(m_ShowRoadSpeed, show);
            UpdateIfChanged(m_ShowReplaceSpeed, marker);
            UpdateIfChanged(m_SpeedDisplayUnits, Mod.Settings?.SpeedDisplayUnits ?? 0);
            if (m_RoadMeasurementToolSystem?.activeTool is not NetToolSystem netTool)
            {
                m_RoadSpeedNextRead = 0f;
                UpdateIfChanged(m_RoadSpeed, string.Empty);
                UpdateIfChanged(m_ReplaceSpeedMarker, string.Empty);
                return;
            }

            float now = UnityEngine.Time.unscaledTime;
            if (!show || !IsPanelVisible())
            {
                m_RoadSpeedNextRead = 0f;
                UpdateIfChanged(m_RoadSpeed, string.Empty);
            }
            else if (now >= m_RoadSpeedNextRead)
            {
                m_RoadSpeedNextRead = now + 0.15f;
                UpdateIfChanged(m_RoadSpeed, FormatSpeedRange(new float2(ReadSelectedRoadSpeed(netTool))));
            }

            string markerValue = string.Empty;
            if (marker && netTool.actualMode == NetToolSystem.Mode.Replace
                && !InputManager.instance.mouseOverUI && m_RoadSpeedRaycast.GetRaycastResult(out RaycastResult hit))
            {
                Entity edge = EntityManager.HasComponent<Edge>(hit.m_Hit.m_HitEntity) ? hit.m_Hit.m_HitEntity : hit.m_Owner;
                if (EntityManager.HasComponent<Temp>(edge))
                    edge = EntityManager.GetComponentData<Temp>(edge).m_Original;

                string speed = FormatSpeedRange(ReadLiveRoadSpeed(edge));
                UnityEngine.Camera camera = UnityEngine.Camera.main;
                if (speed.Length > 0 && camera != null && EntityManager.HasComponent<Game.Net.Curve>(edge))
                {
                    Game.Net.Curve curve = EntityManager.GetComponentData<Game.Net.Curve>(edge);
                    float3 position = Colossal.Mathematics.MathUtils.Position(curve.m_Bezier, 0.5f);
                    position.y += 0.8f;
                    UnityEngine.Vector3 viewport = camera.WorldToViewportPoint(position);
                    if (viewport.z > 0f && viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f)
                    {
                        // Project a small world-space span to keep the marker unobtrusive as the camera zooms out.
                        UnityEngine.Vector3 projected = camera.WorldToViewportPoint((UnityEngine.Vector3)position + camera.transform.right * 2f);
                        float size = math.clamp(math.abs(projected.x - viewport.x) * camera.aspect * 1000f, 30f, 36f);
                        float replacement = ReadSelectedRoadSpeed(netTool) * kNominalKmhPerSpeedUnit;
                        if (!math.isfinite(replacement) || replacement <= 0f) replacement = 0f;
                        markerValue = string.Concat(speed, "|", viewport.x.ToString("R", CultureInfo.InvariantCulture),
                            "|", (1f - viewport.y).ToString("R", CultureInfo.InvariantCulture),
                            "|", size.ToString("R", CultureInfo.InvariantCulture),
                            "|", replacement.ToString("R", CultureInfo.InvariantCulture));
                    }
                }
            }
            UpdateIfChanged(m_ReplaceSpeedMarker, markerValue);
        }

        private void SetSpeedDisplayUnits(int units)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || units < 0 || units > 2 || settings.SpeedDisplayUnits == units) return;
            settings.SpeedDisplayUnits = units;
            UpdateIfChanged(m_SpeedDisplayUnits, units);
            settings.ApplyAndSave();
        }

        private static string FormatSpeedRange(float2 range)
        {
            if (!math.all(math.isfinite(range)) || range.x <= 0f || range.y < range.x) return string.Empty;
            range *= kNominalKmhPerSpeedUnit;
            return string.Concat(range.x.ToString("R", CultureInfo.InvariantCulture), "|",
                range.y.ToString("R", CultureInfo.InvariantCulture));
        }

        private bool TryGetSelectedNetworkEntity(NetToolSystem netTool, out Entity entity)
        {
            entity = Entity.Null;
            if (m_RoadEngineerPrefabs == null || netTool.GetPrefab() is not NetGeometryPrefab prefab
                || !m_RoadEngineerPrefabs.TryGetEntity(prefab, out entity))
                return false;

            if (netTool.elevation < 0f && EntityManager.HasComponent<PlaceableNetData>(entity))
            {
                Entity underground = EntityManager.GetComponentData<PlaceableNetData>(entity).m_UndergroundPrefab;
                if (underground != Entity.Null) entity = underground;
            }
            return entity != Entity.Null && EntityManager.Exists(entity);
        }

        private float ReadSelectedRoadSpeed(NetToolSystem netTool)
        {
            if (!TryGetSelectedNetworkEntity(netTool, out Entity entity)) return 0f;

            if (EntityManager.HasComponent<RoadData>(entity))
                return EntityManager.GetComponentData<RoadData>(entity).m_SpeedLimit;
            if (EntityManager.HasComponent<TrackData>(entity))
                return EntityManager.GetComponentData<TrackData>(entity).m_SpeedLimit;
            return 0f;
        }

        private float2 ReadLiveRoadSpeed(Entity edge)
        {
            if (!EntityManager.HasComponent<Edge>(edge) || EntityManager.HasComponent<Deleted>(edge)
                || EntityManager.HasComponent<Temp>(edge) || !EntityManager.HasComponent<PrefabRef>(edge)
                || !EntityManager.HasBuffer<Game.Net.SubLane>(edge))
            {
                return default;
            }

            Entity prefab = EntityManager.GetComponentData<PrefabRef>(edge).m_Prefab;
            bool road = EntityManager.HasComponent<RoadData>(prefab);
            if (!road && !EntityManager.HasComponent<TrackData>(prefab)) return default;

            DynamicBuffer<Game.Net.SubLane> lanes = EntityManager.GetBuffer<Game.Net.SubLane>(edge, true);
            if (lanes.Length > kMaxSpeedLanes) return default;

            float min = float.MaxValue;
            float max = 0f;
            for (int i = 0; i < lanes.Length; i++)
            {
                Entity lane = lanes[i].m_SubLane;
                if (EntityManager.HasComponent<Deleted>(lane) || !EntityManager.HasComponent<EdgeLane>(lane)) continue;

                float speed;
                if (road && EntityManager.HasComponent<Game.Net.CarLane>(lane))
                {
                    Game.Net.CarLane car = EntityManager.GetComponentData<Game.Net.CarLane>(lane);
                    const CarLaneFlags kExcluded = CarLaneFlags.Unsafe | CarLaneFlags.SideConnection;
                    if ((car.m_Flags & kExcluded) != 0) continue;
                    speed = car.m_SpeedLimit;
                }
                else if (!road && EntityManager.HasComponent<Game.Net.TrackLane>(lane))
                {
                    speed = EntityManager.GetComponentData<Game.Net.TrackLane>(lane).m_SpeedLimit;
                }
                else continue;

                if (!math.isfinite(speed) || speed <= 0f) continue;
                min = math.min(min, speed);
                max = math.max(max, speed);
            }
            return max > 0f ? new float2(min, max) : default;
        }
    }
}
