// <copyright file="CivilEngineerUISystem.Clearance.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.UI
{
    using System.Globalization;
    using Colossal.Collections;
    using Colossal.Mathematics;
    using Colossal.UI.Binding;
    using Game.Common;
    using Game.Net;
    using Game.Prefabs;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class CivilEngineerUISystem
    {
        private Game.Net.SearchSystem m_ClearanceSearch = null!;
        private ValueBinding<string> m_RoadClearance = null!;
        private const int kClearanceMaxEdges = 16;
        private const int kClearanceMaxCandidates = 128;

        private void RegisterClearanceBinding()
        {
            m_ClearanceSearch = World.GetOrCreateSystemManaged<Game.Net.SearchSystem>();
            m_RoadClearance = AddValueBinding("RoadClearance", string.Empty);
        }

        // Only check existing road/track crossings against essential temporary
        // edges. Use the spatial tree and the already throttled Stats update.
        // This is an edge-level advisory, not a replacement for ValidationSystem.
        private string ReadRoadClearance(Entity selectedPrefab, NativeArray<Entity> edges)
        {
            if (selectedPrefab == Entity.Null || !edges.IsCreated || edges.Length == 0 || edges.Length > kClearanceMaxEdges)
                return string.Empty;

            bool found = false;
            bool violation = false;
            float minimum = float.MaxValue;
            NativeQuadTree<Entity, QuadTreeBoundsXZ> tree = default;
            bool treeReady = false;
            using NativeList<Entity> candidates = new(kClearanceMaxCandidates, Allocator.Temp);
            for (int i = 0; i < edges.Length; i++)
            {
                Entity preview = edges[i];
                Temp temp = EntityManager.GetComponentData<Temp>(preview);
                if ((temp.m_Flags & (TempFlags.Delete | TempFlags.Select | TempFlags.Duplicate | TempFlags.Optional)) != 0
                    || (temp.m_Flags & TempFlags.Essential) == 0
                    || EntityManager.GetComponentData<PrefabRef>(preview).m_Prefab != selectedPrefab
                    || IsOwnedClearanceEdge(preview)
                    || !IsClearanceNetwork(preview)
                    || !TryReadClearanceComposition(preview, out NetCompositionData previewData)) continue;

                EdgeGeometry previewGeometry = EntityManager.GetComponentData<EdgeGeometry>(preview);
                Bounds2 bounds = previewGeometry.m_Bounds.xz;
                if (math.any(bounds.max - bounds.min > 2048f)) return string.Empty;
                candidates.Clear();
                // Synchronize once, only if there is an eligible preview edge.
                if (!treeReady)
                {
                    tree = m_ClearanceSearch.GetNetSearchTree(true, out Unity.Jobs.JobHandle dependency);
                    dependency.Complete();
                    treeReady = true;
                }
                ClearanceIterator iterator = new() { Bounds = bounds, Candidates = candidates };
                tree.Iterate(ref iterator);
                if (iterator.Overflow) return string.Empty;

                Edge previewEdge = EntityManager.GetComponentData<Edge>(preview);
                Bezier4x3 previewCurve = EntityManager.GetComponentData<Curve>(preview).m_Bezier;
                for (int j = 0; j < candidates.Length; j++)
                {
                    Entity existing = candidates[j];
                    if (existing == preview || existing == temp.m_Original
                        || EntityManager.HasComponent<Temp>(existing)
                        || EntityManager.HasComponent<Deleted>(existing)
                        || EntityManager.HasComponent<Hidden>(existing)
                        || !EntityManager.HasComponent<Edge>(existing)
                        || !EntityManager.HasComponent<EdgeGeometry>(existing)
                        || !EntityManager.HasComponent<Curve>(existing)
                        || IsOwnedClearanceEdge(existing)
                        || !IsClearanceNetwork(existing)
                        || !TryReadClearanceComposition(existing, out NetCompositionData existingData)) continue;

                    Edge otherEdge = EntityManager.GetComponentData<Edge>(existing);
                    if (SharesNode(previewEdge, otherEdge)) continue;
                    EdgeGeometry otherGeometry = EntityManager.GetComponentData<EdgeGeometry>(existing);
                    Bezier4x3 otherCurve = EntityManager.GetComponentData<Curve>(existing).m_Bezier;
                    // Vanilla planar intersection of the two edge footprints.
                    Bounds2 overlap = new() { min = float.MaxValue, max = float.MinValue };
                    if (!Game.Net.ValidationHelpers.Intersect(previewEdge, otherEdge, previewGeometry, otherGeometry,
                        previewData, existingData, ref overlap)) continue;

                    float2 center = (overlap.min + overlap.max) * 0.5f;
                    MathUtils.Distance(previewCurve.xz, center, out float previewT);
                    MathUtils.Distance(otherCurve.xz, center, out float otherT);
                    float previewY = MathUtils.Position(previewCurve, previewT).y;
                    float otherY = MathUtils.Position(otherCurve, otherT).y;
                    bool previewUpper = previewY > otherY;
                    NetCompositionData upper = previewUpper ? previewData : existingData;
                    if ((upper.m_Flags.m_General & CompositionFlags.General.Elevated) == 0) continue;
                    NetCompositionData lower = previewUpper ? existingData : previewData;
                    float available = math.abs(previewY - otherY) + upper.m_HeightRange.min - lower.m_SurfaceHeight.max;
                    if (!math.isfinite(available)) continue;

                    CollisionMask previewMask = NetUtils.GetCollisionMask(previewData, true);
                    CollisionMask otherMask = NetUtils.GetCollisionMask(existingData, true);
                    if ((previewMask & otherMask) == 0 || CommonUtils.ExclusiveGroundCollision(previewMask, otherMask)) continue;
                    Game.Net.ValidationHelpers.Check3DCollisionMasks(previewMask, otherMask, previewData, existingData,
                        out NetCompositionData checkedPreview, out NetCompositionData checkedExisting);

                    // Use the vanilla 3D segment intersection routine rather than
                    // comparing terrain height with a universal clearance number.
                    // Segment overload avoids stale Anarchy height-clamped edge bounds.
                    Bounds3 intersection = new() { min = float.MaxValue, max = float.MinValue };
                    bool clearanceOnly = true;
                    bool intersects = Game.Net.ValidationHelpers.Intersect(previewGeometry.m_Start, otherGeometry.m_Start, checkedPreview, checkedExisting, ref intersection, ref clearanceOnly);
                    intersects |= Game.Net.ValidationHelpers.Intersect(previewGeometry.m_Start, otherGeometry.m_End, checkedPreview, checkedExisting, ref intersection, ref clearanceOnly);
                    intersects |= Game.Net.ValidationHelpers.Intersect(previewGeometry.m_End, otherGeometry.m_Start, checkedPreview, checkedExisting, ref intersection, ref clearanceOnly);
                    intersects |= Game.Net.ValidationHelpers.Intersect(previewGeometry.m_End, otherGeometry.m_End, checkedPreview, checkedExisting, ref intersection, ref clearanceOnly);
                    found = true;
                    // Prefer a violating crossing over a non-violating one.
                    if (intersects && !violation) minimum = available;
                    else if (intersects == violation) minimum = math.min(minimum, available);
                    violation |= intersects;
                }
            }
            return found ? minimum.ToString("F2", CultureInfo.InvariantCulture) + (violation ? "|3" : "|1") : string.Empty;
        }

        private bool IsOwnedClearanceEdge(Entity entity) => EntityManager.HasComponent<Owner>(entity)
            && EntityManager.GetComponentData<Owner>(entity).m_Owner != Entity.Null;

        private bool IsClearanceNetwork(Entity entity) => EntityManager.HasComponent<Game.Net.Road>(entity)
            || EntityManager.HasComponent<Game.Net.TrainTrack>(entity)
            || EntityManager.HasComponent<Game.Net.TramTrack>(entity)
            || EntityManager.HasComponent<Game.Net.SubwayTrack>(entity)
            || (EntityManager.HasComponent<PrefabRef>(entity)
                && EntityManager.HasComponent<TrackData>(EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab));

        private bool SharesNode(Edge a, Edge b)
        {
            Entity start = OriginalNode(a.m_Start);
            Entity end = OriginalNode(a.m_End);
            return start == b.m_Start || start == b.m_End || end == b.m_Start || end == b.m_End;
        }

        private Entity OriginalNode(Entity node)
        {
            if (node != Entity.Null && EntityManager.HasComponent<Temp>(node))
            {
                Entity original = EntityManager.GetComponentData<Temp>(node).m_Original;
                if (original != Entity.Null) return original;
            }
            return node;
        }

        private bool TryReadClearanceComposition(Entity edge, out NetCompositionData data)
        {
            data = default;
            if (!EntityManager.HasComponent<Composition>(edge)) return false;
            Entity composition = EntityManager.GetComponentData<Composition>(edge).m_Edge;
            if (!EntityManager.HasComponent<NetCompositionData>(composition)
                || !EntityManager.HasBuffer<NetCompositionPiece>(composition)) return false;
            data = EntityManager.GetComponentData<NetCompositionData>(composition);
            DynamicBuffer<NetCompositionPiece> pieces = EntityManager.GetBuffer<NetCompositionPiece>(composition, true);
            if (pieces.Length == 0 || pieces.Length > 256) return false;
            // Recover the original envelope from the constituent prefab pieces:
            // Anarchy may temporarily clamp the aggregated composition range.
            float min = float.MaxValue;
            float max = float.MinValue;
            for (int i = 0; i < pieces.Length; i++)
            {
                NetCompositionPiece piece = pieces[i];
                if (!EntityManager.HasComponent<NetPieceData>(piece.m_Piece)) return false;
                Bounds1 range = EntityManager.GetComponentData<NetPieceData>(piece.m_Piece).m_HeightRange;
                min = math.min(min, range.min + piece.m_Offset.y);
                max = math.max(max, range.max + piece.m_Offset.y);
            }
            if (!math.isfinite(min) || !math.isfinite(max) || min > max) return false;
            data.m_HeightRange = new Bounds1(min, max);
            return true;
        }

        private struct ClearanceIterator : INativeQuadTreeIterator<Entity, QuadTreeBoundsXZ>, IUnsafeQuadTreeIterator<Entity, QuadTreeBoundsXZ>
        {
            public Bounds2 Bounds;
            public NativeList<Entity> Candidates;
            public bool Overflow;

            public readonly bool Intersect(QuadTreeBoundsXZ bounds) => !Overflow && MathUtils.Intersect(bounds.m_Bounds.xz, Bounds);

            public void Iterate(QuadTreeBoundsXZ bounds, Entity entity)
            {
                if (!Intersect(bounds)) return;
                for (int i = 0; i < Candidates.Length; i++)
                    if (Candidates[i] == entity) return;
                if (Candidates.Length >= kClearanceMaxCandidates)
                {
                    Overflow = true;
                    return;
                }
                Candidates.Add(entity);
            }
        }
    }
}
