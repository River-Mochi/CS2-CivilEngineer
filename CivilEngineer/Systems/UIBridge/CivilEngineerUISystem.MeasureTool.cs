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
        private bool m_SurfaceCompanion;
        private ValueBinding<bool> m_SurfaceCompanionActive = null!;
        private ValueBinding<bool> m_MeasureActive = null!;
        private ValueBinding<int> m_MeasureState = null!;
        private ValueBinding<string> m_MeasureDistance = null!;
        private ValueBinding<string> m_MeasureLabels = null!;
        private ValueBinding<string> m_AreaEdgeLabel = null!;
        private ValueBinding<bool> m_AreaEdgeLengths = null!;
        private ValueBinding<int> m_MeasurePointCount = null!;
        private ValueBinding<bool> m_MeasureClosed = null!;
        private ValueBinding<string> m_MeasureArea = null!;
        private ValueBinding<bool> m_MeasureSurface = null!;
        private ValueBinding<bool> m_MeasureSnapNodes = null!;
        private ValueBinding<bool> m_MeasureSegmentSlopes = null!;
        private ValueBinding<bool> m_MeasureLabelBackground = null!;
        private ValueBinding<bool> m_MeasureExtraHints = null!;
        private ValueBinding<bool> m_MeasureLiveAngle = null!;
        private ValueBinding<bool> m_MeasureFollowNetwork = null!;
        private ValueBinding<bool> m_MeasureCurvedBoundary = null!;
        private ValueBinding<float> m_MeasureLineR = null!;
        private ValueBinding<float> m_MeasureLineG = null!;
        private ValueBinding<float> m_MeasureLineB = null!;
        private ValueBinding<float> m_MeasureLineWidth = null!;
        private ValueBinding<float> m_MeasureTextR = null!;
        private ValueBinding<float> m_MeasureTextG = null!;
        private ValueBinding<float> m_MeasureTextB = null!;
        private ValueBinding<int> m_MeasureTextPercent = null!;
        private ValueBinding<float> m_MeasureBackgroundR = null!;
        private ValueBinding<float> m_MeasureBackgroundG = null!;
        private ValueBinding<float> m_MeasureBackgroundB = null!;
        private ValueBinding<float> m_MeasureBackgroundA = null!;
        private ValueBinding<float> m_MeasureZoomScale = null!;
        private bool m_MeasureStyleDirty;
        private float m_MeasureStyleChangeTime;
        private readonly StringBuilder m_MeasureLabelText = new(1024);

        private void RegisterMeasureBindings()
        {
            m_MeasureTool = World.GetOrCreateSystemManaged<MeasureToolSystem>();
            m_MeasureCamera = World.GetOrCreateSystemManaged<Game.Rendering.CameraUpdateSystem>();
            m_MeasureActive = AddValueBinding("MeasureActive", false);
            m_MeasureZoomScale = AddValueBinding("MeasureZoomScale", 1f);
            m_SurfaceCompanionActive = AddValueBinding("SurfaceCompanionActive", false);
            m_MeasureState = AddValueBinding("MeasureState", 0);
            m_MeasureDistance = AddValueBinding("MeasureDistance", string.Empty);
            m_MeasureLabels = AddValueBinding("MeasureLabels", string.Empty);
            m_AreaEdgeLabel = AddValueBinding("AreaEdgeLabel", string.Empty);
            m_AreaEdgeLengths = AddValueBinding("AreaEdgeLengths", Mod.Settings?.AreaEdgeLengths ?? false);
            m_MeasurePointCount = AddValueBinding("MeasurePointCount", 0);
            AddValueBinding("MeasureMaxPoints", MeasureToolSystem.MaxPoints);
            m_MeasureClosed = AddValueBinding("MeasureClosed", false);
            m_MeasureArea = AddValueBinding("MeasureArea", string.Empty);
            m_MeasureSurface = AddValueBinding("MeasureSurface", Mod.Settings?.MeasureSurface ?? true);
            m_MeasureSnapNodes = AddValueBinding("MeasureSnapNodes", Mod.Settings?.MeasureSnapNodes ?? false);
            m_MeasureSegmentSlopes = AddValueBinding("MeasureSegmentSlopes", Mod.Settings?.MeasureSegmentSlopes ?? false);
            m_MeasureLabelBackground = AddValueBinding("MeasureLabelBackground", Mod.Settings?.MeasureLabelBackground ?? false);
            m_MeasureExtraHints = AddValueBinding("MeasureExtraHints", Mod.Settings?.MeasureExtraHints ?? true);
            m_MeasureLiveAngle = AddValueBinding("MeasureLiveAngle", Mod.Settings?.MeasureLiveAngle ?? false);
            m_MeasureFollowNetwork = AddValueBinding("MeasureFollowNetwork", Mod.Settings?.MeasureFollowNetwork ?? false);
            m_MeasureCurvedBoundary = AddValueBinding("MeasureCurvedBoundary", false);
            m_MeasureLineR = AddValueBinding("MeasureLineR", CivilEngineerSettings.kDefaultMeasureLineR);
            m_MeasureLineG = AddValueBinding("MeasureLineG", CivilEngineerSettings.kDefaultMeasureLineG);
            m_MeasureLineB = AddValueBinding("MeasureLineB", CivilEngineerSettings.kDefaultMeasureLineB);
            m_MeasureLineWidth = AddValueBinding("MeasureLineWidth", CivilEngineerSettings.kDefaultMeasureLineWidth);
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
            AddBinding(new TriggerBinding<float, float, float>(Mod.ModId, "SetMeasureLineColor", SetMeasureLineColor));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetMeasureLineWidth", SetMeasureLineWidth));
            AddBinding(new TriggerBinding(Mod.ModId, "SaveMeasureLineStyle", SaveMeasureLineStyle));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetMeasureLineStyle", ResetMeasureLineStyle));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "ToggleMeasureOption", ToggleMeasureOption));
            AddBinding(new TriggerBinding(Mod.ModId, "FinishMeasure", () => { if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool) m_MeasureTool.Finish(); }));
            AddBinding(new TriggerBinding(Mod.ModId, "UndoMeasure", () => { if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool) m_MeasureTool.Undo(); }));
            AddBinding(new TriggerBinding(Mod.ModId, "StartMeasure", StartMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ClearMeasure", ClearMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ExitMeasure", ExitMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ReturnToStats", ReturnToStats));
        }

        private bool IsSurfaceTool() => m_RoadMeasurementToolSystem?.activeTool is Game.Tools.AreaToolSystem areaTool
            && areaTool.prefab is Game.Prefabs.SurfacePrefab;

        private void ToggleMeasureOption(int option)
        {
            if (Mod.Settings == null || (m_RoadMeasurementToolSystem?.activeTool != m_MeasureTool && !(m_SurfaceCompanion && IsSurfaceTool() && option == 6))) return;
            switch (option)
            {
                case 0: Mod.Settings.MeasureSurface = !Mod.Settings.MeasureSurface; break;
                case 1: Mod.Settings.MeasureSnapNodes = !Mod.Settings.MeasureSnapNodes; break;
                case 2: Mod.Settings.MeasureSegmentSlopes = !Mod.Settings.MeasureSegmentSlopes; break;
                case 3: Mod.Settings.MeasureLabelBackground = !Mod.Settings.MeasureLabelBackground; break;
                case 4: Mod.Settings.MeasureLiveAngle = !Mod.Settings.MeasureLiveAngle; break;
                case 5:
                    if (!Mod.Settings.MeasureSurface || !Mod.Settings.MeasureSnapNodes) return;
                    Mod.Settings.MeasureFollowNetwork = !Mod.Settings.MeasureFollowNetwork;
                    break;
                case 7: Mod.Settings.MeasureExtraHints = !Mod.Settings.MeasureExtraHints; break;
                case 6: Mod.Settings.AreaEdgeLengths = !Mod.Settings.AreaEdgeLengths; break;
                default: return;
            }
            Mod.Settings.ApplyAndSave();
        }

        private bool CanEditMeasureAppearance => m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool
            || (m_SurfaceCompanion && IsSurfaceTool());

        private void MarkMeasureAppearanceDirty()
        {
            m_MeasureStyleDirty = true;
            m_MeasureStyleChangeTime = UnityEngine.Time.unscaledTime;
        }

        private void SetMeasureTextColor(float r, float g, float b)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !CanEditMeasureAppearance || !math.all(math.isfinite(new float3(r, g, b)))) return;
            settings.MeasureTextR = math.saturate(r);
            settings.MeasureTextG = math.saturate(g);
            settings.MeasureTextB = math.saturate(b);
            MarkMeasureAppearanceDirty();
        }

        private void SetMeasureBackgroundColor(float r, float g, float b, float a)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !CanEditMeasureAppearance || !math.all(math.isfinite(new float4(r, g, b, a)))) return;
            settings.MeasureBackgroundR = math.saturate(r);
            settings.MeasureBackgroundG = math.saturate(g);
            settings.MeasureBackgroundB = math.saturate(b);
            settings.MeasureBackgroundA = math.saturate(a);
            MarkMeasureAppearanceDirty();
        }

        private void SetMeasureTextPercent(int percent)
        {
            if (Mod.Settings == null || !CanEditMeasureAppearance) return;
            Mod.Settings.MeasureTextPercent = math.clamp(percent, 70, 200);
            MarkMeasureAppearanceDirty();
        }

        private void ResetMeasureTextStyle()
        {
            if (Mod.Settings == null || !CanEditMeasureAppearance) return;
            Mod.Settings.ResetMeasureTextStyle();
            MarkMeasureAppearanceDirty();
            SaveMeasureLineStyle();
        }

        private void SetMeasureLineColor(float r, float g, float b)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || m_RoadMeasurementToolSystem?.activeTool != m_MeasureTool
                || !math.isfinite(r) || !math.isfinite(g) || !math.isfinite(b)) return;
            settings.MeasureLineR = math.saturate(r);
            settings.MeasureLineG = math.saturate(g);
            settings.MeasureLineB = math.saturate(b);
            m_MeasureStyleDirty = true;
            m_MeasureStyleChangeTime = UnityEngine.Time.unscaledTime;
        }

        private void SetMeasureLineWidth(float width)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || m_RoadMeasurementToolSystem?.activeTool != m_MeasureTool || !math.isfinite(width)) return;
            settings.MeasureLineWidth = math.round(math.clamp(width, 0.1f, 0.6f) * 100f) / 100f;
            m_MeasureStyleDirty = true;
            m_MeasureStyleChangeTime = UnityEngine.Time.unscaledTime;
        }

        private void SaveMeasureLineStyle()
        {
            if (!m_MeasureStyleDirty || Mod.Settings == null) return;
            m_MeasureStyleDirty = false;
            Mod.Settings.ApplyAndSave();
        }

        private void ResetMeasureLineStyle()
        {
            if (Mod.Settings == null || m_RoadMeasurementToolSystem?.activeTool != m_MeasureTool) return;
            Mod.Settings.ResetMeasureLineStyle();
            m_MeasureStyleDirty = true;
            SaveMeasureLineStyle();
        }

        private void StartMeasure()
        {
            if (!Handoff.Acquired || Mod.Settings == null || m_RoadMeasurementToolSystem == null
                || (m_RoadMeasurementToolSystem.actionMode & GameMode.GameOrEditor) == 0
                || m_RoadMeasurementToolSystem.activeTool == m_MeasureTool) return;
            m_MeasureTool.Clear();
            m_RoadMeasurementToolSystem.activeTool = m_MeasureTool;
        }

        private void ClearMeasure()
        {
            if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool)
                m_MeasureTool.Clear();
        }

        private void ExitMeasure()
        {
            if (m_SurfaceCompanion && IsSurfaceTool())
            {
                m_SurfaceCompanion = false;
                CloseRoadEngineer();
                return;
            }
            if (m_RoadMeasurementToolSystem?.activeTool != m_MeasureTool) return;
            m_MeasureTool.Exit();
            CloseRoadEngineer();
        }

        private void ReturnToStats()
        {
            if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool) m_MeasureTool.Exit();
            else if (!(m_SurfaceCompanion && IsSurfaceTool())) return;
            m_SurfaceCompanion = false;
            // Explicit return keeps Stats available even with the default tool active.
            m_RoadEngineerWasInRoadTool = false;
            m_RoadEngineerDismissed = false;
            m_RoadEngineerSettingsPinned = true;
            SetRoadEngineerSettingsOpen(false);
        }

        private void UpdateMeasureBindings()
        {
            bool active = m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool;
            if (active) m_SurfaceCompanion = true;
            else if (!IsSurfaceTool()) m_SurfaceCompanion = false;
            UpdateIfChanged(m_SurfaceCompanionActive, !active && m_SurfaceCompanion && IsSurfaceTool());
            UpdateIfChanged(m_MeasureActive, active);
            if (active || (IsSurfaceTool() && Mod.Settings?.AreaEdgeLengths == true))
            {
                float zoom = m_MeasureCamera.zoom;
                float scale = math.isfinite(zoom)
                    ? 1f + 0.4f * math.pow(math.saturate((zoom - 1000f) / 13000f), 0.6f)
                    : 1f;
                UpdateIfChanged(m_MeasureZoomScale, math.round(scale * 100f) / 100f);
            }
            UpdateIfChanged(m_MeasureState, active ? m_MeasureTool.State : 0);
            string snapshot = string.Empty;
            if (active && m_MeasureTool.HasDistance)
            {
                snapshot = string.Concat(m_MeasureTool.Horizontal.ToString("F3", CultureInfo.InvariantCulture),
                    "|", m_MeasureTool.Direct.ToString("F3", CultureInfo.InvariantCulture),
                    "|", (m_MeasureTool.Closed ? m_MeasureTool.ElevationRange : m_MeasureTool.ElevationChange).ToString("F3", CultureInfo.InvariantCulture));
            }
            UpdateIfChanged(m_MeasureDistance, snapshot);
            UpdateIfChanged(m_MeasurePointCount, active ? m_MeasureTool.PointCount : 0);
            UpdateIfChanged(m_MeasureClosed, active && m_MeasureTool.Closed);
            UpdateIfChanged(m_MeasureCurvedBoundary, active && m_MeasureTool.CurvedBoundary);
            if (!CanEditMeasureAppearance || (m_MeasureStyleDirty && UnityEngine.Time.unscaledTime - m_MeasureStyleChangeTime >= 0.4f))
                SaveMeasureLineStyle();
            UpdateIfChanged(m_MeasureArea, active && m_MeasureTool.Closed && m_MeasureTool.Area >= 0f
                ? m_MeasureTool.Area.ToString("F2", CultureInfo.InvariantCulture) : string.Empty);
            if (active && Mod.Settings != null)
            {
                UpdateIfChanged(m_MeasureSurface, Mod.Settings.MeasureSurface);
                UpdateIfChanged(m_MeasureSnapNodes, Mod.Settings.MeasureSnapNodes);
                UpdateIfChanged(m_MeasureSegmentSlopes, Mod.Settings.MeasureSegmentSlopes);
                UpdateIfChanged(m_MeasureLabelBackground, Mod.Settings.MeasureLabelBackground);
                UpdateIfChanged(m_MeasureLiveAngle, Mod.Settings.MeasureLiveAngle);
                UpdateIfChanged(m_MeasureFollowNetwork, Mod.Settings.MeasureFollowNetwork);
                UpdateIfChanged(m_MeasureLineR, Mod.Settings.MeasureLineR);
                UpdateIfChanged(m_MeasureLineG, Mod.Settings.MeasureLineG);
                UpdateIfChanged(m_MeasureLineB, Mod.Settings.MeasureLineB);
                UpdateIfChanged(m_MeasureLineWidth, Mod.Settings.MeasureLineWidth);
            }
            if ((CanEditMeasureAppearance || (IsSurfaceTool() && Mod.Settings?.AreaEdgeLengths == true)) && Mod.Settings != null)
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
            UpdateIfChanged(m_AreaEdgeLengths, Mod.Settings?.AreaEdgeLengths == true);
            UpdateIfChanged(m_AreaEdgeLabel, ReadAreaEdgeLabel());
        }

        // Read vanilla's committed boundary and live preview without changing geometry.
        private string ReadAreaEdgeLabel()
        {
            if (Mod.Settings?.AreaEdgeLengths != true
                || m_RoadMeasurementToolSystem?.activeTool is not Game.Tools.AreaToolSystem areaTool
                || areaTool.prefab is not Game.Prefabs.SurfacePrefab
                || areaTool.actualMode != Game.Tools.AreaToolSystem.Mode.Edit
                || areaTool.state != Game.Tools.AreaToolSystem.State.Create) return string.Empty;

            UnityEngine.Camera camera = m_MeasureCamera.activeCamera;
            if (camera == null) camera = UnityEngine.Camera.main;
            if (camera == null) return string.Empty;
            Unity.Collections.NativeList<Game.Tools.ControlPoint> points = areaTool.GetControlPoints(out _, out Unity.Jobs.JobHandle dependency);
            dependency.Complete();
            if (!points.IsCreated || points.Length < 2) return string.Empty;

            m_MeasureLabelText.Clear();
            int firstIndex = math.max(0, points.Length - 1 - MeasureToolSystem.MaxPoints);
            for (int i = firstIndex; i < points.Length - 1; i++)
            {
                Game.Tools.ControlPoint first = points[i];
                Game.Tools.ControlPoint last = points[i + 1];
                if (first.Equals(default(Game.Tools.ControlPoint)) || last.Equals(default(Game.Tools.ControlPoint))
                    || !math.all(math.isfinite(first.m_Position)) || !math.all(math.isfinite(last.m_Position))) continue;
                float distance = math.distance(first.m_Position.xz, last.m_Position.xz);
                if (distance < 0.01f) continue;
                float3 anchor = (first.m_Position + last.m_Position) * 0.5f + new float3(0f, 1.5f, 0f);
                UnityEngine.Vector3 viewport = camera.WorldToViewportPoint((UnityEngine.Vector3)anchor);
                if (!math.isfinite(viewport.x) || !math.isfinite(viewport.y) || !math.isfinite(viewport.z)
                    || viewport.z <= 0f || viewport.x < 0.02f || viewport.x > 0.98f
                    || viewport.y < 0.02f || viewport.y > 0.98f) continue;
                AppendMeasureLabel(i, new float2(viewport.x, 1f - viewport.y), distance, float.NaN);
            }
            return m_MeasureLabelText.ToString();
        }

        // Project only the most recent visible segments, with a screen-space
        // separation check to keep densely placed points readable and UI bounded.
        private string ReadMeasureLabels()
        {
            UnityEngine.Camera camera = m_MeasureCamera.activeCamera;
            if (camera == null) camera = UnityEngine.Camera.main;
            if (camera == null || !m_MeasureTool.HasDistance) return string.Empty;
            FixedLabelPositions positions = default;
            var terrain = m_RoadEngineerTerrain;
            var heightData = terrain != null ? terrain.GetHeightData() : default;
            m_MeasureLabelText.Clear();
            // The area label gets first choice of space; segment labels yield to it.
            if (m_MeasureTool.Closed && m_MeasureTool.Area >= 0f
                && TryGetAreaLabelPosition(camera, out float2 areaPosition))
            {
                positions.ReserveArea(areaPosition);
                AppendMeasureLabel(-1, areaPosition, m_MeasureTool.Area, float.NaN);
            }
            for (int i = m_MeasureTool.SegmentCount - 1; i >= 0 && positions.Count < MeasureToolSystem.MaxPoints + 1; i--)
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
                if (!positions.TryAdd(screen)) continue;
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
            Unity.Collections.FixedList512Bytes<float2> polygon = default;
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
                if (high.x - low.x >= 0.18f && high.y - low.y >= 0.10f
                    && math.all(math.isfinite(centroid))
                    && centroid.x >= 0.09f && centroid.x <= 0.91f
                    && centroid.y >= 0.05f && centroid.y <= 0.95f
                    && IsInsideProjectedPolygon(polygon, centroid))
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

        private static bool IsInsideProjectedPolygon(Unity.Collections.FixedList512Bytes<float2> polygon, float2 point)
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
            private Unity.Collections.FixedList512Bytes<float2> m_Positions;
            private bool m_HasArea;
            internal int Count => m_Positions.Length;
            internal void ReserveArea(float2 candidate)
            {
                m_HasArea = true;
                m_Positions.Add(candidate);
            }
            internal bool TryAdd(float2 candidate)
            {
                for (int i = 0; i < m_Positions.Length; i++)
                {
                    float2 delta = math.abs(m_Positions[i] - candidate);
                    if (m_HasArea && i == 0)
                    {
                        if (delta.x < 0.11f && delta.y < 0.055f) return false;
                    }
                    else if (delta.x < 0.055f && delta.y < 0.035f) return false;
                }
                m_Positions.Add(candidate);
                return true;
            }
        }
    }
}
