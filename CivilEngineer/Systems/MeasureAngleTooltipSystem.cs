// <copyright file="MeasureAngleTooltipSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using Game.Rendering;
    using Game.UI.Tooltip;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class MeasureAngleTooltipSystem : TooltipSystemBase
    {
        private MeasureToolSystem m_Ruler = null!;
        private CameraUpdateSystem m_Camera = null!;
        private TooltipGroup m_Group = null!;
        private FloatTooltip m_Angle = null!;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Ruler = World.GetOrCreateSystemManaged<MeasureToolSystem>();
            m_Camera = World.GetOrCreateSystemManaged<CameraUpdateSystem>();
            m_Angle = new FloatTooltip { icon = "Media/Glyphs/Angle.svg", unit = "angle" };
            m_Group = new TooltipGroup
            {
                path = "civilEngineerRulerAngle",
                horizontalAlignment = TooltipGroup.Alignment.Center,
                verticalAlignment = TooltipGroup.Alignment.Center,
                category = TooltipGroup.Category.Network,
            };
            m_Group.children.Add(m_Angle);
        }

        protected override void OnUpdate()
        {
            if (!m_Ruler.TryGetAngleTooltip(out GuideLinesSystem.TooltipInfo info)) return;
            Camera camera = m_Camera.activeCamera;
            if (camera == null) camera = Camera.main;
            if (camera == null) return;
            Vector3 screen = camera.WorldToScreenPoint((Vector3)info.m_Position);
            if (!math.all(math.isfinite((float3)screen)) || screen.z <= 0f
                || screen.x < 0f || screen.x > Screen.width || screen.y < 0f || screen.y > Screen.height) return;
            m_Group.position = new float2(screen.x, Screen.height - screen.y);
            m_Group.SetChildrenChanged();
            m_Angle.value = info.m_Value;
            AddGroup(m_Group);
        }
    }
}
