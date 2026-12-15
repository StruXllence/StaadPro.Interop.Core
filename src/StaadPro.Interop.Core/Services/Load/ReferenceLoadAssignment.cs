using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class ReferenceLoadAssignment
    {
        internal static void Add(object binding, int loadCaseId, Dictionary<int, double> loadCaseNumberFactorPairs)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(loadCaseId);
            ArgumentNullException.ThrowIfNull(loadCaseNumberFactorPairs);

            var referenceIds = new List<int>();
            var factors = new List<double>();
            foreach (var (referenceId, factor) in loadCaseNumberFactorPairs)
            {
                if (referenceIds.Count == LoadAssignmentBuffers.MaximumCount)
                    throw new ArgumentException("The reference load selection exceeds the supported size.", nameof(loadCaseNumberFactorPairs));
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(referenceId, nameof(loadCaseNumberFactorPairs));
                if (!double.IsFinite(factor))
                    throw new ArgumentOutOfRangeException(nameof(loadCaseNumberFactorPairs), "All reference load factors must be finite.");
                referenceIds.Add(referenceId);
                factors.Add(factor);
            }
            if (referenceIds.Count == 0)
                throw new ArgumentException("Supply at least one reference load and factor.", nameof(loadCaseNumberFactorPairs));

            int[] ids = referenceIds.ToArray();
            double[] values = factors.ToArray();
            var available = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.ReferenceLoad));
            foreach (int id in ids)
            {
                if (!available.Contains(id))
                    throw new InvalidOperationException($"OpenSTAAD has no reference load case {id}.");
            }

            LoadCaseActivation.ActivatePrimary(binding, loadCaseId);
            object reply = ((dynamic)binding).AddReferenceLoad(ids, values);
            int status = NativeValues.ReadInt32(reply, "AddReferenceLoad status");
            if (status != 0 || LoadCaseActivation.ReadActiveCase(binding) != loadCaseId)
                throw new InvalidOperationException($"OpenSTAAD could not confirm the reference load item in case {loadCaseId} (status {status}). Inspect the model before retrying.");
        }
    }
}
