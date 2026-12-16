using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadCaseClearing
    {
        internal static bool Clear(object binding, IEnumerable<int> lcIds, bool isReferenceLoad)
        {
            LoadCaseType family = isReferenceLoad ? LoadCaseType.ReferenceLoad : LoadCaseType.PrimaryLoad;
            int[] ids = CaptureExistingCases(binding, lcIds, family);
            if (ids.Length == 0)
                return true;

            object reply = ((dynamic)binding).ClearPrimaryLoadCase(ids, isReferenceLoad);
            return NativeValues.ReadBoolean(reply, "ClearPrimaryLoadCase status");
        }

        internal static bool ClearReference(object binding, IEnumerable<int> lcIds)
        {
            int[] ids = CaptureExistingCases(binding, lcIds, LoadCaseType.ReferenceLoad);
            if (ids.Length == 0)
                return true;

            object reply = ((dynamic)binding).ClearReferenceLoadCase(ids);
            return NativeValues.ReadBoolean(reply, "ClearReferenceLoadCase status");
        }

        internal static IEnumerable<int> SelectIds(IEnumerable<ILoadCase> loadCases, LoadCaseType family, string parameterName)
        {
            ArgumentNullException.ThrowIfNull(loadCases, parameterName);
            int count = 0;
            foreach (ILoadCase loadCase in loadCases)
            {
                if (++count > LoadCaseMetadataReader.MaximumCases)
                    throw new ArgumentException("The selection exceeds 100,000 case records.", parameterName);
                if (loadCase == null)
                    throw new ArgumentException("The selection contains a null case record.", parameterName);
                if (loadCase.CaseType != family)
                    continue;

                int id = loadCase.Id;
                if (id <= 0)
                    throw new ArgumentOutOfRangeException(parameterName, "Every selected case number must be positive.");
                yield return id;
            }
        }

        private static int[] CaptureExistingCases(object binding, IEnumerable<int> lcIds, LoadCaseType family)
        {
            List<int> ids = LoadCaseMetadataReader.CaptureIds(lcIds, nameof(lcIds));
            if (ids.Count == 0)
                return Array.Empty<int>();

            var available = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, family));
            foreach (int id in ids)
            {
                if (!available.Contains(id))
                    throw new InvalidOperationException($"OpenSTAAD has no {(family == LoadCaseType.ReferenceLoad ? "reference" : "primary")} load case {id}.");
            }
            return ids.ToArray();
        }
    }
}
