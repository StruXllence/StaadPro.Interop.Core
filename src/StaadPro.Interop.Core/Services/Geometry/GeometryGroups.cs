using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Geometry
{
    internal static class GeometryGroups
    {
        internal readonly record struct Request(string Name, GroupType Type, GeometryReader.Entity Family, int[] Ids);

        internal static Request Capture(EntityGroup group, string parameter)
        {
            ArgumentNullException.ThrowIfNull(group, parameter);
            string name = group.GroupName;
            if (string.IsNullOrEmpty(name) || name.Length > EntityGroup.MaximumNameLength ||
                name.Any(ch => char.IsWhiteSpace(ch) || char.IsControl(ch)) || name == "_")
                throw new ArgumentException("Supply a group name of 1 to 24 characters without whitespace or control characters.", parameter);

            EntityType type = group.EntityType;
            var family = type switch
            {
                EntityType.Nodes => GeometryReader.Entity.Nodes,
                EntityType.Beams => GeometryReader.Entity.Beams,
                EntityType.Plates => GeometryReader.Entity.Plates,
                _ => throw new ArgumentOutOfRangeException(parameter, "Groups require a node, beam or plate family.")
            };
            var entities = group.Entities;
            if (entities == null || entities.Count == 0 || entities.Count > GeometryReader.MaximumInventorySize)
                throw new ArgumentException("Supply a nonempty set of up to 1,000,000 entity IDs.", parameter);
            int[] ids = entities.ToArray();
            if (ids.Any(id => id <= 0))
                throw new ArgumentOutOfRangeException(parameter, "Every group entity ID must be positive.");

            if (ids.Distinct().Count() != ids.Length)
                throw new ArgumentException("Group entity IDs must be unique.", parameter);

            return new Request(name, (GroupType)type, family, ids);
        }

        internal static string[] ReadNames(object geometry, GroupType type)
        {
            dynamic native = geometry;
            int ReadCount()
            {
                int count = NativeValues.ReadInt32((object)native.GetGroupCount((int)type), "group count");
                if (count is < 0 or > GeometryReader.MaximumInventorySize)
                    throw new InvalidOperationException("The OpenSTAAD group count is outside the supported range.");
                return count;
            }

            int size = ReadCount();
            if (size == 0)
                return [];
            object names = new string[size];
            int code = NativeValues.ReadInt32((object)native.GetGroupNames((int)type, ref names), "GetGroupNames status");
            if (code != 0)
                throw new InvalidOperationException($"OpenSTAAD GetGroupNames failed with status {code} for {type}.");
            if (names is not Array values || values.Rank != 1 || values.Length != size)
                throw new InvalidOperationException("OpenSTAAD returned the wrong group-name array shape.");
            if (ReadCount() != size)
                throw new InvalidOperationException("The native group inventory changed while its names were read.");

            var result = new string[size];
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int lower = values.GetLowerBound(0);
            for (int i = 0; i < size; i++)
            {
                string name = NativeValues.ReadText(values.GetValue(lower + i), "group name");
                if (string.IsNullOrWhiteSpace(name) || name.IndexOf('\0') >= 0 || !seen.Add(GroupKey(name)))
                    throw new InvalidOperationException("OpenSTAAD returned an unwritten, malformed or repeated group name.");
                result[i] = name;
            }

            return result;
        }

        internal static void Create(object geometry, Request[] groups, string parameter)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Request group in groups)
                if (!names.Add(GroupKey(group.Name)))
                    throw new ArgumentException($"Group name '{group.Name}' is repeated in the batch.", parameter);

            foreach (GroupType type in Enum.GetValues<GroupType>())
                foreach (string existing in ReadNames(geometry, type))
                    if (names.Contains(GroupKey(existing)))
                        throw new InvalidOperationException($"Group '{existing}' is already present in the active model.");

            var families = groups.GroupBy(group => group.Family).ToArray();
            foreach (var family in families)
            {
                var available = GeometryReader.ReadIds(geometry, family.Key).ToHashSet();
                foreach (Request group in family)
                    if (group.Ids.Any(id => !available.Contains(id)))
                        throw new InvalidOperationException($"Group '{group.Name}' refers to an entity missing from the {group.Type} inventory.");
            }

            dynamic native = geometry;
            foreach (Request group in groups)
            {
                int code = NativeValues.ReadInt32((object)native.CreateGroupEx((int)group.Type, group.Name,
                    group.Ids.Length, (int[])group.Ids.Clone()), "CreateGroupEx status");
                if (code != 0)
                    throw new InvalidOperationException($"OpenSTAAD CreateGroupEx failed with status {code} for '{group.Name}'.");
            }

            foreach (var family in families)
            {
                GroupType type = family.First().Type;
                var observed = ReadNames(geometry, type).ToDictionary(GroupKey, StringComparer.OrdinalIgnoreCase);
                foreach (Request group in family)
                {
                    if (!observed.TryGetValue(GroupKey(group.Name), out string actualName))
                        throw new InvalidOperationException($"OpenSTAAD did not report group '{group.Name}' after creation.");
                    VerifyMembers(geometry, actualName, group.Ids);
                }
            }
        }

        internal static string GroupKey(string name) => name.StartsWith('_') ? name : "_" + name;

        internal static Dictionary<string, int[]> ReadMemberships(object geometry, IEnumerable<string> names)
        {
            int remaining = GeometryReader.MaximumInventorySize;
            var memberships = new Dictionary<string, int[]>(StringComparer.Ordinal);
            foreach (string name in names)
            {
                int[] ids = ReadMembers(geometry, name, remaining);
                memberships.Add(name, ids);
                remaining -= ids.Length;
            }
            return memberships;
        }

        internal static HashSet<EntityGroup<T>> ProjectGroups<T>(Dictionary<string, int[]> groups,
            ILookup<int, T> entities, IEqualityComparer<T> comparer) where T : IEntity =>
            groups.Select(group => new EntityGroup<T>
            {
                GroupName = group.Key,
                Entities = new HashSet<T>(group.Value.SelectMany(id => entities[id]), comparer)
            }).ToHashSet();

        internal static void ValidateName(string name, string parameter)
        {
            ArgumentNullException.ThrowIfNull(name, parameter);
            if (name.Length == 0 || name.Any(ch => char.IsWhiteSpace(ch) || char.IsControl(ch)))
                throw new ArgumentException("Supply a group name without whitespace or control characters.", parameter);
        }

        internal static string ReadFamilyName(object geometry, GroupType type, string name)
        {
            string key = GroupKey(name);
            foreach (string candidate in ReadNames(geometry, type))
                if (StringComparer.OrdinalIgnoreCase.Equals(GroupKey(candidate), key))
                    return candidate;

            throw new InvalidOperationException($"OpenSTAAD did not report group '{name}' in the {type} family.");
        }

        private static void VerifyMembers(object geometry, string name, int[] requested)
        {
            if (!requested.ToHashSet().SetEquals(ReadMembers(geometry, name, requested.Length)))
                throw new InvalidOperationException($"OpenSTAAD reported different members for group '{name}'.");
        }

        internal static int[] ReadMembers(object geometry, string name,
            int maximumCount = GeometryReader.MaximumInventorySize)
        {
            dynamic native = geometry;
            int count = NativeValues.ReadInt32((object)native.GetGroupEntityCount(name), "group membership count");
            if (count < 0 || count > maximumCount)
                throw new InvalidOperationException($"OpenSTAAD returned an unsupported membership count {count} for group '{name}'.");
            if (count == 0)
                return [];

            object values = new int[count];
            int written = NativeValues.ReadInt32((object)native.GetGroupEntities(name, ref values), "GetGroupEntities count");
            if (written != count)
                throw new InvalidOperationException($"OpenSTAAD returned {written} for {count} expected members in group '{name}'.");
            if (NativeValues.ReadInt32((object)native.GetGroupEntityCount(name), "group membership count") != count)
                throw new InvalidOperationException($"Group '{name}' membership count changed during the read.");

            return NativeValues.ReadPositiveInt32Ids(values, count, "Group member IDs");
        }
    }
}
