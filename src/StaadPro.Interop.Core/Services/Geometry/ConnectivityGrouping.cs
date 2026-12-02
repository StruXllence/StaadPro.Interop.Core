using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Services.Geometry
{
    internal static class ConnectivityGrouping
    {
        private const int MaximumOccurrences = 1_000_000;
        private const double NodeToleranceSquared = 1e-12;

        internal static IEnumerable<IEnumerable<Beam>> Beams(IEnumerable<Beam> beams)
        {
            var groups = Group(beams, beam => Nodes([beam.StartNode, beam.EndNode], idsOnly: true),
                (left, right) => true, nameof(beams));
            return groups.Select(OrderBeams).ToArray();
        }

        internal static IEnumerable<IEnumerable<Member>> Members(IEnumerable<Member> members, MemberConnectivityScope scope)
        {
            ArgumentNullException.ThrowIfNull(members);
            if (!Enum.IsDefined(scope)) throw new ArgumentOutOfRangeException(nameof(scope));
            return Group(members, member => Nodes(scope == MemberConnectivityScope.AnyNode
                ? member.Nodes ?? Enumerable.Empty<Node>() : [member.StartNode, member.EndNode]),
                (left, right) => SamePosition(left.First, right.First), nameof(members));
        }

        internal static IEnumerable<IEnumerable<Plate>> Plates(IEnumerable<Plate> plates, PlateConnectivityScope scope)
        {
            ArgumentNullException.ThrowIfNull(plates);
            if (!Enum.IsDefined(scope)) throw new ArgumentOutOfRangeException(nameof(scope));
            return scope == PlateConnectivityScope.AnyCorner
                ? Group(plates, plate => Nodes([plate.A, plate.B, plate.C, plate.D]),
                    (left, right) => SamePosition(left.First, right.First), nameof(plates))
                : Group(plates, Edges, (left, right) => SamePosition(left.First, right.First) &&
                    SamePosition(left.Second, right.Second), nameof(plates));
        }

        private static List<List<T>> Group<T>(IEnumerable<T> source, Func<T, IEnumerable<Incidence>> incidences,
            Func<Incidence, Incidence, bool> matches, string parameter) where T : class, IEntity
        {
            ArgumentNullException.ThrowIfNull(source, parameter);
            var foundIds = new HashSet<int>();
            var entities = new List<T>();
            var parents = new List<int>();
            var ranks = new List<int>();
            var byKey = new Dictionary<(int First, int Second), Dictionary<Incidence, int>>();
            int occurrences = 0;
            foreach (T entity in source)
            {
                if (++occurrences > MaximumOccurrences)
                    throw new ArgumentException($"Supply at most {MaximumOccurrences} entity occurrences.", parameter);
                if (entity == null || !foundIds.Add(entity.Id)) continue;

                int index = entities.Count;
                entities.Add(entity);
                parents.Add(index);
                ranks.Add(0);
                foreach (Incidence item in incidences(entity))
                {
                    if (!byKey.TryGetValue(item.Key, out var candidates))
                    {
                        candidates = new Dictionary<Incidence, int>();
                        byKey.Add(item.Key, candidates);
                    }
                    if (candidates.TryGetValue(item, out int same))
                    {
                        if (Find(index) != Find(same)) Join(index, same);
                        continue;
                    }

                    foreach (var candidate in candidates)
                        if (Find(index) != Find(candidate.Value) && matches(item, candidate.Key))
                            Join(index, candidate.Value);
                    candidates.Add(item, index);
                }
            }

            var byRoot = new Dictionary<int, List<T>>();
            var groups = new List<List<T>>();
            for (int index = 0; index < entities.Count; index++)
            {
                int root = Find(index);
                if (!byRoot.TryGetValue(root, out var group))
                {
                    group = new List<T>();
                    byRoot.Add(root, group);
                    groups.Add(group);
                }
                group.Add(entities[index]);
            }
            return groups;

            int Find(int index)
            {
                while (parents[index] != index)
                {
                    parents[index] = parents[parents[index]];
                    index = parents[index];
                }
                return index;
            }

            void Join(int first, int second)
            {
                int a = Find(first);
                int b = Find(second);
                if (ranks[a] < ranks[b])
                {
                    parents[a] = b;
                    return;
                }
                parents[b] = a;
                if (ranks[a] == ranks[b]) ranks[a]++;
            }
        }

        private static IEnumerable<Beam> OrderBeams(List<Beam> beams)
        {
            if (beams.Count < 2) return beams;
            var endpoints = beams.ToDictionary(beam => beam, beam => Nodes([beam.StartNode, beam.EndNode], idsOnly: true)
                .Select(incidence => incidence.First.Id).Distinct().ToArray());
            var incident = beams.SelectMany(beam => endpoints[beam].Select(id => (Id: id, Beam: beam)))
                .ToLookup(entry => entry.Id, entry => entry.Beam);
            int start = incident.OrderBy(group => group.Count()).First().Key;
            var ordered = new List<Beam>();
            var seenBeams = new HashSet<Beam>();
            var seenNodes = new HashSet<int> { start };
            var pending = new Queue<int>();
            pending.Enqueue(start);
            while (pending.TryDequeue(out int node))
            {
                foreach (Beam beam in incident[node])
                {
                    if (!seenBeams.Add(beam)) continue;
                    ordered.Add(beam);
                    foreach (int endpoint in endpoints[beam])
                        if (seenNodes.Add(endpoint)) pending.Enqueue(endpoint);
                }
            }
            ordered.AddRange(beams.Where(beam => !seenBeams.Contains(beam)));
            return ordered;
        }

        private static IEnumerable<Incidence> Nodes(IEnumerable<Node> nodes, bool idsOnly = false)
        {
            foreach (Node node in nodes)
            {
                if (node is null || node.Id <= 0) continue;
                var value = idsOnly ? new NodeValues(node.Id, 0, 0, 0) : NodeValues.From(node);
                if (double.IsFinite(value.X) && double.IsFinite(value.Y) && double.IsFinite(value.Z))
                    yield return new Incidence(value, default);
            }
        }

        private static IEnumerable<Incidence> Edges(Plate plate)
        {
            var corners = Nodes([plate.A, plate.B, plate.C, plate.D]).Select(item => item.First)
                .DistinctBy(node => node.Id).ToArray();
            if (corners.Length < 3) yield break;
            for (int i = 0; i < corners.Length; i++)
            {
                NodeValues a = corners[i];
                NodeValues b = corners[(i + 1) % corners.Length];
                yield return a.Id < b.Id ? new Incidence(a, b) : new Incidence(b, a);
            }
        }

        private static bool SamePosition(NodeValues a, NodeValues b)
        {
            double x = a.X - b.X, y = a.Y - b.Y, z = a.Z - b.Z;
            return x * x + y * y + z * z <= NodeToleranceSquared;
        }

        private readonly record struct NodeValues(int Id, double X, double Y, double Z)
        {
            internal static NodeValues From(Node node) => new(node.Id, node.X, node.Y, node.Z);
        }

        private readonly record struct Incidence(NodeValues First, NodeValues Second)
        {
            internal (int First, int Second) Key => (First.Id, Second.Id);
        }
    }
}
