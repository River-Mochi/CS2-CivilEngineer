// <copyright file="MeasureToolSystem.AreaFill.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.InteropServices;
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Areas;
    using Game.Prefabs;
    using Game.Rendering;
    using Game.Simulation;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;
    using UnityEngine;
    using UnityEngine.Rendering;
    using Object = UnityEngine.Object;

    public partial class MeasureToolSystem
    {
        private const int kAreaTriangleStride = 128;
        private static readonly int s_AreaTriangleBuffer = Shader.PropertyToID("colossal_AreaTriangleBuffer");
        private static readonly int s_AreaParameters = Shader.PropertyToID("colossal_AreaParameters");

        // Matches the structured-buffer record in Game.Rendering.AreaBufferSystem.
        [StructLayout(LayoutKind.Sequential)]
        private struct FillTriangle
        {
            public Vector3 A, B, C;
            public Vector2 APrev, BPrev, CPrev;
            public Vector2 ANext, BNext, CNext;
            public Vector2 YMinMax;
            public Vector4 Fill, Edge;
            public float Highlight;
        }

        private EntityQuery m_FillPrefabQuery;
        private Material? m_FillMaterial;
        private Mesh? m_FillPrism;
        private ComputeBuffer? m_FillTriangles;
        private GraphicsBuffer? m_FillArgs;
        private Bounds m_FillBounds;
        private bool m_RenderFill;
        private bool m_FillSubscribed;
        private bool m_FillFailureLogged;

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            Clear();
            ReleaseAreaFill();
            base.OnGamePreload(purpose, mode);
        }

        protected override void OnDestroy()
        {
            ReleaseAreaFill();
            base.OnDestroy();
        }

        private void PrepareAreaFill()
        {
            m_RenderFill = false;
            if (m_Area <= 0f || !SystemInfo.supportsComputeShaders || !SystemInfo.supportsIndirectArgumentsBuffer) return;

            int[] ring = new int[m_Points.Length];
            int3[] indices = new int3[m_Points.Length - 2];
            int ringCount = BuildFillRing(ring);
            int triangleCount = TriangulateFill(ring, ringCount, indices);
            if (triangleCount == 0) return;

            try
            {
                if (!EnsureAreaFillResources()) return;

                TerrainSystem terrain = World.GetExistingSystemManaged<TerrainSystem>();
                float2 height = terrain.heightScaleOffset;
                if (!(height.x > 0f) || !math.all(math.isfinite(height))) return;

                // Cover the full playable and backdrop height domains without a CPU terrain
                // readback. The shader evaluates its terrain mode inside this prism.
                float2 worldHeight = terrain.worldHeightMinMax;
                float low = math.min(height.y, worldHeight.x);
                float high = math.max(height.y + height.x, worldHeight.y);
                float2 min = m_Points[ring[0]].xz;
                float2 max = min;
                for (int i = 0; i < ringCount; i++)
                {
                    float3 point = m_Points[ring[i]];
                    min = math.min(min, point.xz);
                    max = math.max(max, point.xz);
                    low = math.min(low, point.y);
                    high = math.max(high, point.y);
                }

                // Use the surface overlay's vanilla two-snap-distance padding.
                float pad = 2f * AreaUtils.GetMinNodeDistance(AreaType.Surface);
                Vector2 yRange = new(low - pad, high + pad);
                m_FillBounds.SetMinMax(new Vector3(min.x - pad, yRange.x, min.y - pad),
                    new Vector3(max.x + pad, yRange.y, max.y + pad));

                Vector4 cyan = new Color(0.18f, 0.88f, 1f, 0.08f).linear;
                FillTriangle[] records = new FillTriangle[triangleCount];
                for (int i = 0; i < triangleCount; i++)
                {
                    int3 triangle = indices[i];
                    int3 prev = (triangle + ringCount - 1) % ringCount;
                    int3 next = (triangle + 1) % ringCount;
                    records[i] = new FillTriangle
                    {
                        A = (Vector3)m_Points[ring[triangle.x]],
                        B = (Vector3)m_Points[ring[triangle.y]],
                        C = (Vector3)m_Points[ring[triangle.z]],
                        APrev = (Vector2)m_Points[ring[prev.x]].xz,
                        BPrev = (Vector2)m_Points[ring[prev.y]].xz,
                        CPrev = (Vector2)m_Points[ring[prev.z]].xz,
                        ANext = (Vector2)m_Points[ring[next.x]].xz,
                        BNext = (Vector2)m_Points[ring[next.y]].xz,
                        CNext = (Vector2)m_Points[ring[next.z]].xz,
                        YMinMax = yRange,
                        Fill = cyan,
                        Edge = Vector4.zero,
                        Highlight = 0f,
                    };
                }

                m_FillTriangles!.SetData(records);
                m_FillArgs!.SetData(new[]
                {
                    new GraphicsBuffer.IndirectDrawIndexedArgs
                    {
                        indexCountPerInstance = m_FillPrism!.GetIndexCount(0),
                        instanceCount = (uint)triangleCount,
                        startIndex = m_FillPrism.GetIndexStart(0),
                        baseVertexIndex = m_FillPrism.GetBaseVertex(0),
                    },
                });
                m_RenderFill = true;
            }
            catch (Exception exception)
            {
                ReleaseAreaFill();
                LogAreaFillFailure(exception.Message);
            }
        }

        private bool EnsureAreaFillResources()
        {
            if (m_FillMaterial != null) return true;

            PrefabSystem prefabs = World.GetExistingSystemManaged<PrefabSystem>();
            using NativeArray<Entity> entities = m_FillPrefabQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in entities)
            {
                if (!prefabs.TryGetPrefab(entity, out AreaTypePrefab prefab) || prefab.m_Type != AreaType.Surface) continue;
                Material template = prefab.m_Material;
                if (template == null || template.shader == null || !template.shader.isSupported
                    || template.shader.name != "Shader Graphs/AreaShader5"
                    || !template.HasProperty(s_AreaParameters)
                    || !template.IsKeywordEnabled("COLOSSAL_HEIGHT_MODE_TERRAIN")) continue;

                if (Marshal.SizeOf<FillTriangle>() != kAreaTriangleStride)
                    throw new InvalidOperationException("Area overlay triangle stride must be 128 bytes.");

                m_FillMaterial = new Material(template) { name = "Civil Engineer ruler fill" };
                float distance = AreaUtils.GetMinNodeDistance(AreaType.Surface);
                m_FillMaterial.SetVector(s_AreaParameters, new Vector4(distance / 32f, distance / 4f, distance * 2f, 0f));
                m_FillTriangles = new ComputeBuffer(MaxPoints - 2, kAreaTriangleStride);
                m_FillMaterial.SetBuffer(s_AreaTriangleBuffer, m_FillTriangles);
                m_FillArgs = new GraphicsBuffer(GraphicsBuffer.Target.IndirectArguments, 1,
                    GraphicsBuffer.IndirectDrawIndexedArgs.size);
                m_FillPrism = CreateAreaFillPrism();
                RenderPipelineManager.beginContextRendering += RenderAreaFill;
                m_FillSubscribed = true;
                return true;
            }

            LogAreaFillFailure("The terrain-mode surface overlay material is unavailable.");
            return false;
        }

        private void RenderAreaFill(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (!m_RenderFill || m_ToolSystem.activeTool != this
                || (m_ToolSystem.actionMode & GameMode.GameOrEditor) == 0
                || World.GetExistingSystemManaged<RenderingSystem>().hideOverlay) return;

            foreach (Camera camera in cameras)
            {
                if (camera.cameraType != CameraType.Game && camera.cameraType != CameraType.SceneView) continue;
                RenderParams parameters = new(m_FillMaterial!)
                {
                    camera = camera,
                    worldBounds = m_FillBounds,
                };
                Graphics.RenderMeshIndirect(in parameters, m_FillPrism!, m_FillArgs!);
            }
        }

        private void ReleaseAreaFill()
        {
            m_RenderFill = false;
            if (m_FillSubscribed)
            {
                RenderPipelineManager.beginContextRendering -= RenderAreaFill;
                m_FillSubscribed = false;
            }

            m_FillArgs?.Release();
            m_FillArgs = null;
            m_FillTriangles?.Release();
            m_FillTriangles = null;
            if (m_FillPrism != null) Object.Destroy(m_FillPrism);
            m_FillPrism = null;
            if (m_FillMaterial != null) Object.Destroy(m_FillMaterial);
            m_FillMaterial = null;
        }

        private void LogAreaFillFailure(string reason)
        {
            if (m_FillFailureLogged) return;
            m_FillFailureLogged = true;
            Mod.s_Log.Warn("Ruler area fill could not initialize. " + reason);
        }

        private static Mesh CreateAreaFillPrism() => new()
        {
            name = "Civil Engineer area triangle volume",
            // The shader interprets x/z as barycentric selectors and y as the prism end.
            vertices = new[]
            {
                Vector3.zero, Vector3.forward, Vector3.right,
                Vector3.up, Vector3.up + Vector3.forward, Vector3.up + Vector3.right,
            },
            triangles = new[]
            {
                0, 2, 1, 3, 4, 5, 3, 0, 4, 4, 0, 1,
                4, 1, 5, 5, 1, 2, 5, 2, 3, 3, 2, 0,
            },
        };

        private int BuildFillRing(int[] ring)
        {
            int count = m_Points.Length;
            double twiceArea = 0d;
            for (int i = 1; i < count - 1; i++)
                twiceArea += Cross(m_Points[0].xz, m_Points[i].xz, m_Points[i + 1].xz);

            int ringCount = 0;
            for (int i = 0; i < count; i++)
            {
                float2 vertex = m_Points[i].xz;
                float2 prev = m_Points[(i + count - 1) % count].xz;
                float2 next = m_Points[(i + 1) % count].xz;
                if (Cross(prev, vertex, next) == 0d) continue;
                ring[ringCount++] = i;
            }
            if (twiceArea < 0d) Array.Reverse(ring, 0, ringCount);
            return ringCount;
        }

        private int TriangulateFill(int[] ring, int count, int3[] triangles)
        {
            if (count < 3) return 0;
            int[] remaining = new int[count];
            for (int i = 0; i < count; i++) remaining[i] = i;

            int triangleCount = 0;
            while (count > 3)
            {
                int ear = -1;
                for (int i = 0; i < count; i++)
                {
                    int3 candidate = new(remaining[(i + count - 1) % count], remaining[i], remaining[(i + 1) % count]);
                    if (!IsFillEar(ring, remaining, count, candidate)) continue;
                    triangles[triangleCount++] = candidate;
                    ear = i;
                    break;
                }
                if (ear < 0) return 0;
                Array.Copy(remaining, ear + 1, remaining, ear, count - ear - 1);
                count--;
            }
            int3 last = new(remaining[0], remaining[1], remaining[2]);
            if (!IsFillEar(ring, remaining, count, last)) return 0;
            triangles[triangleCount++] = last;
            return triangleCount;
        }

        private bool IsFillEar(int[] ring, int[] remaining, int count, int3 candidate)
        {
            float2 a = m_Points[ring[candidate.x]].xz;
            float2 b = m_Points[ring[candidate.y]].xz;
            float2 c = m_Points[ring[candidate.z]].xz;
            if (Cross(a, b, c) <= 0d) return false;
            for (int i = 0; i < count; i++)
            {
                int index = remaining[i];
                if (index == candidate.x || index == candidate.y || index == candidate.z) continue;
                float2 p = m_Points[ring[index]].xz;
                if (Cross(a, b, p) >= 0d && Cross(b, c, p) >= 0d && Cross(c, a, p) >= 0d)
                    return false;
            }
            return true;
        }
    }
}
