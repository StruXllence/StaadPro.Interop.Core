using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class RepeatLoadAssignment
    {
        internal static void Add(object binding, int loadCaseId, IDictionary<int, double> loadCaseNumberFactorPairs)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(loadCaseId);
            ArgumentNullException.ThrowIfNull(loadCaseNumberFactorPairs);

            var pairs = new List<KeyValuePair<int, double>>();
            var sourceIds = new HashSet<int>();
            foreach (var pair in loadCaseNumberFactorPairs)
            {
                if (pairs.Count == LoadAssignmentBuffers.MaximumCount)
                    throw new ArgumentException("The repeat-load selection exceeds the supported size.", nameof(loadCaseNumberFactorPairs));
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pair.Key, nameof(loadCaseNumberFactorPairs));
                if (!double.IsFinite(pair.Value))
                    throw new ArgumentOutOfRangeException(nameof(loadCaseNumberFactorPairs), "Repeat-load factors must be finite.");
                if (pair.Key == loadCaseId || !sourceIds.Add(pair.Key))
                    throw new ArgumentException("Source case numbers must be distinct and cannot include the target case.", nameof(loadCaseNumberFactorPairs));
                pairs.Add(pair);
            }
            if (pairs.Count == 0)
                throw new ArgumentException("Supply at least one primary load case and factor.", nameof(loadCaseNumberFactorPairs));

            var available = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.PrimaryLoad));
            if (!available.Contains(loadCaseId))
                throw new InvalidOperationException($"OpenSTAAD has no primary target load case {loadCaseId}.");

            var ids = new int[pairs.Count];
            var factors = new double[pairs.Count];
            for (int i = 0; i < pairs.Count; i++)
            {
                var pair = pairs[i];
                if (!available.Contains(pair.Key))
                    throw new InvalidOperationException($"OpenSTAAD has no primary source load case {pair.Key}.");
                ids[i] = pair.Key;
                factors[i] = pair.Value;
            }

            LoadCaseActivation.ActivateInventoriedPrimary(binding, loadCaseId);
            object reply = ((dynamic)binding).AddRepeatLoad(ids, factors);
            int status = NativeValues.ReadInt32(reply, "AddRepeatLoad status");
            if (status != 1 || LoadCaseActivation.ReadActiveCase(binding) != loadCaseId)
                throw new InvalidOperationException($"OpenSTAAD could not confirm the repeat load in case {loadCaseId} (status {status}). Inspect the model before retrying.");
        }
    }
}
