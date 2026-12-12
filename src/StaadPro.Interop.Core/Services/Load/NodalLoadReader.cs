using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class NodalLoadReader
    {
        private const int MaximumAssignments = 100_000;

        internal static List<NodalLoad> Read(object binding, ILoadCase lc, int nId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nId);
            int caseId = LoadCaseActivation.Activate(binding, lc);
            int count = Count(binding, nId);
            VerifyActiveCase(binding, caseId);
            if (count == 0)
                return [];

            object fx = NewColumn(count), fy = NewColumn(count), fz = NewColumn(count);
            object mx = NewColumn(count), my = NewColumn(count), mz = NewColumn(count);
            object status = ((dynamic)binding).GetNodalLoads(nId, ref fx, ref fy, ref fz, ref mx, ref my, ref mz);
            if (NativeValues.ReadInt32(status, "GetNodalLoads status") != 0)
                throw new InvalidOperationException($"OpenSTAAD could not read assigned nodal loads for node {nId}.");

            if (Count(binding, nId) != count)
                throw new InvalidOperationException($"The assigned nodal load count changed during retrieval for node {nId}.");
            VerifyActiveCase(binding, caseId);

            double[] forcesX = ReadColumn(fx, count, "Fx");
            double[] forcesY = ReadColumn(fy, count, "Fy");
            double[] forcesZ = ReadColumn(fz, count, "Fz");
            double[] momentsX = ReadColumn(mx, count, "Mx");
            double[] momentsY = ReadColumn(my, count, "My");
            double[] momentsZ = ReadColumn(mz, count, "Mz");
            var result = new List<NodalLoad>(count);
            for (int i = 0; i < count; i++)
            {
                var forces = new Forces(forcesX[i], forcesY[i], forcesZ[i], momentsX[i], momentsY[i], momentsZ[i]);
                result.Add(new NodalLoad(lc, forces));
            }
            return result;
        }

        private static int Count(object binding, int nId)
        {
            int count = NativeValues.ReadInt32((object)((dynamic)binding).GetNodalLoadCount(nId), "nodal load count");
            if (count < 0 || count > MaximumAssignments)
                throw new InvalidOperationException($"OpenSTAAD returned an invalid nodal load count ({count}) for node {nId}.");
            return count;
        }

        private static void VerifyActiveCase(object binding, int id)
        {
            if (LoadCaseActivation.ReadActiveCase(binding) != id)
                throw new InvalidOperationException($"Load case {id} is no longer active during the nodal load query.");
        }

        private static double[] NewColumn(int count)
        {
            var column = new double[count];
            Array.Fill(column, double.NaN);
            return column;
        }

        private static double[] ReadColumn(object value, int count, string component)
        {
            if (value is not Array array || array.Rank != 1 || array.Length != count ||
                array.GetType().GetElementType() != typeof(double))
                throw new InvalidOperationException($"The {component} column must contain exactly {count} Double values.");

            var copy = new double[count];
            int lowerBound = array.GetLowerBound(0);
            for (int i = 0; i < count; i++)
            {
                double entry = (double)array.GetValue(lowerBound + i);
                if (!double.IsFinite(entry))
                    throw new InvalidOperationException($"The {component} column contains unwritten or nonfinite data.");
                copy[i] = entry;
            }
            return copy;
        }
    }
}
