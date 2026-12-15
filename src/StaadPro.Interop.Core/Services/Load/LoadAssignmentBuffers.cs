using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadAssignmentBuffers
    {
        internal const int MaximumCount = 100_000;

        internal static int[] CaptureSelection<TEntity>(IEnumerable<TEntity> entities, string parameter, string entityName,
            ref int count) where TEntity : class, IEntity
        {
            ArgumentNullException.ThrowIfNull(entities, parameter);
            var ids = new List<int>();
            var seen = new HashSet<int>();
            foreach (TEntity entity in entities)
            {
                if (++count > MaximumCount)
                    throw new ArgumentException($"The {entityName} selection exceeds the supported size.", parameter);
                if (entity is null)
                    throw new ArgumentException($"The {entityName} selection contains a null entry.", parameter);
                int id = entity.Id;
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, parameter);
                if (seen.Add(id))
                    ids.Add(id);
            }
            if (ids.Count == 0)
                throw new ArgumentException($"Select at least one {entityName}.", parameter);
            return ids.ToArray();
        }

        internal static int ReadMemberCount(object value, string assignment, int member)
        {
            int count = NativeValues.ReadInt32(value, assignment + " count");
            if (count < 0 || count > MaximumCount)
                throw new InvalidOperationException($"OpenSTAAD returned an invalid {assignment} count ({count}) for member {member}.");
            return count;
        }

        internal static double[] NewDoubleColumn(int count)
        {
            var column = new double[count];
            Array.Fill(column, double.NaN);
            return column;
        }

        internal static Array RequireColumn<T>(object value, int count, string name)
        {
            if (value is not Array array || array.Rank != 1 || array.Length != count ||
                array.GetType().GetElementType() != typeof(T))
                throw new InvalidOperationException($"The {name} column must contain exactly {count} {typeof(T).Name} values.");
            return array;
        }

        internal static double[] ReadDoubleColumn(object value, int count, string name)
        {
            Array array = RequireColumn<double>(value, count, name);
            var copy = new double[count];
            int lowerBound = array.GetLowerBound(0);
            for (int i = 0; i < count; i++)
            {
                double entry = (double)array.GetValue(lowerBound + i);
                if (!double.IsFinite(entry))
                    throw new InvalidOperationException($"The {name} column contains unwritten or nonfinite data.");
                copy[i] = entry;
            }
            return copy;
        }

        internal static LoadDirection[] ReadDirectionColumn(object value, int count, string assignment, int member)
        {
            Array array = RequireColumn<int>(value, count, "Direction");
            var directions = new LoadDirection[count];
            int lowerBound = array.GetLowerBound(0);
            for (int i = 0; i < count; i++)
            {
                int code = (int)array.GetValue(lowerBound + i);
                var direction = (LoadDirection)code;
                if (!Enum.IsDefined(direction))
                    throw new InvalidOperationException($"OpenSTAAD returned an invalid {assignment} direction ({code}) for member {member}.");
                directions[i] = direction;
            }
            return directions;
        }
    }
}
