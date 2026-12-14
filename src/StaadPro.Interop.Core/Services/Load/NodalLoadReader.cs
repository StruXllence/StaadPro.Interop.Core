using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class NodalLoadReader
    {
        internal static List<NodalLoad> Read(object binding, ILoadCase lc, int nId, ILoadCase assignmentCase = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nId);
            int caseId = LoadCaseActivation.Activate(binding, lc);
            int count = Count(binding, nId);
            LoadCaseActivation.RequireActiveCase(binding, caseId, "nodal load query");
            if (count == 0)
                return [];

            object fx = LoadAssignmentBuffers.NewDoubleColumn(count);
            object fy = LoadAssignmentBuffers.NewDoubleColumn(count);
            object fz = LoadAssignmentBuffers.NewDoubleColumn(count);
            object mx = LoadAssignmentBuffers.NewDoubleColumn(count);
            object my = LoadAssignmentBuffers.NewDoubleColumn(count);
            object mz = LoadAssignmentBuffers.NewDoubleColumn(count);
            object status = ((dynamic)binding).GetNodalLoads(nId, ref fx, ref fy, ref fz, ref mx, ref my, ref mz);
            if (NativeValues.ReadInt32(status, "GetNodalLoads status") != 0)
                throw new InvalidOperationException($"OpenSTAAD could not read assigned nodal loads for node {nId}.");

            if (Count(binding, nId) != count)
                throw new InvalidOperationException($"The assigned nodal load count changed during retrieval for node {nId}.");
            LoadCaseActivation.RequireActiveCase(binding, caseId, "nodal load query");

            double[] forcesX = LoadAssignmentBuffers.ReadDoubleColumn(fx, count, "Fx");
            double[] forcesY = LoadAssignmentBuffers.ReadDoubleColumn(fy, count, "Fy");
            double[] forcesZ = LoadAssignmentBuffers.ReadDoubleColumn(fz, count, "Fz");
            double[] momentsX = LoadAssignmentBuffers.ReadDoubleColumn(mx, count, "Mx");
            double[] momentsY = LoadAssignmentBuffers.ReadDoubleColumn(my, count, "My");
            double[] momentsZ = LoadAssignmentBuffers.ReadDoubleColumn(mz, count, "Mz");
            var result = new List<NodalLoad>(count);
            for (int i = 0; i < count; i++)
            {
                var forces = new Forces(forcesX[i], forcesY[i], forcesZ[i], momentsX[i], momentsY[i], momentsZ[i]);
                result.Add(new NodalLoad(assignmentCase ?? lc, forces));
            }
            return result;
        }

        private static int Count(object binding, int nId)
        {
            int count = NativeValues.ReadInt32((object)((dynamic)binding).GetNodalLoadCount(nId), "nodal load count");
            if (count < 0 || count > LoadAssignmentBuffers.MaximumCount)
                throw new InvalidOperationException($"OpenSTAAD returned an invalid nodal load count ({count}) for node {nId}.");
            return count;
        }
    }
}
