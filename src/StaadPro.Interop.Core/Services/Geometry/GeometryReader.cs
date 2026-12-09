using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Geometry
{
    internal static class GeometryReader
    {
        internal const int MaximumInventorySize = 1_000_000;

        internal enum Entity
        {
            Beams, Nodes, Plates, Solids, SelectedNodes, SelectedBeams, SelectedPlates,
            SelectedSolids, SelectedPhysicalMembers, SelectedSurfaces
        }

        internal static Entity InventoryFor<T>() where T : class, IEntity
        {
            if (typeof(T) == typeof(Node)) return Entity.Nodes;
            if (typeof(T) == typeof(Beam)) return Entity.Beams;
            if (typeof(T) == typeof(Plate)) return Entity.Plates;
            throw new NotSupportedException($"Entity type {typeof(T).Name} is not supported by Geometry inventories.");
        }

        internal static int[] CaptureEntityIds(IEnumerable<int> entitiesIds, Entity entity, bool allowSignedNodeIds = false)
        {
            ArgumentNullException.ThrowIfNull(entitiesIds);
            var ids = new List<int>();
            var seen = new HashSet<int>();
            bool validateNativeIds = entity != Entity.Nodes || !allowSignedNodeIds;
            int count = 0;
            foreach (int id in entitiesIds)
            {
                if (++count > MaximumInventorySize)
                    throw new ArgumentException($"Supply at most {MaximumInventorySize} entity IDs.", nameof(entitiesIds));
                if (validateNativeIds && (id < 0 || (id == 0 && entity == Entity.Plates)))
                    throw new ArgumentOutOfRangeException(nameof(entitiesIds), id, "An entity ID is out of range for its family.");
                if (seen.Add(id))
                    ids.Add(id);
            }
            return ids.ToArray();
        }

        internal static HashSet<T> ReadEntities<T>(object geometry, Entity entity, int[] ids, IEnumerable<Node> allNodes = null)
            where T : class, IEntity =>
            entity switch
            {
                Entity.Nodes when allNodes != null => (HashSet<T>)(object)ReadSuppliedNodes(ids, allNodes),
                Entity.Nodes => (HashSet<T>)(object)ReadNodes(geometry, ids),
                Entity.Beams => (HashSet<T>)(object)ReadIncidentEntities(geometry, ids, ReadBeamIds, MakeBeam, allNodes, nameof(allNodes)),
                Entity.Plates => (HashSet<T>)(object)ReadIncidentEntities(geometry, ids, ReadPlateIds, MakePlate, allNodes, nameof(allNodes)),
                _ => throw new ArgumentOutOfRangeException(nameof(entity))
            };

        internal static int[] ReadIds(object geometry, Entity entity)
        {
            int count = ReadCount(geometry, entity);
            if (count == 0) return [];

            // A valid ID is positive, so zero-initialized slots detect unwritten output.
            object buffer = new int[count];
            dynamic native = geometry;
            switch (entity)
            {
                case Entity.Beams: native.GetBeamList(ref buffer); break;
                case Entity.Nodes: native.GetNodeList(ref buffer); break;
                case Entity.Plates: native.GetPlateList(ref buffer); break;
                case Entity.Solids: native.GetSolidList(ref buffer); break;
                case Entity.SelectedNodes: native.GetSelectedNodes(ref buffer, 0); break;
                case Entity.SelectedBeams: native.GetSelectedBeams(ref buffer, 0); break;
                case Entity.SelectedPlates: native.GetSelectedPlates(ref buffer, 0); break;
                case Entity.SelectedSolids: native.GetSelectedSolids(ref buffer, 0); break;
                case Entity.SelectedPhysicalMembers: native.GetSelectedPhysicalMembers(ref buffer, 0); break;
                default: throw new ArgumentOutOfRangeException(nameof(entity));
            }

            int[] ids = NativeValues.ReadPositiveInt32Ids(buffer, count, $"{entity} IDs");
            if (ReadCount(geometry, entity) != count)
                throw new InvalidOperationException($"OpenSTAAD {entity} inventory changed during ID retrieval.");
            return ids;
        }

        internal static int ReadCount(object geometry, Entity entity)
        {
            dynamic native = geometry;
            object value = entity switch
            {
                Entity.Beams => native.GetMemberCount(),
                Entity.Nodes => native.GetNodeCount(),
                Entity.Plates => native.GetPlateCount(),
                Entity.Solids => native.GetSolidCount(),
                Entity.SelectedNodes => native.GetNoOfSelectedNodes(),
                Entity.SelectedBeams => native.GetNoOfSelectedBeams(),
                Entity.SelectedPlates => native.GetNoOfSelectedPlates(),
                Entity.SelectedSolids => native.GetNoOfSelectedSolids(),
                Entity.SelectedPhysicalMembers => native.GetNoOfSelectedPhysicalMembers(),
                Entity.SelectedSurfaces => native.GetNoOfSelectedSurfaces(),
                _ => throw new ArgumentOutOfRangeException(nameof(entity))
            };
            int count = NativeValues.ReadInt32(value, $"{entity} count");
            if (count < 0 || count > MaximumInventorySize)
                throw new InvalidOperationException($"OpenSTAAD {entity} count must be between zero and {MaximumInventorySize}.");
            return count;
        }

        internal static Node FindNode(int nId, IEnumerable<Node> fromModelNodes) =>
            FindSupplied(nId, fromModelNodes, nameof(fromModelNodes), "node");

        internal static Beam FindBeam(int bId, IEnumerable<Beam> fromModelNodes)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(bId);
            return bId == 0 ? null : FindSupplied(bId, fromModelNodes, nameof(fromModelNodes), "beam");
        }

        private static T FindSupplied<T>(int id, IEnumerable<T> supplied, string parameter, string entity)
            where T : class, IEntity
        {
            ArgumentNullException.ThrowIfNull(supplied, parameter);
            foreach (T item in supplied)
            {
                if (item is null)
                    throw new ArgumentException($"The supplied sequence contains a null {entity}.", parameter);
                if (item.Id == id)
                    return item;
            }
            return null;
        }

        internal static HashSet<Node> ReadSelectedNodes(object geometry) =>
            ReadNodes(geometry, ReadIds(geometry, Entity.SelectedNodes));

        private static HashSet<Node> ReadNodes(object geometry, int[] ids)
        {
            var nodes = new HashSet<Node>();
            foreach (int id in ids)
                nodes.Add(ReadNode(geometry, id));
            return nodes;
        }

        private static HashSet<Node> ReadSuppliedNodes(int[] ids, IEnumerable<Node> allNodes)
        {
            var resolved = MatchSuppliedNodes(ids.ToHashSet(), allNodes, nameof(allNodes));
            return ids.Select(id => resolved.GetValueOrDefault(id)).ToHashSet();
        }

        internal static HashSet<T> ReadSuppliedSelection<T>(object geometry, Entity entity, IEnumerable<T> supplied, string parameter)
            where T : class, IEntity
        {
            ArgumentNullException.ThrowIfNull(supplied, parameter);
            var remaining = ReadIds(geometry, entity).ToHashSet();
            var result = new HashSet<T>();
            if (remaining.Count == 0)
                return result;

            foreach (T item in supplied)
            {
                if (item is null)
                    throw new ArgumentException("The supplied sequence contains a null entity.", parameter);
                if (!remaining.Remove(item.Id))
                    continue;

                result.Add(item);
                if (remaining.Count == 0)
                    return result;
            }

            // Preserve one null entry when the supplied entities omit selected IDs.
            result.Add(null);
            return result;
        }

        internal static Node ReadNode(object geometry, int nId)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(nId);
            if (nId == 0) return null;

            object x = double.NaN, y = double.NaN, z = double.NaN;
            ((dynamic)geometry).GetNodeCoordinates(nId, ref x, ref y, ref z);
            if (x is not double dx || y is not double dy || z is not double dz ||
                !double.IsFinite(dx) || !double.IsFinite(dy) || !double.IsFinite(dz))
                throw new InvalidOperationException($"OpenSTAAD coordinates for node {nId} must be three written finite Doubles.");

            return new Node(nId, dx, dy, dz);
        }

        internal static Beam ReadBeam(object geometry, int beamNumber)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(beamNumber);
            if (beamNumber == 0) return null;

            int[] ids = ReadBeamIds(geometry, beamNumber);
            return MakeBeam(beamNumber, ResolveLiveNodes(geometry, ids));
        }

        internal static Beam ReadBeam(object geometry, int bId, IEnumerable<Node> fromModelNodes)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(bId);
            if (bId == 0) return null;

            ArgumentNullException.ThrowIfNull(fromModelNodes);
            int[] ids = ReadBeamIds(geometry, bId);
            return MakeBeam(bId, ResolveSuppliedNodes(ids, fromModelNodes));
        }

        private static int[] ReadBeamIds(object geometry, int bId)
        {
            ReadMemberIncidence(geometry, bId, out int startId, out int endId);
            return [startId, endId];
        }

        private static Beam MakeBeam(int bId, Node[] nodes) => new Beam(bId, nodes[0], nodes[1]);

        internal static void ReadMemberIncidence(object geometry, int beamId, out int startId, out int endId)
        {
            object start = int.MinValue, end = int.MinValue;
            object status = ((dynamic)geometry).GetMemberIncidence(beamId, ref start, ref end);
            int code = NativeValues.ReadInt32(status, "member-incidence status");
            if (code != 0)
                throw new InvalidOperationException($"OpenSTAAD GetMemberIncidence failed with status {code} for member {beamId}.");

            startId = NativeValues.ReadInt32(start, "member start node ID");
            endId = NativeValues.ReadInt32(end, "member end node ID");
            if (startId <= 0 || endId <= 0 || startId == endId)
                throw new InvalidOperationException("Native member incidence must supply two distinct positive node IDs.");
        }

        internal static Plate ReadPlate(object geometry, int pId)
        {
            int[] ids = ReadPlateIds(geometry, pId);
            return MakePlate(pId, ResolveLiveNodes(geometry, ids));
        }

        internal static Plate ReadPlate(object geometry, int pId, IEnumerable<Node> fromModelNodes)
        {
            ArgumentNullException.ThrowIfNull(fromModelNodes);
            int[] ids = ReadPlateIds(geometry, pId);
            return MakePlate(pId, ResolveSuppliedNodes(ids, fromModelNodes));
        }

        internal static IEnumerable<Node> ReadPlateCorners(object geometry, int pId)
        {
            int[] ids = ReadPlateIds(geometry, pId);
            Node[] nodes = ResolveLiveNodes(geometry, ids);
            bool hasDistinctFourth = ids[3] != 0 && Array.IndexOf(ids, ids[3], 0, 3) < 0;
            return hasDistinctFourth ? nodes : nodes[..3];
        }

        internal static HashSet<Beam> ReadSelectedBeams(object geometry) =>
            ReadIncidentEntities(geometry, ReadIds(geometry, Entity.SelectedBeams), ReadBeamIds, MakeBeam, null);

        internal static HashSet<Beam> ReadSelectedBeams(object geometry, IEnumerable<Node> fromModelNodes)
        {
            ArgumentNullException.ThrowIfNull(fromModelNodes);
            return ReadIncidentEntities(geometry, ReadIds(geometry, Entity.SelectedBeams), ReadBeamIds, MakeBeam, fromModelNodes);
        }

        internal static HashSet<Plate> ReadSelectedPlates(object geometry) =>
            ReadIncidentEntities(geometry, ReadIds(geometry, Entity.SelectedPlates), ReadPlateIds, MakePlate, null);

        internal static HashSet<Plate> ReadSelectedPlates(object geometry, IEnumerable<Node> fromModelNodes)
        {
            ArgumentNullException.ThrowIfNull(fromModelNodes);
            return ReadIncidentEntities(geometry, ReadIds(geometry, Entity.SelectedPlates), ReadPlateIds, MakePlate, fromModelNodes);
        }

        private static HashSet<T> ReadIncidentEntities<T>(object geometry, int[] entityIds,
            Func<object, int, int[]> readIncidence, Func<int, Node[], T> makeEntity,
            IEnumerable<Node> fromModelNodes, string suppliedParameter = "fromModelNodes")
            where T : class, IEntity
        {
            var result = new HashSet<T>();
            if (entityIds.Length == 0)
                return result;

            var incidence = new int[entityIds.Length][];
            for (int i = 0; i < entityIds.Length; i++)
            {
                int id = entityIds[i];
                // A zero requested beam ID denotes an absent entity.
                incidence[i] = id == 0 ? [] : readIncidence(geometry, id);
            }

            IEnumerable<int> nodeIds = incidence.SelectMany(ids => ids);
            var nodes = fromModelNodes == null
                ? ReadLiveNodes(geometry, nodeIds)
                : MatchSuppliedNodes(nodeIds.Where(id => id > 0).ToHashSet(), fromModelNodes, suppliedParameter);
            for (int i = 0; i < entityIds.Length; i++)
            {
                int id = entityIds[i];
                result.Add(id == 0 ? null : makeEntity(id, ResolveSlots(incidence[i], nodes)));
            }

            return result;
        }

        internal static Beam[] ReadConnectedBeams(object geometry, int nodeId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId);
            var matches = new List<(int Id, int[] Nodes)>();
            foreach (int beamId in ReadIds(geometry, Entity.Beams))
            {
                int[] nodes = ReadBeamIds(geometry, beamId);
                if (Array.IndexOf(nodes, nodeId) >= 0)
                    matches.Add((beamId, nodes));
            }

            var coordinates = ReadLiveNodes(geometry, matches.SelectMany(beam => beam.Nodes));
            return matches.Select(beam => MakeBeam(beam.Id, ResolveSlots(beam.Nodes, coordinates))).ToArray();
        }

        internal static Plate[] ReadConnectedPlates(object geometry, int nodeId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId);
            var matches = new List<ConnectedPlate>();
            foreach (int plateId in ReadIds(geometry, Entity.Plates))
            {
                int[] corners = ReadPlateIds(geometry, plateId);
                if (Array.IndexOf(corners, nodeId) >= 0)
                    matches.Add(new ConnectedPlate(plateId, corners));
            }

            var nodes = ReadLiveNodes(geometry, matches.SelectMany(plate => plate.Corners));
            return matches.Select(plate => MakePlate(plate.PlateId, ResolveSlots(plate.Corners, nodes))).ToArray();
        }

        private sealed record ConnectedPlate(int PlateId, int[] Corners);

        internal static Plate[] FilterConnectedPlates(int nodeId, IEnumerable<Plate> allPlates)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId);
            ArgumentNullException.ThrowIfNull(allPlates);
            var matches = new List<Plate>();
            int count = 0;
            foreach (Plate plate in allPlates)
            {
                if (++count > MaximumInventorySize)
                    throw new ArgumentException($"Supply at most {MaximumInventorySize} plate occurrences.", nameof(allPlates));
                if (plate is not null && (plate.A?.Id == nodeId || plate.B?.Id == nodeId ||
                    plate.C?.Id == nodeId || plate.D?.Id == nodeId))
                    matches.Add(plate);
            }
            return matches.ToArray();
        }

        private static Plate MakePlate(int pId, Node[] nodes) =>
            new Plate(nodes[0], nodes[1], nodes[2], nodes[3]) { Id = pId };

        internal static int[] ReadPlateIds(object geometry, int pId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pId);
            object a = int.MinValue, b = int.MinValue, c = int.MinValue, d = int.MinValue;
            object status = ((dynamic)geometry).GetPlateIncidence(pId, ref a, ref b, ref c, ref d);
            int code = NativeValues.ReadInt32(status, "plate incidence status");
            if (code != 0)
                throw new InvalidOperationException($"OpenSTAAD GetPlateIncidence failed with status {code} for plate {pId}.");

            int ai = NativeValues.ReadInt32(a, "plate A");
            int bi = NativeValues.ReadInt32(b, "plate B");
            int ci = NativeValues.ReadInt32(c, "plate C");
            int di = NativeValues.ReadInt32(d, "plate D");
            if (ai <= 0 || bi <= 0 || ci <= 0 || ai == bi || ai == ci || bi == ci || di < 0)
                throw new InvalidOperationException("Native plate incidence must supply three distinct positive node IDs and a nonnegative fourth ID.");

            return [ai, bi, ci, di];
        }

        private static Node[] ResolveLiveNodes(object geometry, int[] ids) =>
            ResolveSlots(ids, ReadLiveNodes(geometry, ids));

        private static Dictionary<int, Node> ReadLiveNodes(object geometry, IEnumerable<int> ids)
        {
            var resolved = new Dictionary<int, Node>();
            foreach (int id in ids)
            {
                if (id > 0 && !resolved.ContainsKey(id))
                    resolved.Add(id, ReadNode(geometry, id));
            }
            return resolved;
        }

        private static Node[] ResolveSuppliedNodes(int[] ids, IEnumerable<Node> fromModelNodes) =>
            ResolveSlots(ids, MatchSuppliedNodes(ids.Where(id => id > 0).ToHashSet(), fromModelNodes, nameof(fromModelNodes)));

        private static Dictionary<int, Node> MatchSuppliedNodes(HashSet<int> remaining, IEnumerable<Node> supplied, string parameter)
        {
            var resolved = new Dictionary<int, Node>();
            if (remaining.Count == 0)
                return resolved;

            foreach (Node node in supplied)
            {
                if (node is null)
                    throw new ArgumentException("The supplied sequence contains a null node.", parameter);
                if (!remaining.Remove(node.Id))
                    continue;

                resolved.Add(node.Id, node);
                if (remaining.Count == 0)
                    break;
            }
            return resolved;
        }

        private static Node[] ResolveSlots(int[] ids, Dictionary<int, Node> resolved) =>
            ids.Select(id => resolved.GetValueOrDefault(id)).ToArray();
    }
}
