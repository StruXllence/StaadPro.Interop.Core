using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Services.Geometry
{
    internal static class PhysicalMemberGrouping
    {
        private const int MaximumOccurrences = 1_000_000;
        private const double DegreesPerRadian = 180d / Math.PI;

        internal static PhysicalMemberIdentificationResult Identify(IEnumerable<Beam> beams, double angularToleranceDegrees)
        {
            ArgumentNullException.ThrowIfNull(beams);
            ValidateTolerance(angularToleranceDegrees);

            var nodes = new Dictionary<int, Node>();
            var beamById = new Dictionary<int, Segment>();
            var incident = new Dictionary<int, List<Segment>>();
            var ordered = new List<Segment>();
            int count = 0;
            foreach (Beam beam in beams)
            {
                CheckCount(++count, nameof(beams));
                if (beam is null) continue;
                Node start = beam.StartNode, end = beam.EndNode;
                Vector vector = Delta(start, end, nameof(beams));
                if (beam.Id <= 0 || start.Id <= 0 || end.Id <= 0 || start.Id == end.Id)
                    throw new ArgumentException("Beam and endpoint IDs must be positive and endpoint IDs must differ.", nameof(beams));
                RecordNode(start);
                RecordNode(end);

                if (beamById.TryGetValue(beam.Id, out Segment existing))
                {
                    if (existing.Start != start.Id || existing.End != end.Id)
                        throw new ArgumentException("A beam ID has inconsistent ordered endpoints.", nameof(beams));
                    continue;
                }

                var segment = new Segment(beam, start.Id, end.Id, vector.Unit());
                beamById.Add(beam.Id, segment);
                ordered.Add(segment);
                RecordIncident(start.Id, segment);
                RecordIncident(end.Id, segment);
            }

            var links = new Dictionary<(Segment Beam, int Node), Segment>();
            foreach (var pair in incident)
            {
                foreach (Segment beam in pair.Value)
                {
                    Segment match = null;
                    foreach (Segment candidate in pair.Value)
                    {
                        if (ReferenceEquals(beam, candidate) ||
                            !Continues(beam.AwayFrom(pair.Key), candidate.AwayFrom(pair.Key), angularToleranceDegrees))
                            continue;
                        if (match is not null)
                        {
                            match = null;
                            break;
                        }
                        match = candidate;
                    }
                    if (match is not null) links.Add((beam, pair.Key), match);
                }
            }

            var result = new PhysicalMemberIdentificationResult();
            var assigned = new HashSet<Segment>();
            foreach (Segment seed in ordered)
            {
                if (!assigned.Add(seed)) continue;
                var run = new LinkedList<Segment>();
                run.AddFirst(seed);
                int start = Extend(seed, seed.Start, run, prepend: true);
                int end = Extend(seed, seed.End, run, prepend: false);
                if (start == end)
                {
                    foreach (Segment beam in run)
                        AddMember(beam.Start, beam.End, new[] { beam });
                }
                else
                {
                    AddMember(start, end, run);
                }
            }
            return result;

            void RecordNode(Node node)
            {
                if (!nodes.TryAdd(node.Id, node) && DeltaComponents(nodes[node.Id], node) != default)
                    throw new ArgumentException("One node ID has inconsistent coordinates.", nameof(beams));
            }

            void RecordIncident(int nodeId, Segment segment)
            {
                if (!incident.TryGetValue(nodeId, out var atNode))
                {
                    atNode = new List<Segment>();
                    incident.Add(nodeId, atNode);
                }
                atNode.Add(segment);
            }

            int Extend(Segment current, int nodeId, LinkedList<Segment> run, bool prepend)
            {
                while (links.TryGetValue((current, nodeId), out Segment next) &&
                    links.TryGetValue((next, nodeId), out Segment other) && ReferenceEquals(other, current) &&
                    assigned.Add(next))
                {
                    if (prepend) run.AddFirst(next);
                    else run.AddLast(next);
                    nodeId = next.Start == nodeId ? next.End : next.Start;
                    current = next;
                }
                return nodeId;
            }

            void AddMember(int start, int end, IEnumerable<Segment> run)
            {
                var member = new Member(result.Members.Count + 1, nodes[start], nodes[end]);
                foreach (Segment segment in run)
                {
                    member.Beams.Add(segment.Beam);
                    member.Nodes.Add(nodes[segment.Start]);
                    member.Nodes.Add(nodes[segment.End]);
                }
                result.Members.Add(member);
            }
        }

        internal static IEnumerable<PhysicalMemberPlanAngleGroup> GroupByAngle(
            IEnumerable<Member> members, double angularToleranceDegrees)
        {
            ArgumentNullException.ThrowIfNull(members);
            ValidateTolerance(angularToleranceDegrees);

            var groups = new List<PhysicalMemberPlanAngleGroup>();
            int count = 0;
            foreach (Member member in members)
            {
                CheckCount(++count, nameof(members));
                if (member is null) continue;
                Vector direction = Delta(member.StartNode, member.EndNode, nameof(members));
                double angle = direction.X == 0 && direction.Z == 0 ? 0 :
                    Math.Atan2(direction.Z, direction.X) * DegreesPerRadian % 180d;
                if (angle < 0) angle += 180d;
                if (angle == 180d) angle = 0;

                var group = groups.Find(current =>
                {
                    double gap = Math.Abs(current.PlanAngleInDegrees - angle);
                    return Math.Min(gap, 180d - gap) <= angularToleranceDegrees;
                });
                if (group is null)
                {
                    group = new PhysicalMemberPlanAngleGroup { PlanAngleInDegrees = angle };
                    groups.Add(group);
                }
                group.Members.Add(member);
            }
            return groups.OrderBy(group => group.PlanAngleInDegrees).ToArray();
        }

        private static void CheckCount(int count, string parameter)
        {
            if (count > MaximumOccurrences)
                throw new ArgumentException($"Supply at most {MaximumOccurrences} occurrences.", parameter);
        }

        private static void ValidateTolerance(double angularToleranceDegrees)
        {
            if (!double.IsFinite(angularToleranceDegrees) || angularToleranceDegrees < 0 || angularToleranceDegrees >= 90)
                throw new ArgumentOutOfRangeException(nameof(angularToleranceDegrees), "Use a finite angle in [0, 90).");
        }

        private static Vector Delta(Node start, Node end, string parameter)
        {
            if (start is null || end is null)
                throw new ArgumentException("Two endpoint nodes are required.", parameter);
            Vector delta = DeltaComponents(start, end);
            if (!CoordinatesAreFinite(start) || !CoordinatesAreFinite(end) ||
                !double.IsFinite(delta.X) || !double.IsFinite(delta.Y) || !double.IsFinite(delta.Z) || delta == default)
                throw new ArgumentException("Endpoints must describe a nonzero direction with finite coordinates and differences.", parameter);
            return delta;
        }

        private static bool CoordinatesAreFinite(Node node) =>
            double.IsFinite(node.X) && double.IsFinite(node.Y) && double.IsFinite(node.Z);

        private static Vector DeltaComponents(Node start, Node end) =>
            new(end.X - start.X, end.Y - start.Y, end.Z - start.Z);

        private static bool Continues(Vector a, Vector b, double tolerance)
        {
            double oppositeDot = -(a.X * b.X + a.Y * b.Y + a.Z * b.Z);
            if (oppositeDot <= 0) return false;
            double x = a.Y * b.Z - a.Z * b.Y, y = a.Z * b.X - a.X * b.Z, z = a.X * b.Y - a.Y * b.X;
            double sine = Math.Sqrt(x * x + y * y + z * z);
            return Math.Atan2(sine, oppositeDot) * DegreesPerRadian <= tolerance;
        }

        private sealed class Segment(Beam beam, int start, int end, Vector direction)
        {
            internal Beam Beam { get; } = beam;
            internal int Start { get; } = start;
            internal int End { get; } = end;
            internal Vector AwayFrom(int node) => node == Start ? direction : new(-direction.X, -direction.Y, -direction.Z);
        }

        private readonly record struct Vector(double X, double Y, double Z)
        {
            internal Vector Unit()
            {
                double scale = Math.Max(Math.Abs(X), Math.Max(Math.Abs(Y), Math.Abs(Z)));
                double x = X / scale, y = Y / scale, z = Z / scale;
                double length = Math.Sqrt(x * x + y * y + z * z);
                return new Vector(x / length, y / length, z / length);
            }
        }
    }
}
