using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Services.Geometry
{
    internal static class PolygonMeshGeneration
    {
        private const int MaximumRefinementIterations = 256;
        private const int MaximumBoundaryNodes = 512;

        internal static PolygonMeshResult Generate(
            IReadOnlyList<Node> boundaryNodes, int startingNodeId, int startingPlateId,
            double minimumAngleDegrees, double maximumEdgeLength)
        {
            ArgumentNullException.ThrowIfNull(boundaryNodes);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(startingNodeId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(startingPlateId);
            if (!double.IsFinite(minimumAngleDegrees) || minimumAngleDegrees <= 0 || minimumAngleDegrees >= 60)
                throw new ArgumentOutOfRangeException(nameof(minimumAngleDegrees));
            if (!double.IsFinite(maximumEdgeLength) || maximumEdgeLength < 0)
                throw new ArgumentOutOfRangeException(nameof(maximumEdgeLength));

            var boundary = boundaryNodes.Take(MaximumBoundaryNodes + 1).ToList();
            if (boundary.Count < 3 || boundary.Count > MaximumBoundaryNodes)
                throw new ArgumentException("Supply between 3 and 512 boundary nodes.", nameof(boundaryNodes));
            var coordinates = new SpatialPoint[boundary.Count];
            var boundaryIds = new HashSet<int>();
            for (int i = 0; i < boundary.Count; i++)
            {
                Node node = boundary[i];
                if (node is null || node.Id <= 0 || !boundaryIds.Add(node.Id))
                    throw new ArgumentException("Supply nonnull boundary nodes with unique positive IDs and omit the closing duplicate.", nameof(boundaryNodes));
                coordinates[i] = new SpatialPoint(node.X, node.Y, node.Z);
                if (!coordinates[i].IsFinite)
                    throw new ArgumentException("Boundary coordinates must be finite.", nameof(boundaryNodes));
            }

            var frame = PlanarFrame.FromBoundary(coordinates);
            var originalLoop = coordinates.Select(frame.ToPlanar).ToList();
            ValidateSimplePolygon(originalLoop);
            double area = SignedArea(originalLoop);
            bool reverse = area < 0;
            var loop = new List<PlanarPoint>(originalLoop);
            if (reverse) loop.Reverse();

            var world = originalLoop.Zip(coordinates).ToDictionary(item => item.First, item => item.Second);
            var triangles = EarClipTriangulate(loop);
            var constraints = BuildBoundarySegments(loop);
            DelaunayizeByFlips(triangles, constraints);
            double edgeLimit = maximumEdgeLength == 0 ? 0 : Math.Max(double.Epsilon, maximumEdgeLength / frame.Scale);
            var created = Refine(triangles, constraints, world, frame, minimumAngleDegrees, edgeLimit);
            ValidateTopology(triangles, constraints, Math.Abs(area));
            return BuildResult(boundary, originalLoop, triangles, created, world, boundaryIds, frame,
                startingNodeId, startingPlateId, reverse, minimumAngleDegrees, edgeLimit);
        }

        private static void ValidateSimplePolygon(List<PlanarPoint> loop)
        {
            for (int i = 0; i < loop.Count; i++)
            {
                for (int j = i + 1; j < loop.Count; j++)
                    if (loop[i].DistanceTo(loop[j]) <= 1e-10)
                        throw new ArgumentException("Boundary coordinates must be distinct.", "boundaryNodes");
                var previous = loop[(i + loop.Count - 1) % loop.Count];
                var current = loop[i];
                var next = loop[(i + 1) % loop.Count];
                if (LiesOnSegment(next, previous, current) || LiesOnSegment(previous, current, next))
                    throw new ArgumentException("Adjacent edges overlap.", "boundaryNodes");
                for (int j = i + 1; j < loop.Count; j++)
                {
                    if (j == i + 1 || (i == 0 && j == loop.Count - 1)) continue;
                    var a = loop[i]; var b = loop[(i + 1) % loop.Count];
                    var c = loop[j]; var d = loop[(j + 1) % loop.Count];
                    double abC = Cross(b - a, c - a), abD = Cross(b - a, d - a);
                    double cdA = Cross(d - c, a - c), cdB = Cross(d - c, b - c);
                    if ((abC * abD < 0 && cdA * cdB < 0) ||
                        LiesOnSegment(a, c, d) || LiesOnSegment(b, c, d) ||
                        LiesOnSegment(c, a, b) || LiesOnSegment(d, a, b))
                        throw new ArgumentException("Boundary edges must not cross or touch nonadjacent edges.", "boundaryNodes");
                }
            }
            if (Math.Abs(SignedArea(loop)) <= 1e-12)
                throw new ArgumentException("The polygon has negligible area at its coordinate scale.", "boundaryNodes");
        }

        private static void ValidateTopology(List<MeshTriangle> triangles, List<Segment> constraints, double area)
        {
            var edges = new Dictionary<Segment, int>();
            double coveredArea = 0;
            foreach (MeshTriangle triangle in triangles)
            {
                coveredArea += Cross(triangle.B - triangle.A, triangle.C - triangle.A) / 2;
                foreach (Segment edge in triangle.Edges)
                    edges[edge] = edges.TryGetValue(edge, out int count) ? count + 1 : 1;
            }

            var boundary = new HashSet<Segment>(constraints);
            if (edges.Any(edge => edge.Value != (boundary.Contains(edge.Key) ? 1 : 2)) ||
                constraints.Any(edge => !edges.ContainsKey(edge)) ||
                Math.Abs(coveredArea - area) > 1e-9 * area + 1e-14)
                throw new InvalidOperationException("The triangulation did not preserve the polygon boundary and area.");
        }

        private static PolygonMeshResult BuildResult(
            List<Node> boundary, List<PlanarPoint> originalLoop, List<MeshTriangle> triangles, List<PlanarPoint> created,
            Dictionary<PlanarPoint, SpatialPoint> world, HashSet<int> boundaryIds, PlanarFrame frame,
            int startingNodeId, int startingPlateId, bool reverse, double minimumAngleDegrees, double edgeLimit)
        {
            var result = new PolygonMeshResult { BoundaryNodes = boundary };
            var nodes = new Dictionary<PlanarPoint, Node>();
            for (int i = 0; i < boundary.Count; i++)
                nodes.Add(originalLoop[i], boundary[i]);
            for (int i = 0; i < created.Count; i++)
            {
                int id = checked(startingNodeId + i);
                if (boundaryIds.Contains(id))
                    throw new ArgumentException("Generated node IDs overlap boundary IDs.", nameof(startingNodeId));
                var point = world[created[i]];
                var node = new Node(id, point.X, point.Y, point.Z);
                nodes.Add(created[i], node);
                result.InteriorNodes.Add(node);
            }

            double minimumAngle = 180;
            double longestEdge = 0;
            for (int i = 0; i < triangles.Count; i++)
            {
                MeshTriangle triangle = triangles[i];
                var a = world[triangle.A];
                var b = world[triangle.B];
                var c = world[triangle.C];
                var planarA = frame.ToPlanar(a);
                if (!(Cross(frame.ToPlanar(b) - planarA, frame.ToPlanar(c) - planarA) > 1e-15))
                    throw new InvalidOperationException("A triangle cannot be represented at the supplied global coordinate precision.");

                SpatialPoint ab = frame.Offset(b) - frame.Offset(a);
                SpatialPoint ac = frame.Offset(c) - frame.Offset(a);
                SpatialPoint bc = frame.Offset(c) - frame.Offset(b);
                minimumAngle = Math.Min(minimumAngle, Math.Min(Angle(ab, ac), Math.Min(Angle(-ab, bc), Angle(-ac, -bc))));
                longestEdge = Math.Max(longestEdge, Math.Max(ab.Length, Math.Max(ac.Length, bc.Length)));
                var plate = new Plate(nodes[triangle.A], nodes[reverse ? triangle.C : triangle.B],
                    nodes[reverse ? triangle.B : triangle.C]) { Id = checked(startingPlateId + i) };
                result.Plates.Add(plate);
            }
            result.AchievedMinimumAngleDegrees = minimumAngle;
            result.ReachedTargetQuality = minimumAngle + 1e-8 >= minimumAngleDegrees &&
                (edgeLimit == 0 || longestEdge <= edgeLimit * (1 + 1e-10));
            return result;

            static double Angle(SpatialPoint first, SpatialPoint second) =>
                Math.Atan2(first.Cross(second).Length, first.Dot(second)) * (180 / Math.PI);
        }

        private static List<MeshTriangle> EarClipTriangulate(List<PlanarPoint> boundaryLoop)
        {
            List<PlanarPoint> remaining = new List<PlanarPoint>(boundaryLoop);
            List<MeshTriangle> triangles = new List<MeshTriangle>();

            int guardIterations = remaining.Count * remaining.Count + 8;
            while (remaining.Count > 3 && guardIterations-- > 0)
            {
                bool clipped = false;
                for (int index = 0; index < remaining.Count; index++)
                {
                    PlanarPoint previous = remaining[(index - 1 + remaining.Count) % remaining.Count];
                    PlanarPoint current = remaining[index];
                    PlanarPoint next = remaining[(index + 1) % remaining.Count];

                    if (IsConvexVertex(previous, current, next) && IsEar(remaining, index))
                    {
                        triangles.Add(new MeshTriangle(previous, current, next));
                        remaining.RemoveAt(index);
                        clipped = true;
                        break;
                    }
                }

                if (!clipped)
                {
                    throw new ArgumentException("The polygon cannot be triangulated reliably at its coordinate scale.", "boundaryNodes");
                }
            }

            if (remaining.Count == 3)
            {
                triangles.Add(new MeshTriangle(remaining[0], remaining[1], remaining[2]));
            }

            return triangles;
        }

        private static bool IsConvexVertex(PlanarPoint previous, PlanarPoint current, PlanarPoint next)
        {
            return Cross(current - previous, next - current) > 0.0;
        }

        private static bool IsEar(List<PlanarPoint> polygon, int vertexIndex)
        {
            PlanarPoint previous = polygon[(vertexIndex - 1 + polygon.Count) % polygon.Count];
            PlanarPoint current = polygon[vertexIndex];
            PlanarPoint next = polygon[(vertexIndex + 1) % polygon.Count];

            for (int index = 0; index < polygon.Count; index++)
            {
                if (index == vertexIndex ||
                    index == (vertexIndex - 1 + polygon.Count) % polygon.Count ||
                    index == (vertexIndex + 1) % polygon.Count)
                {
                    continue;
                }

                if (PointInOrOnTriangle(polygon[index], previous, current, next))
                {
                    return false;
                }
            }

            return true;
        }

        private static void DelaunayizeByFlips(List<MeshTriangle> triangles, List<Segment> constraints)
        {
            var constrained = new HashSet<Segment>(constraints);
            // Rebuild edge adjacency each sweep so each candidate flip uses its two incident triangles.
            for (int sweep = 0; sweep < 16; sweep++)
            {
                var adjacency = new Dictionary<Segment, List<int>>();
                for (int i = 0; i < triangles.Count; i++)
                {
                    foreach (Segment edge in triangles[i].Edges)
                    {
                        if (!adjacency.TryGetValue(edge, out List<int> incident))
                            adjacency.Add(edge, incident = new List<int>());
                        incident.Add(i);
                    }
                }
                bool changed = false;
                var touched = new HashSet<int>();
                foreach (var edge in adjacency)
                {
                    if (edge.Value.Count != 2 || constrained.Contains(edge.Key)) continue;
                    int first = edge.Value[0], second = edge.Value[1];
                    if (touched.Contains(first) || touched.Contains(second)) continue;
                    if (TryFlipSharedEdge(triangles, first, second, constrained))
                    {
                        touched.Add(first); touched.Add(second);
                        changed = true;
                    }
                }
                if (!changed) return;
            }
        }

        private static bool TryFlipSharedEdge(List<MeshTriangle> triangles, int firstIndex, int secondIndex, HashSet<Segment> constrainedEdges)
        {
            MeshTriangle first = triangles[firstIndex];
            MeshTriangle second = triangles[secondIndex];

            if (!TryGetSharedEdgeAndOpposites(first, second, out PlanarPoint shared1, out PlanarPoint shared2, out PlanarPoint opposite1, out PlanarPoint opposite2))
            {
                return false;
            }

            if (constrainedEdges.Contains(new Segment(shared1, shared2)))
            {
                return false;
            }

            if (!IsConvexQuadrilateral(shared1, opposite1, shared2, opposite2))
            {
                return false;
            }

            if (!IsInCircumcircle(first, opposite2))
            {
                return false;
            }

            triangles[firstIndex] = new MeshTriangle(shared1, opposite1, opposite2);
            triangles[secondIndex] = new MeshTriangle(opposite1, shared2, opposite2);
            return true;
        }

        private static bool TryGetSharedEdgeAndOpposites(
            MeshTriangle first,
            MeshTriangle second,
            out PlanarPoint shared1,
            out PlanarPoint shared2,
            out PlanarPoint opposite1,
            out PlanarPoint opposite2)
        {
            shared1 = default;
            shared2 = default;
            opposite1 = default;
            opposite2 = default;

            PlanarPoint[] firstPoints = first.Points;
            PlanarPoint[] secondPoints = second.Points;
            List<PlanarPoint> shared = firstPoints.Where(point => secondPoints.Contains(point)).ToList();
            if (shared.Count != 2)
            {
                return false;
            }

            PlanarPoint sharedFirst = shared[0];
            PlanarPoint sharedSecond = shared[1];
            shared1 = sharedFirst;
            shared2 = sharedSecond;
            opposite1 = firstPoints.Single(point => point != sharedFirst && point != sharedSecond);
            opposite2 = secondPoints.Single(point => point != sharedFirst && point != sharedSecond);
            return true;
        }

        private static bool IsConvexQuadrilateral(PlanarPoint shared1, PlanarPoint opposite1, PlanarPoint shared2, PlanarPoint opposite2)
        {
            double firstSide = Cross(shared2 - shared1, opposite1 - shared1);
            double secondSide = Cross(shared2 - shared1, opposite2 - shared1);
            double thirdSide = Cross(opposite2 - opposite1, shared1 - opposite1);
            double fourthSide = Cross(opposite2 - opposite1, shared2 - opposite1);
            return firstSide * secondSide < -1e-24 && thirdSide * fourthSide < -1e-24 &&
                Math.Min(Math.Abs(thirdSide), Math.Abs(fourthSide)) > 1e-15;
        }

        private static List<PlanarPoint> Refine(
            List<MeshTriangle> triangles, List<Segment> constraints, Dictionary<PlanarPoint, SpatialPoint> world,
            PlanarFrame frame, double minimumAngleDegrees, double edgeLimit)
        {
            var created = new List<PlanarPoint>();
            var positions = new HashSet<SpatialPoint>(world.Values);
            for (int iteration = 0; iteration < MaximumRefinementIterations; iteration++)
            {
                var poor = triangles.Find(triangle => !MeetsQuality(triangle, minimumAngleDegrees, edgeLimit));
                if (poor is null) break;

                PlanarPoint point = Circumcenter(poor);
                MeshTriangle containing = double.IsFinite(point.X) && double.IsFinite(point.Z)
                    ? triangles.Find(t => PointInOrOnTriangle(point, t.A, t.B, t.C))
                    : null;
                if (containing is null)
                {
                    containing = poor;
                    point = new PlanarPoint((poor.A.X + poor.B.X + poor.C.X) / 3, (poor.A.Z + poor.B.Z + poor.C.Z) / 3);
                }

                Segment edge = constraints.Find(segment => segment.Encroaches(point)) ??
                    containing.Edges.FirstOrDefault(segment => LiesOnSegment(point, segment.Start, segment.End));
                if (edge is not null)
                    point = edge.Midpoint;

                if (world.Keys.Any(existing => existing.DistanceTo(point) <= 1e-10))
                    break;

                // Interpolate a split in global coordinates so even an accepted, nearly planar boundary stays on its original edges.
                SpatialPoint position = edge is null
                    ? frame.ToWorld(point)
                    : world[edge.Start] * 0.5 + world[edge.End] * 0.5;
                if (!position.IsFinite || !(frame.ToPlanar(position).DistanceTo(point) <= 1e-10) || !positions.Add(position))
                    break;

                if (edge is null)
                {
                    triangles.Remove(containing);
                    triangles.Add(new MeshTriangle(containing.A, containing.B, point));
                    triangles.Add(new MeshTriangle(containing.B, containing.C, point));
                    triangles.Add(new MeshTriangle(containing.C, containing.A, point));
                }
                else
                {
                    bool isBoundary = constraints.Remove(edge);
                    SplitEdge(triangles, edge, point, isBoundary ? 1 : 2);
                    if (isBoundary)
                    {
                        constraints.Add(new Segment(edge.Start, point));
                        constraints.Add(new Segment(point, edge.End));
                    }
                }

                world.Add(point, position);
                created.Add(point);
                DelaunayizeByFlips(triangles, constraints);
            }
            return created;
        }

        private static bool MeetsQuality(MeshTriangle triangle, double angle, double edgeLimit) =>
            SmallestAngleDegrees(triangle) + 1e-8 >= angle &&
            (edgeLimit == 0 || triangle.Sides.All(side => side <= edgeLimit * (1 + 1e-10)));

        private static void SplitEdge(List<MeshTriangle> triangles, Segment edge, PlanarPoint point, int incidentCount)
        {
            var touched = triangles.FindAll(t => t.Contains(edge.Start) && t.Contains(edge.End));
            if (touched.Count != incidentCount)
                throw new InvalidOperationException("The selected refinement edge has inconsistent adjacent triangles.");

            foreach (var triangle in touched)
            {
                PlanarPoint opposite = triangle.Points.Single(vertex => vertex != edge.Start && vertex != edge.End);
                triangles.Remove(triangle);
                triangles.Add(new MeshTriangle(edge.Start, point, opposite));
                triangles.Add(new MeshTriangle(point, edge.End, opposite));
            }
        }

        private static List<Segment> BuildBoundarySegments(List<PlanarPoint> boundaryLoop)
        {
            List<Segment> segments = new List<Segment>();
            for (int index = 0; index < boundaryLoop.Count; index++)
            {
                segments.Add(new Segment(boundaryLoop[index], boundaryLoop[(index + 1) % boundaryLoop.Count]));
            }

            return segments;
        }

        private static double SignedArea(List<PlanarPoint> loop)
        {
            double area = 0.0;
            for (int index = 0; index < loop.Count; index++)
            {
                PlanarPoint current = loop[index];
                PlanarPoint next = loop[(index + 1) % loop.Count];
                area += (current.X * next.Z) - (next.X * current.Z);
            }

            return area / 2.0;
        }

        private static double Cross(PlanarVector left, PlanarVector right)
        {
            return (left.X * right.Z) - (left.Z * right.X);
        }

        private static bool PointInOrOnTriangle(PlanarPoint point, PlanarPoint a, PlanarPoint b, PlanarPoint c)
        {
            double d1 = Cross(b - a, point - a);
            double d2 = Cross(c - b, point - b);
            double d3 = Cross(a - c, point - c);

            bool hasNegative = d1 < 0.0 || d2 < 0.0 || d3 < 0.0;
            bool hasPositive = d1 > 0.0 || d2 > 0.0 || d3 > 0.0;
            return !(hasNegative && hasPositive);
        }

        private static bool LiesOnSegment(PlanarPoint point, PlanarPoint start, PlanarPoint end)
        {
            PlanarVector along = end - start;
            PlanarVector offset = point - start;
            double lengthSquared = Dot(along, along);
            double tolerance = 1e-12 * Math.Sqrt(lengthSquared);
            double projection = Dot(offset, along);
            return Math.Abs(Cross(along, offset)) <= tolerance &&
                projection >= -tolerance && projection <= lengthSquared + tolerance;
        }

        private static PlanarPoint Circumcenter(MeshTriangle triangle)
        {
            PlanarVector ab = triangle.B - triangle.A;
            PlanarVector ac = triangle.C - triangle.A;
            double denominator = 2 * Cross(ab, ac);
            double abSquared = Dot(ab, ab), acSquared = Dot(ac, ac);
            return new PlanarPoint(
                triangle.A.X + (abSquared * ac.Z - acSquared * ab.Z) / denominator,
                triangle.A.Z + (ab.X * acSquared - ac.X * abSquared) / denominator);
        }

        private static bool IsInCircumcircle(MeshTriangle triangle, PlanarPoint point)
        {
            PlanarPoint center = Circumcenter(triangle);
            PlanarVector radius = triangle.A - center;
            PlanarVector distance = point - center;
            return Dot(distance, distance) < Dot(radius, radius) * (1 - 1e-12);
        }

        private static double SmallestAngleDegrees(MeshTriangle triangle)
        {
            double a = Angle(triangle.B - triangle.A, triangle.C - triangle.A);
            double b = Angle(triangle.A - triangle.B, triangle.C - triangle.B);
            double c = Angle(triangle.A - triangle.C, triangle.B - triangle.C);
            return Math.Min(a, Math.Min(b, c));

            static double Angle(PlanarVector first, PlanarVector second) =>
                Math.Atan2(Math.Abs(Cross(first, second)), Dot(first, second)) * (180 / Math.PI);
        }

        private static double Dot(PlanarVector first, PlanarVector second) => first.X * second.X + first.Z * second.Z;

        /// <summary>
        /// A 2D point in the polygon's own working plane, used internally so the triangulation math
        /// (which is inherently planar) is independent of how the polygon happens to be oriented in
        /// the model's global 3D coordinate system.
        /// </summary>
        private struct PlanarPoint : IEquatable<PlanarPoint>
        {
            public PlanarPoint(double x, double z)
            {
                X = x;
                Z = z;
            }

            public double X { get; }
            public double Z { get; }

            public double DistanceTo(PlanarPoint other)
            {
                double dx = X - other.X;
                double dz = Z - other.Z;
                return Math.Sqrt((dx * dx) + (dz * dz));
            }

            public bool Equals(PlanarPoint other) => X.Equals(other.X) && Z.Equals(other.Z);
            public override bool Equals(object obj) => obj is PlanarPoint other && Equals(other);
            public override int GetHashCode() => X.GetHashCode() ^ Z.GetHashCode();

            public static PlanarVector operator -(PlanarPoint left, PlanarPoint right) => new PlanarVector(left.X - right.X, left.Z - right.Z);
            public static bool operator ==(PlanarPoint left, PlanarPoint right) => left.Equals(right);
            public static bool operator !=(PlanarPoint left, PlanarPoint right) => !left.Equals(right);
        }

        private struct PlanarVector
        {
            public PlanarVector(double x, double z)
            {
                X = x;
                Z = z;
            }

            public double X { get; }
            public double Z { get; }
        }

        private sealed class MeshTriangle
        {
            public MeshTriangle(PlanarPoint a, PlanarPoint b, PlanarPoint c)
            {
                double area = Cross(b - a, c - a);
                if (!double.IsFinite(area) || Math.Abs(area) <= 1e-15)
                    throw new InvalidOperationException("A numerically degenerate mesh triangle was encountered.");
                A = a;
                B = area > 0 ? b : c;
                C = area > 0 ? c : b;
            }

            public PlanarPoint A { get; }
            public PlanarPoint B { get; }
            public PlanarPoint C { get; }

            public PlanarPoint[] Points => [A, B, C];
            public Segment[] Edges => [new Segment(A, B), new Segment(B, C), new Segment(C, A)];
            public bool Contains(PlanarPoint point) => point == A || point == B || point == C;
            public List<double> Sides => new List<double> { A.DistanceTo(B), B.DistanceTo(C), C.DistanceTo(A) };
        }

        /// <summary>
        /// A constrained boundary edge. Used both to prevent Delaunay edge flips from removing a
        /// boundary edge, and to detect Ruppert-style encroachment during refinement.
        /// </summary>
        private sealed class Segment : IEquatable<Segment>
        {
            public Segment(PlanarPoint start, PlanarPoint end)
            {
                Start = start;
                End = end;
            }

            public PlanarPoint Start { get; }
            public PlanarPoint End { get; }
            public PlanarPoint Midpoint => new PlanarPoint((Start.X + End.X) / 2.0, (Start.Z + End.Z) / 2.0);

            /// <summary>
            /// A point encroaches this segment if it lies within the segment's diametral circle
            /// (the circle whose diameter is the segment itself) — the standard Ruppert encroachment test.
            /// </summary>
            public bool Encroaches(PlanarPoint point)
            {
                PlanarVector toStart = Start - point;
                PlanarVector toEnd = End - point;
                double dot = (toStart.X * toEnd.X) + (toStart.Z * toEnd.Z);
                return dot < 0.0;
            }

            public bool Equals(Segment other)
            {
                if (other is null) return false;
                return (Start.Equals(other.Start) && End.Equals(other.End)) || (Start.Equals(other.End) && End.Equals(other.Start));
            }

            public override bool Equals(object obj) => obj is Segment other && Equals(other);
            public override int GetHashCode() => Start.GetHashCode() ^ End.GetHashCode();
        }

        private readonly record struct SpatialPoint(double X, double Y, double Z)
        {
            public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
            public double Extent => Math.Max(Math.Abs(X), Math.Max(Math.Abs(Y), Math.Abs(Z)));
            public double Length => Math.Sqrt(Dot(this));
            public double Dot(SpatialPoint other) => X * other.X + Y * other.Y + Z * other.Z;
            public SpatialPoint Cross(SpatialPoint other) =>
                new(Y * other.Z - Z * other.Y, Z * other.X - X * other.Z, X * other.Y - Y * other.X);

            public static SpatialPoint operator +(SpatialPoint a, SpatialPoint b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
            public static SpatialPoint operator -(SpatialPoint a, SpatialPoint b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
            public static SpatialPoint operator -(SpatialPoint p) => new(-p.X, -p.Y, -p.Z);
            public static SpatialPoint operator *(SpatialPoint p, double factor) => new(p.X * factor, p.Y * factor, p.Z * factor);
            public static SpatialPoint operator /(SpatialPoint p, double divisor) => new(p.X / divisor, p.Y / divisor, p.Z / divisor);
        }

        private sealed class PlanarFrame(SpatialPoint origin, SpatialPoint localX, SpatialPoint localZ, double scale)
        {
            public double Scale { get; } = scale;

            public static PlanarFrame FromBoundary(SpatialPoint[] nodes)
            {
                SpatialPoint origin = nodes[0];
                double scale = nodes.Max(node => (node - origin).Extent);
                if (!double.IsFinite(scale) || scale <= 0)
                    throw new ArgumentException("The coordinate extent must be finite and nonzero.", "boundaryNodes");

                var offsets = nodes.Select(node => (node - origin) / scale).ToArray();
                SpatialPoint x = offsets[1];
                if (x.Length <= 1e-10)
                    throw new ArgumentException("Consecutive boundary coordinates are coincident at the polygon scale.", "boundaryNodes");
                x /= x.Length;
                SpatialPoint normal = offsets.Select(x.Cross).MaxBy(cross => cross.Dot(cross));
                if (normal.Length <= 1e-10)
                    throw new ArgumentException("The boundary is collinear at the polygon scale.", "boundaryNodes");
                normal /= normal.Length;
                if (offsets.Any(offset => Math.Abs(offset.Dot(normal)) > 1e-9))
                    throw new ArgumentException("The boundary must be coplanar within 1e-9 of its extent.", "boundaryNodes");

                SpatialPoint z = normal.Cross(x);
                return new PlanarFrame(origin, x, z / z.Length, scale);
            }

            public SpatialPoint Offset(SpatialPoint point) => (point - origin) / Scale;
            public PlanarPoint ToPlanar(SpatialPoint point)
            {
                SpatialPoint offset = Offset(point);
                return new PlanarPoint(offset.Dot(localX), offset.Dot(localZ));
            }

            public SpatialPoint ToWorld(PlanarPoint point)
            {
                SpatialPoint offset = localX * point.X + localZ * point.Z;
                return new SpatialPoint(Math.FusedMultiplyAdd(offset.X, Scale, origin.X),
                    Math.FusedMultiplyAdd(offset.Y, Scale, origin.Y),
                    Math.FusedMultiplyAdd(offset.Z, Scale, origin.Z));
            }
        }

    }
}
