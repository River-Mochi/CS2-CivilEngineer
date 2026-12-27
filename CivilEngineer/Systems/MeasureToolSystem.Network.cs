// <copyright file="MeasureToolSystem.Network.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using Colossal.Collections;
    using Colossal.Mathematics;
    using Game.Common;
    using Game.Prefabs;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class MeasureToolSystem
    {
        private const float kMarkerRadius = 60f;
        private const float kRefreshDistance = 8f;
        private const float kRefreshSeconds = 0.25f;
        private const float kMaxCacheAge = 1f;
        // A nearby unrelated network must be on roughly the same level.
        // Directly hit network endpoints still use the full 3D snap radius.
        private const float kNearbyHeightTolerance = 3f;
        private const int kMaxMarkers = 64;
        private const int kMaxSearchEntities = 384;
        private const int kMaxCandidates = 192;
        private const int kMaxConnectedEdges = 64;
        private const int kMaxFollowEdges = 32;
        private const float kCurveEndpointTolerance = 0.5f;
        private const Game.Net.Layer kEligibleLayers = Game.Net.Layer.Road | Game.Net.Layer.Pathway
            | Game.Net.Layer.TrainTrack | Game.Net.Layer.TramTrack | Game.Net.Layer.SubwayTrack
            | Game.Net.Layer.PublicTransportRoad;

        private Game.Net.SearchSystem m_NetworkSearch = null!;
        private FixedList4096Bytes<NodeCandidate> m_Candidates;
        private FixedList4096Bytes<float3> m_NearbyMarkers;
        private float2 m_SearchCenter;
        private float m_SearchTime;
        private bool m_SearchValid;
        private Entity m_ActiveSnap;
        private bool m_FollowPreviewValid;
        private Entity m_FollowPreviewFrom;
        private Entity m_FollowPreviewTo;
        private Entity m_FollowPreviewHit;
        private Entity m_FollowPreviewPointEdge;
        private float3 m_FollowPreviewStart;
        private float3 m_FollowPreviewEnd;
        private float m_FollowPreviewTime;
        private MeasuredSegment m_FollowPreview;
        private float3 m_ActiveSnapPosition;

        private static bool CanSnap => Mod.Settings?.MeasureSurface == true && Mod.Settings?.MeasureSnapNodes == true;
        private static bool CanFollow => CanSnap && Mod.Settings?.MeasureFollowNetwork == true;

        private struct NodeCandidate
        {
            public Entity Node;
            public float3 Position;
        }

        // Immutable geometry selected at click time. Not an ECS component.
        // Persistent native storage holds at most kMaxPoints of these, including closure.
        internal struct MeasuredSegment
        {
            public Bezier4x3 Curve;
            public FixedList4096Bytes<Bezier4x3> Chain;
            public bool Curved;
            public bool IsFallback;
            public float Horizontal;
            public float Length;
            public float3 Anchor;

            public readonly float3 Start => Curve.a;
            public float3 End => Chain.Length > 0 ? Chain[Chain.Length - 1].d : Curve.d;
            public float2 StartDirection => Curved ? MathUtils.Tangent(Curve.xz, 0f) : End.xz - Start.xz;
            public float2 EndDirection => Curved ? MathUtils.Tangent(Chain.Length > 0 ? Chain[Chain.Length - 1].xz : Curve.xz, 1f) : End.xz - Start.xz;

            // A followed network can still be a straight line in plan.
            // Accept only collinear, monotonically ordered control points.
            public bool HasPlanarBend
            {
                get
                {
                    if (!Curved) return false;
                    float2 delta = End.xz - Start.xz;
                    float lengthSq = math.lengthsq(delta);
                    if (lengthSq < 0.0001f) return true;
                    float previous = 0f;
                    int count = Chain.Length > 0 ? Chain.Length : 1;
                    for (int i = 0; i < count; i++)
                    {
                        Bezier4x3 curve = Chain.Length > 0 ? Chain[i] : Curve;
                        if (!CheckPlanarPoint(curve.a.xz, delta, lengthSq, ref previous)
                            || !CheckPlanarPoint(curve.b.xz, delta, lengthSq, ref previous)
                            || !CheckPlanarPoint(curve.c.xz, delta, lengthSq, ref previous)
                            || !CheckPlanarPoint(curve.d.xz, delta, lengthSq, ref previous)) return true;
                    }
                    return false;
                }
            }

            private bool CheckPlanarPoint(float2 point, float2 delta, float lengthSq, ref float previous)
            {
                float2 offset = point - Start.xz;
                float t = math.dot(offset, delta) / lengthSq;
                if (t < previous - 0.000001f || t > 1.000001f
                    || math.lengthsq(offset - delta * t) > 0.000001f) return false;
                previous = math.max(previous, t);
                return true;
            }

            public static MeasuredSegment Straight(float3 a, float3 b) => new()
            {
                Curve = new Bezier4x3(a, math.lerp(a, b, 1f / 3f), math.lerp(a, b, 2f / 3f), b),
                Horizontal = math.distance(a.xz, b.xz),
                Length = math.distance(a, b),
                Anchor = (a + b) * 0.5f,
            };

            public static MeasuredSegment NetworkChain(FixedList4096Bytes<Bezier4x3> chain)
            {
                MeasuredSegment segment = new()
                {
                    Curve = chain[0],
                    Chain = chain,
                    Curved = true,
                };
                FixedList512Bytes<float> horizontalLengths = default;
                for (int i = 0; i < chain.Length; i++)
                {
                    float horizontal = MathUtils.Length(chain[i].xz);
                    horizontalLengths.Add(horizontal);
                    segment.Horizontal += horizontal;
                    segment.Length += MathUtils.Length(chain[i]);
                }
                float remaining = segment.Horizontal * 0.5f;
                for (int i = 0; i < chain.Length; i++)
                {
                    Bezier4x3 curve = chain[i];
                    float length = horizontalLengths[i];
                    if (remaining <= length || i == chain.Length - 1)
                    {
                        Bounds1 half = new(0f, 1f);
                        segment.Anchor = MathUtils.ClampLength(curve.xz, ref half, math.clamp(remaining, 0f, length))
                            ? MathUtils.Position(curve, half.max) : MathUtils.Position(curve, 0.5f);
                        break;
                    }
                    remaining -= length;
                }
                return segment;
            }

            public static MeasuredSegment Network(Bezier4x3 curve)
            {
                float horizontal = MathUtils.Length(curve.xz);
                Bounds1 half = new(0f, 1f);
                float3 anchor = MathUtils.ClampLength(curve.xz, ref half, horizontal * 0.5f)
                    ? MathUtils.Position(curve, half.max) : MathUtils.Position(curve, 0.5f);
                return new MeasuredSegment
                {
                    Curve = curve,
                    Curved = true,
                    Horizontal = horizontal,
                    Length = MathUtils.Length(curve),
                    Anchor = anchor,
                };
            }
        }

        private void ResetNodeSearch()
        {
            m_Candidates.Clear();
            m_NearbyMarkers.Clear();
            m_SearchValid = false;
            m_FollowPreviewValid = false;
            m_ActiveSnap = Entity.Null;
        }

        private bool IsLive(Entity entity) => entity != Entity.Null && EntityManager.Exists(entity)
            && !EntityManager.HasComponent<Deleted>(entity) && !EntityManager.HasComponent<Temp>(entity)
            && !EntityManager.HasComponent<Hidden>(entity) && !EntityManager.HasComponent<Game.Net.Marker>(entity);

        private bool IsEligibleEdge(Entity entity)
        {
            if (!IsLive(entity) || !EntityManager.HasComponent<Game.Net.Edge>(entity)
                || !EntityManager.HasComponent<Game.Net.Curve>(entity)
                || !EntityManager.HasComponent<Game.Net.EdgeGeometry>(entity)
                || !EntityManager.HasComponent<PrefabRef>(entity)) return false;
            Entity prefab = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
            return EntityManager.HasComponent<NetData>(prefab)
                && (EntityManager.GetComponentData<NetData>(prefab).m_RequiredLayers & kEligibleLayers) != 0;
        }

        private bool TryReadNode(Entity entity, out float3 position)
        {
            position = default;
            if (!IsLive(entity) || !EntityManager.HasComponent<Game.Net.Node>(entity)
                || !EntityManager.HasBuffer<Game.Net.ConnectedEdge>(entity)) return false;
            DynamicBuffer<Game.Net.ConnectedEdge> edges = EntityManager.GetBuffer<Game.Net.ConnectedEdge>(entity, true);
            if (edges.Length == 0 || edges.Length > kMaxConnectedEdges) return false;
            for (int i = 0; i < edges.Length; i++)
            {
                Entity edgeEntity = edges[i].m_Edge;
                if (!IsEligibleEdge(edgeEntity)) continue;
                Game.Net.Edge edge = EntityManager.GetComponentData<Game.Net.Edge>(edgeEntity);
                if (edge.m_Start != entity && edge.m_End != entity) continue;
                position = EntityManager.GetComponentData<Game.Net.Node>(entity).m_Position;
                return math.all(math.isfinite(position));
            }
            return false;
        }

        // Resolve the actual raycast target (including owned hit geometry) first.
        // The cache is useful for nearby candidates, but is not required to snap
        // directly to an eligible node or the endpoints of an eligible edge.
        private void ResolveHitNetwork(Entity entity, out Entity hitNode, out Entity hitEdge)
        {
            hitNode = Entity.Null;
            hitEdge = Entity.Null;
            for (int i = 0; i < 4 && entity != Entity.Null && EntityManager.Exists(entity); i++)
            {
                if (TryReadNode(entity, out _))
                {
                    hitNode = entity;
                    return;
                }
                if (IsEligibleEdge(entity))
                {
                    hitEdge = entity;
                    return;
                }
                if (!EntityManager.HasComponent<Owner>(entity)) break;
                entity = EntityManager.GetComponentData<Owner>(entity).m_Owner;
            }
        }

        private void ConsiderSnap(Entity candidate, float3 point, bool sameLevel,
            ref Entity bestNode, ref float3 best, ref float bestDistance)
        {
            if (!TryReadNode(candidate, out float3 position)) return;
            if (sameLevel && math.abs(position.y - point.y) > kNearbyHeightTolerance) return;
            float distance = math.distancesq(point, position);
            if (distance > bestDistance || (bestNode != Entity.Null && distance >= bestDistance)) return;
            bestNode = candidate;
            best = position;
            bestDistance = distance;
        }

        private float3 SnapPoint(Entity hit, float3 point, out Entity node, out Entity pointEdge, out Entity hitEdge)
        {
            node = Entity.Null;
            pointEdge = Entity.Null;
            hitEdge = Entity.Null;
            if (!CanSnap) return point;

            ResolveHitNetwork(hit, out Entity hitNode, out hitEdge);
            float now = UnityEngine.Time.unscaledTime;
            RefreshCandidates(point.xz, now);

            float bestDistance = kSnapDistance * kSnapDistance;
            float3 best = point;
            // An explicitly raycast node is a stronger target than a nearby
            // node centre, particularly at wide junctions and elevated roads.
            if (TryReadNode(hitNode, out float3 hitPosition))
            {
                node = hitNode;
                best = hitPosition;
                bestDistance = math.distancesq(point, hitPosition);
            }
            if (node == Entity.Null && hitEdge != Entity.Null)
            {
                Game.Net.Edge hitEnds = EntityManager.GetComponentData<Game.Net.Edge>(hitEdge);
                ConsiderSnap(hitEnds.m_Start, point, false, ref node, ref best, ref bestDistance);
                ConsiderSnap(hitEnds.m_End, point, false, ref node, ref best, ref bestDistance);
            }
            // In follow mode the player can measure anywhere on the actual
            // raycast edge. Node-only snapping remains unchanged otherwise.
            if (node == Entity.Null && CanFollow && hitEdge != Entity.Null)
            {
                Bezier4x3 curve = EntityManager.GetComponentData<Game.Net.Curve>(hitEdge).m_Bezier;
                MathUtils.Distance(curve.xz, point.xz, out float t);
                float3 projected = MathUtils.Position(curve, math.saturate(t));
                // The raycast may hit a lane or owned sidewalk, not its center.
                // Reject another elevation instead of jumping to a stacked road.
                if (math.all(math.isfinite(projected)) && math.abs(projected.y - point.y) <= 5f)
                {
                    pointEdge = hitEdge;
                    best = projected;
                }
            }
            bool directTarget = node != Entity.Null || pointEdge != Entity.Null;

            for (int i = 0; i < m_Candidates.Length; i++)
            {
                NodeCandidate candidate = m_Candidates[i];
                float flatDistance = math.distancesq(candidate.Position.xz, point.xz);
                // Markers are limited independently of the nearest-node calculation.
                if (flatDistance <= kMarkerRadius * kMarkerRadius && m_NearbyMarkers.Length < kMaxMarkers
                    && math.abs(candidate.Position.y - point.y) <= kMarkerRadius)
                    m_NearbyMarkers.Add(candidate.Position);
                // Prefer the network actually hit by the cursor at stacked
                // crossings. Only fall back to nearby same-level nodes.
                if (!directTarget && flatDistance <= kSnapDistance * kSnapDistance)
                    ConsiderSnap(candidate.Node, point, true, ref node, ref best, ref bestDistance);
            }
            // A node hit loses the incoming edge. Keep it as a tie-breaker
            // only while snapping to an endpoint of the last successful preview.
            if (CanFollow && node != Entity.Null && hitEdge == Entity.Null && m_FollowPreviewValid && m_FollowPreview.Curved
                && m_Points.Length > 0 && math.all(m_Points[m_Points.Length - 1] == m_FollowPreviewStart)
                && (m_FollowPreviewTo == node || (m_FollowPreviewTo == Entity.Null
                    && now - m_FollowPreviewTime <= kRefreshSeconds
                    && math.distancesq(m_FollowPreviewEnd.xz, best.xz) <= 4f * kSnapDistance * kSnapDistance)))
            {
                Entity incoming = m_FollowPreviewPointEdge != Entity.Null ? m_FollowPreviewPointEdge : m_FollowPreviewHit;
                if (IsEligibleEdge(incoming))
                {
                    Game.Net.Edge ends = EntityManager.GetComponentData<Game.Net.Edge>(incoming);
                    if (ends.m_Start == node || ends.m_End == node) hitEdge = incoming;
                }
            }
            m_ActiveSnap = node != Entity.Null ? node : pointEdge;
            m_ActiveSnapPosition = best;
            return best;
        }

        private void RefreshCandidates(float2 center, float now)
        {
            bool moved = math.distancesq(m_SearchCenter, center) >= kRefreshDistance * kRefreshDistance;
            if (m_SearchValid && !moved && now - m_SearchTime < kRefreshSeconds) return;

            NativeQuadTree<Entity, QuadTreeBoundsXZ> tree = m_NetworkSearch.GetNetSearchTree(true, out Unity.Jobs.JobHandle dependency);
            // Nearby rings and proximity snapping are optional. Wait for a
            // ready tree on a later frame while preserving direct raycast hits.
            if (!dependency.IsCompleted)
            {
                if (moved || now - m_SearchTime >= kMaxCacheAge)
                {
                    m_Candidates.Clear();
                    m_SearchValid = false;
                }
                return;
            }

            // Complete even a finished job to release Unity's safety handles.
            // The tree is read only on this thread and never retained.
            dependency.Complete();
            m_SearchCenter = center;
            m_SearchTime = now;
            m_SearchValid = true;
            if (!CollectCandidates(tree, center, kMarkerRadius + kRefreshDistance)
                && !CollectCandidates(tree, center, kSnapDistance + kRefreshDistance))
                m_Candidates.Clear();
        }

        private bool CollectCandidates(NativeQuadTree<Entity, QuadTreeBoundsXZ> tree, float2 center, float radius)
        {
            m_Candidates.Clear();
            NodeSearchIterator iterator = new()
            {
                Bounds = new Bounds2 { min = center - radius, max = center + radius },
            };
            tree.Iterate(ref iterator);
            if (iterator.Overflow) return false;

            for (int i = 0; i < iterator.Entities.Length; i++)
            {
                Entity entity = iterator.Entities[i];
                if (!IsLive(entity)) continue;
                if (EntityManager.HasComponent<Game.Net.Node>(entity))
                {
                    if (!AddCandidate(entity, center, radius)) return false;
                }
                else if (IsEligibleEdge(entity))
                {
                    Game.Net.Edge edge = EntityManager.GetComponentData<Game.Net.Edge>(entity);
                    if (!AddCandidate(edge.m_Start, center, radius) || !AddCandidate(edge.m_End, center, radius)) return false;
                }
            }
            return true;
        }

        private bool AddCandidate(Entity node, float2 center, float radius)
        {
            for (int i = 0; i < m_Candidates.Length; i++)
                if (m_Candidates[i].Node == node) return true;
            if (!TryReadNode(node, out float3 position) || math.distancesq(position.xz, center) > radius * radius)
                return true;
            if (m_Candidates.Length >= kMaxCandidates) return false;
            // Nearest markers first. This bounded insertion runs only on a
            // cache refresh, independently of the nearest-node snap test.
            NodeCandidate candidate = new() { Node = node, Position = position };
            m_Candidates.Add(candidate);
            int index = m_Candidates.Length - 1;
            float distance = math.distancesq(position.xz, center);
            while (index > 0 && math.distancesq(m_Candidates[index - 1].Position.xz, center) > distance)
            {
                m_Candidates[index] = m_Candidates[index - 1];
                index--;
            }
            m_Candidates[index] = candidate;
            return true;
        }

        private struct NodeSearchIterator : INativeQuadTreeIterator<Entity, QuadTreeBoundsXZ>, IUnsafeQuadTreeIterator<Entity, QuadTreeBoundsXZ>
        {
            public Bounds2 Bounds;
            public FixedList4096Bytes<Entity> Entities;
            public bool Overflow;

            public readonly bool Intersect(QuadTreeBoundsXZ bounds) => !Overflow && MathUtils.Intersect(bounds.m_Bounds.xz, Bounds);

            public void Iterate(QuadTreeBoundsXZ bounds, Entity entity)
            {
                if (!Intersect(bounds)) return;
                for (int i = 0; i < Entities.Length; i++)
                    if (Entities[i] == entity) return;
                if (Entities.Length >= kMaxSearchEntities)
                {
                    Overflow = true;
                    return;
                }
                Entities.Add(entity);
            }
        }

        private uint m_FollowFallbackReported;

        private MeasuredSegment FollowFallback(float3 start, float3 end, int reason, string description)
        {
            m_LastFollowReason = description;
            uint bit = 1u << reason;
            if ((m_FollowFallbackReported & bit) == 0)
            {
                m_FollowFallbackReported |= bit;
                CS2Shared.RiverMochi.LogUtils.Info("[Ruler] Follow curve: used straight-line fallback: " + description);
            }
            MeasuredSegment segment = MeasuredSegment.Straight(start, end);
            segment.IsFallback = true;
            return segment;
        }

        // Try both directions from the first node. Never choose a branch at
        // an intermediate junction or guess between two successful routes.
        private bool TryFollowChain(Entity from, Entity target, float3 start, float3 end, out MeasuredSegment segment,
            Entity excludedA = default, Entity excludedB = default, Entity finalEdge = default)
        {
            segment = default;
            // At a snapped endpoint the incoming road identifies the last edge.
            // Walk from that edge so unrelated arms cannot exhaust the search budget.
            if (finalEdge != Entity.Null)
            {
                int steps = kMaxFollowEdges;
                if (finalEdge == excludedA || finalEdge == excludedB
                    || !TryWalkChain(target, from, finalEdge, end, start, ref steps,
                        out FixedList4096Bytes<Bezier4x3> backwards, out _, excludedA, excludedB))
                    return false;
                FixedList4096Bytes<Bezier4x3> forward = default;
                for (int i = backwards.Length - 1; i >= 0; i--)
                    forward.Add(MathUtils.Invert(backwards[i]));
                segment = MeasuredSegment.NetworkChain(forward);
                return ValidFollowSegment(segment);
            }

            DynamicBuffer<Game.Net.ConnectedEdge> edges = EntityManager.GetBuffer<Game.Net.ConnectedEdge>(from, true);
            if (edges.Length > kMaxConnectedEdges) return false;
            FixedList4096Bytes<Bezier4x3> found = default;
            int remainingSteps = kMaxConnectedEdges;
            for (int i = 0; i < edges.Length; i++)
            {
                Entity first = edges[i].m_Edge;
                if (first == excludedA || first == excludedB || !IsEligibleEdge(first)) continue;
                if (remainingSteps <= 0) return false;
                if (!TryWalkChain(from, target, first, start, end, ref remainingSteps,
                    out FixedList4096Bytes<Bezier4x3> chain, out bool budgetExhausted, excludedA, excludedB))
                {
                    if (budgetExhausted) return false;
                    continue;
                }
                if (found.Length != 0) return false;
                found = chain;
            }
            if (found.Length == 0) return false;
            segment = MeasuredSegment.NetworkChain(found);
            return math.isfinite(segment.Horizontal) && math.isfinite(segment.Length) && segment.Length > 0.01f;
        }

        // Only for endpoints already matched by entity. A network curve can
        // end short of the node centre. Move the adjacent handle with the
        // endpoint to preserve its tangent. Never modify the ECS component.
        private static bool AlignEndpoint(ref Bezier4x3 curve, bool atStart, float3 node)
        {
            float3 offset = node - (atStart ? curve.a : curve.d);
            if (!math.all(math.isfinite(offset)) || math.abs(offset.y) > kNearbyHeightTolerance
                || math.lengthsq(offset.xz) > kSnapDistance * kSnapDistance) return false;
            if (atStart)
            {
                curve.a = node;
                curve.b += offset;
            }
            else
            {
                curve.c += offset;
                curve.d = node;
            }
            return true;
        }

        private bool TryWalkChain(Entity from, Entity target, Entity edgeEntity, float3 start, float3 end,
            ref int remainingSteps, out FixedList4096Bytes<Bezier4x3> chain, out bool budgetExhausted,
            Entity excludedA, Entity excludedB)
        {
            chain = default;
            budgetExhausted = false;
            FixedList512Bytes<Entity> visited = default;
            visited.Add(from);
            Entity current = from;
            float3 position = start;
            for (int step = 0; step < kMaxFollowEdges; step++)
            {
                if (remainingSteps <= 0)
                {
                    budgetExhausted = true;
                    return false;
                }
                remainingSteps--;
                if (!IsEligibleEdge(edgeEntity)) return false;
                Game.Net.Edge edge = EntityManager.GetComponentData<Game.Net.Edge>(edgeEntity);
                if (edge.m_Start != current && edge.m_End != current) return false;
                Entity next = edge.m_Start == current ? edge.m_End : edge.m_Start;
                for (int j = 0; j < visited.Length; j++)
                    if (visited[j] == next) return false;
                if (!TryReadNode(next, out float3 nextPosition)) return false;
                Bezier4x3 curve = EntityManager.GetComponentData<Game.Net.Curve>(edgeEntity).m_Bezier;
                if (edge.m_Start != current) curve = MathUtils.Invert(curve);
                float toleranceSq = kCurveEndpointTolerance * kCurveEndpointTolerance;
                if (!math.all(math.isfinite(curve.a)) || !math.all(math.isfinite(curve.b))
                    || !math.all(math.isfinite(curve.c)) || !math.all(math.isfinite(curve.d))
                    || !AlignEndpoint(ref curve, true, position)
                    || !AlignEndpoint(ref curve, false, nextPosition)) return false;
                chain.Add(curve);
                if (next == target) return math.distancesq(nextPosition, end) <= toleranceSq;
                visited.Add(next);
                DynamicBuffer<Game.Net.ConnectedEdge> connected = EntityManager.GetBuffer<Game.Net.ConnectedEdge>(next, true);
                if (connected.Length > kMaxConnectedEdges) return false;
                Entity continuation = Entity.Null;
                for (int j = 0; j < connected.Length; j++)
                {
                    Entity candidate = connected[j].m_Edge;
                    if (candidate == edgeEntity || candidate == excludedA || candidate == excludedB || !IsEligibleEdge(candidate)) continue;
                    Game.Net.Edge candidateEnds = EntityManager.GetComponentData<Game.Net.Edge>(candidate);
                    if (candidateEnds.m_Start != next && candidateEnds.m_End != next) continue;
                    if (continuation != Entity.Null && continuation != candidate) return false;
                    continuation = candidate;
                }
                if (continuation == Entity.Null) return false;
                current = next;
                position = nextPosition;
                edgeEntity = continuation;
            }
            return false;
        }

        // Measure a clipped portion of an existing centerline without changing
        // the network. Recheck the saved point against the current geometry.
        private bool TryReadPointCurve(Entity edge, float3 point, out Bezier4x3 curve, out float t)
        {
            curve = default;
            t = 0f;
            if (!IsEligibleEdge(edge)) return false;
            curve = EntityManager.GetComponentData<Game.Net.Curve>(edge).m_Bezier;
            if (!math.all(math.isfinite(curve.a)) || !math.all(math.isfinite(curve.b))
                || !math.all(math.isfinite(curve.c)) || !math.all(math.isfinite(curve.d))) return false;
            MathUtils.Distance(curve.xz, point.xz, out t);
            if (!math.isfinite(t)) return false;
            t = math.saturate(t);
            return math.distancesq(MathUtils.Position(curve, t), point)
                <= kCurveEndpointTolerance * kCurveEndpointTolerance;
        }

        private static Bezier4x3 CutDirected(Bezier4x3 curve, float from, float to)
        {
            Bezier4x3 cut = MathUtils.Cut(curve: curve, t: new float2(math.min(from, to), math.max(from, to)));
            return from <= to ? cut : MathUtils.Invert(cut);
        }

        private static bool ValidFollowSegment(MeasuredSegment segment)
            => math.isfinite(segment.Horizontal) && math.isfinite(segment.Length) && segment.Length > 0.01f;

        private bool TryFollowPartial(Entity fromNode, Entity fromEdge, float3 start, Entity toNode, Entity toEdge,
            float3 end, out MeasuredSegment segment, Entity finalEdge = default)
        {
            segment = default;
            Bezier4x3 first = default;
            Bezier4x3 last = default;
            float fromT = 0f;
            float toT = 0f;
            if (fromEdge != Entity.Null && !TryReadPointCurve(fromEdge, start, out first, out fromT)) return false;
            if (toEdge != Entity.Null && !TryReadPointCurve(toEdge, end, out last, out toT)) return false;
            if (fromEdge != Entity.Null && fromEdge == toEdge)
            {
                segment = MeasuredSegment.Network(CutDirected(first, fromT, toT));
                return ValidFollowSegment(segment);
            }

            // A point and an endpoint of the same edge have a direct route.
            // Do not search around a loop when that edge was explicitly hit.
            if (fromEdge != Entity.Null && toEdge == Entity.Null)
            {
                Game.Net.Edge edge = EntityManager.GetComponentData<Game.Net.Edge>(fromEdge);
                if (toNode == edge.m_Start || toNode == edge.m_End)
                {
                    float t = toNode == edge.m_Start ? 0f : 1f;
                    Bezier4x3 clipped = CutDirected(first, fromT, t);
                    if (!AlignEndpoint(ref clipped, false, end)) return false;
                    segment = MeasuredSegment.Network(clipped);
                    return ValidFollowSegment(segment);
                }
            }
            if (toEdge != Entity.Null && fromEdge == Entity.Null)
            {
                Game.Net.Edge edge = EntityManager.GetComponentData<Game.Net.Edge>(toEdge);
                if (fromNode == edge.m_Start || fromNode == edge.m_End)
                {
                    float t = fromNode == edge.m_Start ? 0f : 1f;
                    Bezier4x3 clipped = CutDirected(last, t, toT);
                    if (!AlignEndpoint(ref clipped, true, start)) return false;
                    segment = MeasuredSegment.Network(clipped);
                    return ValidFollowSegment(segment);
                }
            }

            // For a partial edge, try each endpoint. For a snapped node,
            // there is only one candidate. Never select between two routes.
            Game.Net.Edge fromEnds = fromEdge == Entity.Null ? default : EntityManager.GetComponentData<Game.Net.Edge>(fromEdge);
            Game.Net.Edge toEnds = toEdge == Entity.Null ? default : EntityManager.GetComponentData<Game.Net.Edge>(toEdge);
            FixedList4096Bytes<Bezier4x3> found = default;
            for (int a = 0; a < (fromEdge == Entity.Null ? 1 : 2); a++)
            {
                Entity from = fromEdge == Entity.Null ? fromNode : a == 0 ? fromEnds.m_Start : fromEnds.m_End;
                if (!TryReadNode(from, out float3 fromPosition)) continue;
                if (fromEdge == Entity.Null && math.distancesq(fromPosition, start)
                    > kCurveEndpointTolerance * kCurveEndpointTolerance) continue;
                for (int b = 0; b < (toEdge == Entity.Null ? 1 : 2); b++)
                {
                    Entity to = toEdge == Entity.Null ? toNode : b == 0 ? toEnds.m_Start : toEnds.m_End;
                    if (!TryReadNode(to, out float3 toPosition)) continue;
                    if (toEdge == Entity.Null && math.distancesq(toPosition, end)
                        > kCurveEndpointTolerance * kCurveEndpointTolerance) continue;
                    if (from == to && finalEdge != Entity.Null && fromEdge != finalEdge) continue;
                    MeasuredSegment middle = default;
                    if (from != to && !TryFollowChain(from, to, fromPosition, toPosition, out middle, fromEdge, toEdge, finalEdge))
                        continue;
                    FixedList4096Bytes<Bezier4x3> chain = default;
                    if (fromEdge != Entity.Null && math.abs(fromT - a) > 0.00001f)
                    {
                        Bezier4x3 clipped = CutDirected(first, fromT, a);
                        if (!AlignEndpoint(ref clipped, false, fromPosition)) continue;
                        chain.Add(clipped);
                    }
                    if (from != to)
                    {
                        if (middle.Chain.Length == 0) chain.Add(middle.Curve);
                        else for (int i = 0; i < middle.Chain.Length; i++) chain.Add(middle.Chain[i]);
                    }
                    if (toEdge != Entity.Null && math.abs(toT - b) > 0.00001f)
                    {
                        Bezier4x3 clipped = CutDirected(last, b, toT);
                        if (!AlignEndpoint(ref clipped, true, toPosition)) continue;
                        chain.Add(clipped);
                    }
                    if (chain.Length == 0) continue;
                    if (found.Length != 0) return false;
                    found = chain;
                }
            }
            if (found.Length == 0) return false;
            segment = MeasuredSegment.NetworkChain(found);
            return ValidFollowSegment(segment);
        }

        // Cache only the live preview. Committed clicks always resolve current
        // network geometry, so edits by other tools cannot commit stale curves.
        private MeasuredSegment CreatePreviewSegment(float3 point, Entity node, Entity pointEdge, Entity hitEdge)
        {
            int index = m_Points.Length - 1;
            Entity from = m_PointNodes[index];
            float3 start = m_Points[index];
            if (!CanFollow || (from == Entity.Null && m_PointEdges[index] == Entity.Null)
                || (node == Entity.Null && pointEdge == Entity.Null) || (from != Entity.Null && from == node))
            {
                m_FollowPreviewValid = false;
                return MeasuredSegment.Straight(start, point);
            }

            float now = UnityEngine.Time.unscaledTime;
            if (m_FollowPreviewValid && from == m_FollowPreviewFrom && node == m_FollowPreviewTo
                && hitEdge == m_FollowPreviewHit && pointEdge == m_FollowPreviewPointEdge && math.all(start == m_FollowPreviewStart)
                && math.all(point == m_FollowPreviewEnd) && now - m_FollowPreviewTime < kRefreshSeconds)
                return m_FollowPreview;

            m_FollowPreview = ResolveSegment(point, node, pointEdge, hitEdge);
            m_FollowPreviewPointEdge = pointEdge;
            m_FollowPreviewFrom = from;
            m_FollowPreviewTo = node;
            m_FollowPreviewHit = hitEdge;
            m_FollowPreviewStart = start;
            m_FollowPreviewEnd = point;
            m_FollowPreviewTime = now;
            m_FollowPreviewValid = true;
            return m_FollowPreview;
        }

        private MeasuredSegment CreateSegment(float3 point, Entity node, Entity pointEdge, Entity hitEdge)
        {
            MeasuredSegment result = ResolveSegment(point, node, pointEdge, hitEdge);
            if (result.IsFallback)
            {
                int last = m_Points.Length - 1;
                CS2Shared.RiverMochi.LogUtils.Info($"[Ruler] Follow curve: committed straight-line fallback: node {m_PointNodes[last]} to {node}, edge {m_PointEdges[last]} to {pointEdge}, hit {hitEdge}, reason {m_LastFollowReason}");
            }
            return result;
        }

        private string m_LastFollowReason = string.Empty;

        private MeasuredSegment ResolveSegment(float3 point, Entity node, Entity pointEdge, Entity hitEdge)
        {
            int index = m_Points.Length - 1;
            float3 start = m_Points[index];
            Entity from = m_PointNodes[index];
            if (!CanFollow) return MeasuredSegment.Straight(start, point);
            Entity fromEdge = m_PointEdges[index];
            if (fromEdge != Entity.Null || pointEdge != Entity.Null)
            {
                if ((from == Entity.Null && fromEdge == Entity.Null) || (node == Entity.Null && pointEdge == Entity.Null))
                    return MeasuredSegment.Straight(start, point);
                if (TryFollowPartial(from, fromEdge, start, node, pointEdge, point, out MeasuredSegment partial))
                    return partial;
                if (node != Entity.Null && hitEdge != Entity.Null && pointEdge == Entity.Null
                    && TryFollowPartial(from, fromEdge, start, node, pointEdge, point, out partial, hitEdge))
                    return partial;
                return FollowFallback(start, point, 6, "no unambiguous partial-edge route");
            }
            if (from == node || from == Entity.Null || node == Entity.Null)
                return MeasuredSegment.Straight(start, point);
            if (!TryReadNode(from, out float3 currentStart) || !TryReadNode(node, out float3 currentEnd))
                return FollowFallback(start, point, 0, "node unavailable");
            if (math.distancesq(start, currentStart) > 0.01f || math.distancesq(point, currentEnd) > 0.01f)
                return FollowFallback(start, point, 1, "node position changed");

            DynamicBuffer<Game.Net.ConnectedEdge> edges = EntityManager.GetBuffer<Game.Net.ConnectedEdge>(from, true);
            Entity selected = Entity.Null;
            bool ambiguous = false;
            for (int i = 0; i < edges.Length; i++)
            {
                Entity candidate = edges[i].m_Edge;
                if (!IsEligibleEdge(candidate)) continue;
                Game.Net.Edge edge = EntityManager.GetComponentData<Game.Net.Edge>(candidate);
                if (!((edge.m_Start == from && edge.m_End == node) || (edge.m_End == from && edge.m_Start == node))) continue;
                if (candidate == hitEdge)
                {
                    selected = candidate;
                    ambiguous = false;
                    break;
                }
                if (selected != Entity.Null && selected != candidate) ambiguous = true;
                selected = candidate;
            }
            if (selected == Entity.Null)
            {
                if (hitEdge != Entity.Null && TryFollowChain(from, node, start, point, out MeasuredSegment chain, finalEdge: hitEdge))
                    return chain;
                if (TryFollowChain(from, node, start, point, out chain))
                    return chain;
                return FollowFallback(start, point, 2, "no unambiguous connected chain");
            }
            if (ambiguous) return FollowFallback(start, point, 3, "parallel edges ambiguous");

            Game.Net.Edge ends = EntityManager.GetComponentData<Game.Net.Edge>(selected);
            Bezier4x3 curve = EntityManager.GetComponentData<Game.Net.Curve>(selected).m_Bezier;
            if (ends.m_Start != from) curve = MathUtils.Invert(curve);
            if (!math.all(math.isfinite(curve.a)) || !math.all(math.isfinite(curve.b))
                || !math.all(math.isfinite(curve.c)) || !math.all(math.isfinite(curve.d))
                || !AlignEndpoint(ref curve, true, start)
                || !AlignEndpoint(ref curve, false, point))
                return FollowFallback(start, point, 4, "invalid curve or endpoint mismatch");

            MeasuredSegment segment = MeasuredSegment.Network(curve);
            return math.isfinite(segment.Horizontal) && math.isfinite(segment.Length)
                && segment.Length > 0.01f ? segment : FollowFallback(start, point, 5, "invalid curve length");
        }
    }
}
