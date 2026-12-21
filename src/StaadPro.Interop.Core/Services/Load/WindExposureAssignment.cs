using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class WindExposureAssignment
    {
        internal static int Add(object binding, int typeNo, double exposureFactor, IEnumerable<int> nodeIds,
            string selectionParameter)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(typeNo);
            if (!double.IsFinite(exposureFactor) || exposureFactor < 0)
                throw new ArgumentOutOfRangeException(nameof(exposureFactor), "The exposure factor must be finite and nonnegative.");
            ArgumentNullException.ThrowIfNull(nodeIds, selectionParameter);

            var selection = new List<int>();
            foreach (int nodeId in nodeIds)
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId, selectionParameter);
                if (selection.Count == LoadAssignmentBuffers.MaximumCount)
                    throw new ArgumentException("Supply at most 100,000 node numbers per wind exposure assignment.", selectionParameter);
                selection.Add(nodeId);
            }

            if (selection.Count == 0)
                throw new ArgumentException("Select at least one analytical node.", selectionParameter);

            object status = ((dynamic)binding).AddWindExposure(typeNo, exposureFactor, selection.ToArray());
            return NativeValues.ReadInt32(status, "AddWindExposure status");
        }
    }
}
