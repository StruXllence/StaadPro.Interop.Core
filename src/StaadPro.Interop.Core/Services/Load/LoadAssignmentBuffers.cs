using System;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadAssignmentBuffers
    {
        internal const int MaximumCount = 100_000;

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
    }
}
