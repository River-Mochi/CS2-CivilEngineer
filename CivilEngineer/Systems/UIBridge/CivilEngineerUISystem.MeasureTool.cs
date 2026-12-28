// <copyright file="CivilEngineerUISystem.MeasureTool.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.UI
{
    using System.Globalization;
    using System.Text;
    using CivilEngineer.Systems;
    using Colossal.UI.Binding;
    using Game;
    using Unity.Mathematics;

    public partial class CivilEngineerUISystem
    {
        private MeasureToolSystem m_MeasureTool = null!;
        private Game.Rendering.CameraUpdateSystem m_MeasureCamera = null!;
        private ValueBinding<bool> m_MeasureActive = null!;
        private ValueBinding<bool> m_RulerPanelOpen = null!;
        private ValueBinding<bool> m_RulerSettingsOpen = null!;
        private ValueBinding<int> m_MeasureState = null!;
        private ValueBinding<string> m_MeasureDistance = null!;
        private ValueBinding<string> m_MeasureLabels = null!;
        private ValueBinding<int> m_MeasurePointCount = null!;
        private ValueBinding<bool> m_MeasureClosed = null!;
        private ValueBinding<bool> m_SurfaceBrushActive = null!;
        private ValueBinding<string> m_SurfaceBrushStatus = null!;
        private ValueBinding<bool> m_CanFillSurface = null!;
        private ValueBinding<string> m_SurfaceFillFeedback = null!;
        private ValueBinding<string> m_MeasureArea = null!;
        private ValueBinding<bool> m_MeasureSurface = null!;
        private ValueBinding<bool> m_MeasureSnapNodes = null!;
        private ValueBinding<bool> m_MeasureSegmentSlopes = null!;
        private ValueBinding<bool> m_MeasureExtraHints = null!;
        private ValueBinding<bool> m_HideAreaMouseHints = null!;
        private ValueBinding<bool> m_MeasureLiveAngle = null!;
        private ValueBinding<bool> m_MeasureFollowNetwork = null!;
        private ValueBinding<bool> m_MeasureCurvedBoundary = null!;
        private ValueBinding<float> m_MeasureLineR = null!;
        private ValueBinding<float> m_MeasureLineG = null!;
        private ValueBinding<float> m_MeasureLineB = null!;
        private ValueBinding<float> m_MeasureLineWidth = null!;
        private ValueBinding<int> m_MeasurePointPercent = null!;
        private ValueBinding<bool> m_MeasureGeometryScaleWithZoom = null!;
        private ValueBinding<float> m_MeasureTextR = null!;
        private ValueBinding<float> m_MeasureTextG = null!;
        private ValueBinding<float> m_MeasureTextB = null!;
        private ValueBinding<int> m_MeasureTextPercent = null!;
        private ValueBinding<float> m_MeasureBackgroundR = null!;
        private ValueBinding<float> m_MeasureBackgroundG = null!;
        private ValueBinding<float> m_MeasureBackgroundB = null!;
        private ValueBinding<float> m_MeasureBackgroundA = null!;
        private ValueBinding<float> m_MeasureZoomScale = null!;
        private float m_MeasureStyleChangeTime;
        private readonly StringBuilder m_MeasureLabelText = new(1024);

        private void RegisterMeasureBindings()
        {
            m_MeasureTool = World.GetOrCreateSystemManaged<MeasureToolSystem>();
            m_MeasureCamera = World.GetOrCreateSystemManaged<Game.Rendering.CameraUpdateSystem>();
            m_MeasureActive = AddValueBinding("MeasureActive", false);
            m_RulerPanelOpen = AddValueBinding("RulerPanelOpen", false);
            m_RulerSettingsOpen = AddValueBinding("RulerSettingsOpen", Mod.Settings?.RulerSettingsExpanded ?? true);
            m_MeasureZoomScale = AddValueBinding("MeasureZoomScale", 1f);
            RegisterAreaMeasureBindings();
            m_MeasureState = AddValueBinding("MeasureState", 0);
            m_MeasureDistance = AddValueBinding("MeasureDistance", string.Empty);
            m_MeasureLabels = AddValueBinding("MeasureLabels", string.Empty);
            m_MeasurePointCount = AddValueBinding("MeasurePointCount", 0);
            AddValueBinding("MeasureMaxPoints", MeasureToolSystem.kMaxPoints);
            m_MeasureClosed = AddValueBinding("MeasureClosed", false);
            m_SurfaceBrushActive = AddValueBinding("SurfaceBrushActive", false);
            m_SurfaceBrushStatus = AddValueBinding("SurfaceBrushStatus", string.Empty);
            m_CanFillSurface = AddValueBinding("CanFillSurface", false);
            m_SurfaceFillFeedback = AddValueBinding("SurfaceFillFeedback", string.Empty);
            m_MeasureArea = AddValueBinding("MeasureArea", string.Empty);
            m_MeasureSurface = AddValueBinding("MeasureSurface", Mod.Settings?.MeasureSurface ?? true);
            m_MeasureSnapNodes = AddValueBinding("MeasureSnapNodes", Mod.Settings?.MeasureSnapNodes ?? true);
            m_MeasureSegmentSlopes = AddValueBinding("MeasureSegmentSlopes", Mod.Settings?.MeasureSegmentSlopes ?? false);
            m_MeasureExtraHints = AddValueBinding("MeasureExtraHints", Mod.Settings?.MeasureExtraHints ?? true);
            m_HideAreaMouseHints = AddValueBinding("HideAreaMouseHints", Mod.Settings?.HideAreaMouseHints ?? false);
            m_MeasureLiveAngle = AddValueBinding("MeasureLiveAngle", Mod.Settings?.MeasureLiveAngle ?? false);
            m_MeasureFollowNetwork = AddValueBinding("MeasureFollowNetwork", Mod.Settings?.MeasureFollowNetwork ?? true);
            m_MeasureCurvedBoundary = AddValueBinding("MeasureCurvedBoundary", false);
            m_MeasureLineR = AddValueBinding("MeasureLineR", Mod.Settings?.MeasureLineR ?? CivilEngineerSettings.kDefaultMeasureLineR);
            m_MeasureLineG = AddValueBinding("MeasureLineG", Mod.Settings?.MeasureLineG ?? CivilEngineerSettings.kDefaultMeasureLineG);
            m_MeasureLineB = AddValueBinding("MeasureLineB", Mod.Settings?.MeasureLineB ?? CivilEngineerSettings.kDefaultMeasureLineB);
            m_MeasureLineWidth = AddValueBinding("MeasureLineWidth", Mod.Settings?.MeasureLineWidth ?? CivilEngineerSettings.kDefaultMeasureLineWidth);
            m_MeasurePointPercent = AddValueBinding("MeasurePointPercent", Mod.Settings?.MeasurePointPercent ?? 100);
            m_MeasureGeometryScaleWithZoom = AddValueBinding("MeasureGeometryScaleWithZoom", Mod.Settings?.MeasureGeometryScaleWithZoom ?? true);
            m_MeasureTextR = AddValueBinding("MeasureTextR", Mod.Settings?.MeasureTextR ?? 1f);
            m_MeasureTextG = AddValueBinding("MeasureTextG", Mod.Settings?.MeasureTextG ?? 227f / 255f);
            m_MeasureTextB = AddValueBinding("MeasureTextB", Mod.Settings?.MeasureTextB ?? 74f / 255f);
            m_MeasureTextPercent = AddValueBinding("MeasureTextPercent", Mod.Settings?.MeasureTextPercent ?? 120);
            m_MeasureBackgroundR = AddValueBinding("MeasureBackgroundR", Mod.Settings?.MeasureBackgroundR ?? 0.06f);
            m_MeasureBackgroundG = AddValueBinding("MeasureBackgroundG", Mod.Settings?.MeasureBackgroundG ?? 0.08f);
            m_MeasureBackgroundB = AddValueBinding("MeasureBackgroundB", Mod.Settings?.MeasureBackgroundB ?? 0.10f);
            m_MeasureBackgroundA = AddValueBinding("MeasureBackgroundA", Mod.Settings?.MeasureBackgroundA ?? 0f);
            AddBinding(new TriggerBinding<float, float, float>(Mod.ModId, "SetMeasureTextColor", SetMeasureTextColor));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetMeasureBackgroundColor", SetMeasureBackgroundColor));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetMeasureTextPercent", SetMeasureTextPercent));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetMeasureTextStyle", ResetMeasureTextStyle));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetMeasureBackgroundColor", ResetMeasureBackgroundColor));
            AddBinding(new TriggerBinding<float, float, float>(Mod.ModId, "SetMeasureLineColor", SetMeasureLineColor));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetMeasureLineWidthPercent", SetMeasureLineWidthPercent));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetMeasurePointPercent", SetMeasurePointPercent));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetMeasureGeometryScaleWithZoom", SetMeasureGeometryScaleWithZoom));
            AddBinding(new TriggerBinding(Mod.ModId, "SaveMeasureLineStyle", SaveMeasureLineStyle));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetMeasureLineColor", ResetMeasureLineColor));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "ToggleMeasureOption", ToggleMeasureOption));
            AddBinding(new TriggerBinding(Mod.ModId, "FinishMeasure", () => { if (m_RulerOpen && !m_MeasureTool.BrushMode) m_MeasureTool.Finish(); }));
            AddBinding(new TriggerBinding(Mod.ModId, "UndoMeasure", () => { if (m_RulerOpen && !m_MeasureTool.BrushMode) m_MeasureTool.Undo(); }));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SelectPainterSurface", SelectPainterSurface));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "StartSurfaceBrush", StartSurfaceBrush));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetSurfaceBrushSize", diameter => m_MeasureTool.SetBrushSize(diameter)));
            AddBinding(new TriggerBinding(Mod.ModId, "ClearSurfaceBrush", () => m_MeasureTool.ClearBrush()));
            AddBinding(new TriggerBinding(Mod.ModId, "StopSurfaceBrush", () => m_MeasureTool.StopBrush()));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "FillSurface", material =>
            {
                if (m_RulerOpen && Handoff.Acquired) m_MeasureTool.RequestSurfaceFill(material);
            }));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRulerSettingsOpen", SetRulerSettingsPreference));
            AddBinding(new TriggerBinding(Mod.ModId, "ResumeMeasure", ResumeMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ClearMeasure", ClearMeasure));
        }

        private void ToggleMeasureOption(int option)
        {
            if (Mod.Settings == null) return;
            if (!m_RulerOpen) return;
            switch (option)
            {
                case 0: Mod.Settings.MeasureSurface = !Mod.Settings.MeasureSurface; break;
                case 1: Mod.Settings.MeasureSnapNodes = !Mod.Settings.MeasureSnapNodes; break;
                case 2: Mod.Settings.MeasureSegmentSlopes = !Mod.Settings.MeasureSegmentSlopes; break;
                case 4: Mod.Settings.MeasureLiveAngle = !Mod.Settings.MeasureLiveAngle; break;
                case 5:
                    if (!Mod.Settings.MeasureSurface || !Mod.Settings.MeasureSnapNodes) return;
                    Mod.Settings.MeasureFollowNetwork = !Mod.Settings.MeasureFollowNetwork;
                    break;
                case 7: Mod.Settings.MeasureExtraHints = !Mod.Settings.MeasureExtraHints; break;
                case 6: Mod.Settings.AreaEdgeLengths = !Mod.Settings.AreaEdgeLengths; break;
                case 8: Mod.Settings.AreaTotals = !Mod.Settings.AreaTotals; break;
                case 9: Mod.Settings.HideAreaMouseHints = !Mod.Settings.HideAreaMouseHints; break;
                default: return;
            }
            Mod.Settings.ApplyAndSave();
        }

        private void SetRulerSettingsPreference(bool open)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !m_RulerOpen) return;
            if (settings.RulerSettingsExpanded != open)
            {
                settings.RulerSettingsExpanded = open;
                settings.ApplyAndSave();
            }
            UpdateIfChanged(m_RulerSettingsOpen, open);
        }

        private void MarkMeasureAppearanceDirty()
        {
            Mod.Settings?.MarkAppearanceSavePending();
            m_MeasureStyleChangeTime = UnityEngine.Time.unscaledTime;
        }

        private void SetMeasureTextColor(float r, float g, float b)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !m_RulerOpen || !math.all(math.isfinite(new float3(r, g, b)))) return;
            settings.MeasureTextR = math.saturate(r);
            settings.MeasureTextG = math.saturate(g);
            settings.MeasureTextB = math.saturate(b);
            MarkMeasureAppearanceDirty();
        }

        private void SetMeasureBackgroundColor(float r, float g, float b, float a)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !m_RulerOpen || !math.all(math.isfinite(new float4(r, g, b, a)))) return;
            settings.MeasureBackgroundR = math.saturate(r);
            settings.MeasureBackgroundG = math.saturate(g);
            settings.MeasureBackgroundB = math.saturate(b);
            settings.MeasureBackgroundA = math.saturate(a);
            MarkMeasureAppearanceDirty();
        }

        private void SetMeasureTextPercent(int percent)
        {
            if (Mod.Settings == null || !m_RulerOpen) return;
            percent = math.clamp(percent, 70, 200);
            if (Mod.Settings.MeasureTextPercent == percent) return;
            Mod.Settings.MeasureTextPercent = percent;
            Mod.Settings.ApplyAndSave();
        }

        private void ResetMeasureTextStyle()
        {
            if (Mod.Settings == null || !m_RulerOpen) return;
            Mod.Settings.ResetMeasureTextStyle();
            Mod.Settings.ApplyAndSave();
        }

        private void ResetMeasureBackgroundColor()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !m_RulerOpen) return;
            settings.ResetMeasureBackgroundStyle();
            settings.ApplyAndSave();
        }

        private void SetMeasureLineColor(float r, float g, float b)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !m_RulerOpen
                || !math.isfinite(r) || !math.isfinite(g) || !math.isfinite(b)) return;
            settings.MeasureLineR = math.saturate(r);
            settings.MeasureLineG = math.saturate(g);
            settings.MeasureLineB = math.saturate(b);
            MarkMeasureAppearanceDirty();
        }

        private void SetMeasureLineWidthPercent(int percent)
        {
            if (Mod.Settings == null || !m_RulerOpen) return;
            float width = CivilEngineerSettings.kDefaultMeasureLineWidth * (math.clamp(percent, 10, 300) / 100f);
            if (ApproxEqual(Mod.Settings.MeasureLineWidth, width)) return;
            Mod.Settings.MeasureLineWidth = width;
            Mod.Settings.ApplyAndSave();
        }

        private void SetMeasurePointPercent(int percent)
        {
            if (Mod.Settings == null || !m_RulerOpen) return;
            percent = math.clamp(percent, 0, 300);
            if (Mod.Settings.MeasurePointPercent == percent) return;
            Mod.Settings.MeasurePointPercent = percent;
            Mod.Settings.ApplyAndSave();
        }

        private void SetMeasureGeometryScaleWithZoom(bool enabled)
        {
            if (Mod.Settings == null || !m_RulerOpen) return;
            if (Mod.Settings.MeasureGeometryScaleWithZoom == enabled) return;
            Mod.Settings.MeasureGeometryScaleWithZoom = enabled;
            Mod.Settings.ApplyAndSave();
        }

        private void SaveMeasureLineStyle()
        {
            Mod.Settings?.FlushPendingAppearanceSave();
        }

        private void ResetMeasureLineColor()
        {
            if (Mod.Settings == null || !m_RulerOpen) return;
            Mod.Settings.MeasureLineR = CivilEngineerSettings.kDefaultMeasureLineR;
            Mod.Settings.MeasureLineG = CivilEngineerSettings.kDefaultMeasureLineG;
            Mod.Settings.MeasureLineB = CivilEngineerSettings.kDefaultMeasureLineB;
            Mod.Settings.ApplyAndSave();
        }

        private void SelectPainterSurface(int material)
        {
            if (!m_RulerOpen || !Handoff.Acquired || m_RoadMeasurementToolSystem == null
                || (m_RoadMeasurementToolSystem.actionMode & GameMode.GameOrEditor) == 0
                || !m_MeasureTool.TryGetPainterPrefab(material, out Game.Prefabs.SurfacePrefab prefab)) return;
            m_MeasureTool.StopBrush();
            if (m_RoadMeasurementToolSystem.ActivatePrefabTool(prefab)
                && m_RoadMeasurementToolSystem.activeTool is Game.Tools.AreaToolSystem areaTool)
                areaTool.mode = Game.Tools.AreaToolSystem.Mode.Edit;
        }

        private void StartSurfaceBrush(int diameter)
        {
            if (!m_RulerOpen || !Handoff.Acquired || m_RoadMeasurementToolSystem == null
                || !m_RoadMeasurementToolSystem.actionMode.IsGame()) return;
            m_MeasureTool.StartBrush(diameter);
            m_RoadMeasurementToolSystem.activeTool = m_MeasureTool;
        }

        private void ResumeMeasure()
        {
            if (!m_RulerOpen || !Handoff.Acquired || Mod.Settings == null || m_RoadMeasurementToolSystem == null
                || (m_RoadMeasurementToolSystem.actionMode & GameMode.GameOrEditor) == 0) return;
            m_MeasureTool.StopBrush();
            m_RoadMeasurementToolSystem.activeTool = m_MeasureTool;
        }

        private void ClearMeasure()
        {
            if (m_RulerOpen && !m_MeasureTool.BrushMode) m_MeasureTool.Clear();
        }

        private void UpdateMeasureBindings()
        {
            bool brushActive = m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool && m_MeasureTool.BrushMode;
            bool active = m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool && !brushActive;
            UpdateIfChanged(m_SurfaceBrushActive, brushActive);
            UpdateIfChanged(m_SurfaceBrushStatus, brushActive ? m_MeasureTool.BrushStatus : string.Empty);
            bool areaLabels = UpdateAreaMeasureBindings();
            bool showRuler = m_RulerOpen;
            UpdateIfChanged(m_MeasureActive, active);
            UpdateIfChanged(m_RulerPanelOpen, showRuler);
            if (active || areaLabels)
            {
                float zoom = m_MeasureCamera.zoom;
                float scale = math.isfinite(zoom)
                    ? 1f + 0.4f * math.pow(math.saturate((zoom - 1000f) / 13000f), 0.6f)
                    : 1f;
                UpdateIfChanged(m_MeasureZoomScale, math.round(scale * 100f) / 100f);
            }
            UpdateIfChanged(m_MeasureState, showRuler ? m_MeasureTool.State : 0);
            string snapshot = string.Empty;
            if (showRuler && m_MeasureTool.HasDistance)
            {
                snapshot = string.Concat(m_MeasureTool.Horizontal.ToString("F3", CultureInfo.InvariantCulture),
                    "|", m_MeasureTool.Direct.ToString("F3", CultureInfo.InvariantCulture),
                    "|", (m_MeasureTool.Closed ? m_MeasureTool.ElevationRange : m_MeasureTool.ElevationChange).ToString("F3", CultureInfo.InvariantCulture));
            }
            UpdateIfChanged(m_MeasureDistance, snapshot);
            UpdateIfChanged(m_MeasurePointCount, showRuler ? m_MeasureTool.PointCount : 0);
            UpdateIfChanged(m_MeasureClosed, showRuler && m_MeasureTool.Closed);
            UpdateIfChanged(m_CanFillSurface, showRuler && Handoff.Acquired && m_MeasureTool.CanFillSurface);
            UpdateIfChanged(m_SurfaceFillFeedback, showRuler ? m_MeasureTool.SurfaceFillFeedback : string.Empty);
            UpdateIfChanged(m_MeasureCurvedBoundary, showRuler && m_MeasureTool.CurvedBoundary);
            if (!m_RulerOpen || (Mod.Settings?.HasPendingAppearanceSave == true
                && UnityEngine.Time.unscaledTime - m_MeasureStyleChangeTime >= 0.4f))
                SaveMeasureLineStyle();
            UpdateIfChanged(m_MeasureArea, showRuler && m_MeasureTool.Closed && m_MeasureTool.Area >= 0f
                ? m_MeasureTool.Area.ToString("F2", CultureInfo.InvariantCulture) : string.Empty);
            if (showRuler && Mod.Settings != null)
            {
                UpdateIfChanged(m_RulerSettingsOpen, Mod.Settings.RulerSettingsExpanded);
                UpdateIfChanged(m_MeasureSurface, Mod.Settings.MeasureSurface);
                UpdateIfChanged(m_MeasureSnapNodes, Mod.Settings.MeasureSnapNodes);
                UpdateIfChanged(m_MeasureSegmentSlopes, Mod.Settings.MeasureSegmentSlopes);
                UpdateIfChanged(m_MeasureLiveAngle, Mod.Settings.MeasureLiveAngle);
                UpdateIfChanged(m_MeasureFollowNetwork, Mod.Settings.MeasureFollowNetwork);
                UpdateIfChanged(m_MeasureLineR, Mod.Settings.MeasureLineR);
                UpdateIfChanged(m_MeasureLineG, Mod.Settings.MeasureLineG);
                UpdateIfChanged(m_MeasureLineB, Mod.Settings.MeasureLineB);
                UpdateIfChanged(m_MeasureLineWidth, Mod.Settings.MeasureLineWidth);
                UpdateIfChanged(m_MeasurePointPercent, Mod.Settings.MeasurePointPercent);
                UpdateIfChanged(m_MeasureGeometryScaleWithZoom, Mod.Settings.MeasureGeometryScaleWithZoom);
            }
            if ((m_RulerOpen || areaLabels) && Mod.Settings != null)
            {
                UpdateIfChanged(m_MeasureTextR, Mod.Settings.MeasureTextR);
                UpdateIfChanged(m_MeasureTextG, Mod.Settings.MeasureTextG);
                UpdateIfChanged(m_MeasureTextB, Mod.Settings.MeasureTextB);
                UpdateIfChanged(m_MeasureTextPercent, Mod.Settings.MeasureTextPercent);
                UpdateIfChanged(m_MeasureBackgroundR, Mod.Settings.MeasureBackgroundR);
                UpdateIfChanged(m_MeasureBackgroundG, Mod.Settings.MeasureBackgroundG);
                UpdateIfChanged(m_MeasureBackgroundB, Mod.Settings.MeasureBackgroundB);
                UpdateIfChanged(m_MeasureBackgroundA, Mod.Settings.MeasureBackgroundA);
            }
            UpdateIfChanged(m_MeasureLabels, active ? ReadMeasureLabels() : string.Empty);
            UpdateIfChanged(m_MeasureExtraHints, Mod.Settings?.MeasureExtraHints ?? true);
            UpdateIfChanged(m_HideAreaMouseHints, Mod.Settings?.HideAreaMouseHints ?? false);
        }

        // Project only the most recent visible segments, with a screen-space
        // separation check to keep densely placed points readable and UI bounded.
        private string ReadMeasureLabels()
        {
            UnityEngine.Camera camera = m_MeasureCamera.activeCamera;
            if (camera == null) camera = UnityEngine.Camera.main;
            if (camera == null || !m_MeasureTool.HasDistance) return string.Empty;
            FixedLabelPositions positions = default;
            Game.Simulation.TerrainSystem? terrain = m_RoadEngineerTerrain;
            Game.Simulation.TerrainHeightData heightData = terrain != null ? terrain.GetHeightData() : default;
            m_MeasureLabelText.Clear();
            // The area label gets first choice of space; segment labels yield to it.
            if (m_MeasureTool.Closed && m_MeasureTool.Area >= 0f
                && TryGetAreaLabelPosition(camera, out float2 areaPosition))
            {
                positions.ReserveArea(areaPosition);
                AppendMeasureLabel(-1, areaPosition, m_MeasureTool.Area, float.NaN);
            }
            for (int i = m_MeasureTool.SegmentCount - 1; i >= 0 && positions.Count < MeasureToolSystem.kMaxPoints + 1; i--)
            {
                MeasureToolSystem.MeasuredSegment segment = m_MeasureTool.GetSegment(i);
                float3 a = segment.Start;
                float3 b = segment.End;
                float distance = segment.Horizontal;
                if (segment.Length < 0.01f) continue;
                float slope = distance > 0.01f ? 100f * (b.y - a.y) / distance : float.NaN;
                float3 anchor = segment.Anchor;
                if (!segment.Curved && terrain != null)
                {
                    float groundA = Game.Simulation.TerrainUtils.SampleHeight(ref heightData, a);
                    float groundB = Game.Simulation.TerrainUtils.SampleHeight(ref heightData, b);
                    if (math.abs(a.y - groundA) < 2f && math.abs(b.y - groundB) < 2f)
                        anchor.y = math.max(anchor.y, Game.Simulation.TerrainUtils.SampleHeight(ref heightData, anchor));
                }
                anchor.y += 1.5f;
                UnityEngine.Vector3 point = camera.WorldToViewportPoint((UnityEngine.Vector3)anchor);
                if (!math.isfinite(point.x) || !math.isfinite(point.y) || !math.isfinite(point.z) || point.z <= 0f || point.x < 0.02f || point.x > 0.98f || point.y < 0.02f || point.y > 0.98f) continue;
                float2 screen = new(point.x, 1f - point.y);
                // Prefer the edge midpoint. If labels collide, nudge the label a
                // short distance along screen Y before omitting it.
                if (!positions.TryPlace(ref screen)) continue;
                AppendMeasureLabel(i, screen, distance, slope);
            }
            return m_MeasureLabelText.ToString();
        }

        private void AppendMeasureLabel(int id, float2 screen, float value, float slope)
        {
            if (m_MeasureLabelText.Length > 0) m_MeasureLabelText.Append(';');
            m_MeasureLabelText.Append(id).Append('|')
                .Append(screen.x.ToString("F4", CultureInfo.InvariantCulture)).Append('|')
                .Append(screen.y.ToString("F4", CultureInfo.InvariantCulture)).Append('|')
                .Append(value.ToString("F2", CultureInfo.InvariantCulture)).Append('|')
                .Append(math.isfinite(slope) ? slope.ToString("F1", CultureInfo.InvariantCulture) : "NaN");
        }

        // Compute the visual centroid of the projected polygon, rather than
        // the mean of its points. Concave shapes may have an exterior centroid.
        private bool TryGetAreaLabelPosition(UnityEngine.Camera camera, out float2 screen)
        {
            screen = default;
            Unity.Collections.FixedList4096Bytes<float2> polygon = default;
            float2 low = new(float.PositiveInfinity);
            float2 high = new(float.NegativeInfinity);
            for (int i = 0; i < m_MeasureTool.PointCount; i++)
            {
                UnityEngine.Vector3 point = camera.WorldToViewportPoint((UnityEngine.Vector3)m_MeasureTool.GetPoint(i));
                if (!math.isfinite(point.x) || !math.isfinite(point.y) || !math.isfinite(point.z) || point.z <= 0f)
                    return false;
                float2 vertex = new(point.x, 1f - point.y);
                polygon.Add(vertex);
                low = math.min(low, vertex);
                high = math.max(high, vertex);
            }
            return TryGetProjectedAreaLabelPosition(polygon, low, high, out screen);
        }

        private static bool TryGetProjectedAreaLabelPosition(Unity.Collections.FixedList4096Bytes<float2> polygon,
            float2 low, float2 high, out float2 screen)
        {
            screen = default;
            if (polygon.Length < 3 || high.x < 0f || low.x > 1f || high.y < 0f || low.y > 1f)
                return false;

            double twiceArea = 0d;
            double xSum = 0d;
            double ySum = 0d;
            for (int i = 0; i < polygon.Length; i++)
            {
                float2 a = polygon[i];
                float2 b = polygon[(i + 1) % polygon.Length];
                double cross = (double)a.x * b.y - (double)b.x * a.y;
                twiceArea += cross;
                xSum += (a.x + b.x) * cross;
                ySum += (a.y + b.y) * cross;
            }
            if (System.Math.Abs(twiceArea) > 0.00000001d)
            {
                float2 centroid = new((float)(xSum / (3d * twiceArea)), (float)(ySum / (3d * twiceArea)));
                // Fit a compact single-line label inside the projected shape.
                // Small valid polygons should not be pushed outside unnecessarily.
                if (high.x - low.x >= 0.075f && high.y - low.y >= 0.05f
                    && math.all(math.isfinite(centroid))
                    && centroid.x >= 0.06f && centroid.x <= 0.94f
                    && centroid.y >= 0.04f && centroid.y <= 0.96f
                    && IsInsideProjectedPolygon(polygon, centroid)
                    && IsInsideProjectedPolygon(polygon, centroid + new float2(0.038f, 0.022f))
                    && IsInsideProjectedPolygon(polygon, centroid + new float2(-0.038f, 0.022f))
                    && IsInsideProjectedPolygon(polygon, centroid + new float2(0.038f, -0.022f))
                    && IsInsideProjectedPolygon(polygon, centroid + new float2(-0.038f, -0.022f)))
                {
                    screen = centroid;
                    return true;
                }
            }

            // When a centered label would be misleading or clipped, place it
            // below the polygon, or above it if there is no room below.
            float x = math.clamp((low.x + high.x) * 0.5f, 0.09f, 0.91f);
            float y = high.y + 0.035f;
            if (y > 0.95f) y = low.y - 0.035f;
            if (y < 0.05f || y > 0.95f) return false;
            screen = new float2(x, y);
            return true;
        }

        private static bool IsInsideProjectedPolygon(Unity.Collections.FixedList4096Bytes<float2> polygon, float2 point)
        {
            bool inside = false;
            for (int i = 0; i < polygon.Length; i++)
            {
                float2 a = polygon[i];
                float2 b = polygon[(i + 1) % polygon.Length];
                if ((a.y > point.y) != (b.y > point.y)
                    && point.x < a.x + (b.x - a.x) * (point.y - a.y) / (b.y - a.y))
                    inside = !inside;
            }
            return inside;
        }

        private struct FixedLabelPositions
        {
            private Unity.Collections.FixedList4096Bytes<float2> m_Positions;
            private bool m_HasArea;
            internal int Count => m_Positions.Length;
            internal void ReserveArea(float2 candidate)
            {
                m_HasArea = true;
                m_Positions.Add(candidate);
            }
            internal bool TryPlace(ref float2 candidate)
            {
                if (TryAdd(candidate)) return true;
                float2 above = candidate - new float2(0f, 0.026f);
                if (above.y >= 0.02f && TryAdd(above))
                {
                    candidate = above;
                    return true;
                }
                float2 below = candidate + new float2(0f, 0.026f);
                if (below.y <= 0.98f && TryAdd(below))
                {
                    candidate = below;
                    return true;
                }
                return false;
            }

            private bool TryAdd(float2 candidate)
            {
                for (int i = 0; i < m_Positions.Length; i++)
                {
                    float2 delta = math.abs(m_Positions[i] - candidate);
                    if (m_HasArea && i == 0)
                    {
                        if (delta.x < 0.075f && delta.y < 0.025f) return false;
                    }
                    else if (delta.x < 0.045f && delta.y < 0.024f) return false;
                }
                m_Positions.Add(candidate);
                return true;
            }
        }
    }
}
