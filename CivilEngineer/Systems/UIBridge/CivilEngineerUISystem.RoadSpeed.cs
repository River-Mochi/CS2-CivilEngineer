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
        // Match ASL's nominal km/h for both prefab and live lane speeds.
        private const float kNominalKmhPerSpeedUnit = 1.8f;
        private const int kMaxSpeedLanes = 128;

        private ToolRaycastSystem m_RoadSpeedRaycast = null!;
        private ValueBinding<bool> m_ShowRoadSpeed = null!;
        private ValueBinding<bool> m_ShowRoadDirection = null!;
        private ValueBinding<string> m_RoadSpeed = null!;
        private float m_RoadSpeedNextRead;

        private void RegisterRoadSpeedBindings()
        {
            m_RoadSpeedRaycast = World.GetOrCreateSystemManaged<ToolRaycastSystem>();
            m_ShowRoadSpeed = AddValueBinding("ShowRoadSpeed", Mod.Settings?.ShowRoadSpeed ?? true);
            m_ShowRoadDirection = AddValueBinding("ShowRoadDirection", Mod.Settings?.ShowRoadDirection ?? true);
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetShowRoadDirection", SetShowRoadDirection));
            m_RoadSpeed = AddValueBinding("RoadSpeed", string.Empty);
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

        private void UpdateRoadSpeed()
        {
            UpdateIfChanged(m_ShowRoadDirection, Mod.Settings?.ShowRoadDirection ?? true);
            bool show = Mod.Settings?.ShowRoadSpeed ?? true;
            UpdateIfChanged(m_ShowRoadSpeed, show);
            if (!show || !IsPanelVisible() || m_RoadMeasurementToolSystem?.activeTool is not NetToolSystem netTool)
            {
                m_RoadSpeedNextRead = 0f;
                UpdateIfChanged(m_RoadSpeed, string.Empty);
                return;
            }

            float now = UnityEngine.Time.unscaledTime;
            if (now < m_RoadSpeedNextRead) return;
            m_RoadSpeedNextRead = now + 0.15f;

            float2 range = default;
            if (netTool.actualMode == NetToolSystem.Mode.Replace)
            {
                // Inspect the original edge under the cursor, not the replacement preview.
                if (!InputManager.instance.mouseOverUI && m_RoadSpeedRaycast.GetRaycastResult(out RaycastResult hit))
                {
                    Entity edge = EntityManager.HasComponent<Edge>(hit.m_Hit.m_HitEntity) ? hit.m_Hit.m_HitEntity : hit.m_Owner;
                    if (EntityManager.HasComponent<Temp>(edge))
                        edge = EntityManager.GetComponentData<Temp>(edge).m_Original;
                    range = ReadLiveRoadSpeed(edge);
                }
            }
            else
            {
                float speed = ReadSelectedRoadSpeed(netTool);
                range = new float2(speed);
            }

            if (!math.all(math.isfinite(range)) || range.x <= 0f)
            {
                UpdateIfChanged(m_RoadSpeed, string.Empty);
                return;
            }

            range *= kNominalKmhPerSpeedUnit;
            UpdateIfChanged(m_RoadSpeed, string.Concat(
                range.x.ToString("R", CultureInfo.InvariantCulture), "|",
                range.y.ToString("R", CultureInfo.InvariantCulture)));
        }

        private float ReadSelectedRoadSpeed(NetToolSystem netTool)
        {
            if (m_RoadEngineerPrefabs == null || netTool.GetPrefab() is not NetGeometryPrefab prefab
                || !m_RoadEngineerPrefabs.TryGetEntity(prefab, out Entity entity))
            {
                return 0f;
            }

            if (netTool.elevation < 0f && EntityManager.HasComponent<PlaceableNetData>(entity))
            {
                Entity underground = EntityManager.GetComponentData<PlaceableNetData>(entity).m_UndergroundPrefab;
                if (underground != Entity.Null) entity = underground;
            }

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
