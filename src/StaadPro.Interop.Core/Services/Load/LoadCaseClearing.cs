using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadCaseClearing
    {
        internal static bool Clear(object binding, IEnumerable<int> lcIds, bool isReferenceLoad)
        {
            List<int> ids = LoadCaseMetadataReader.CaptureIds(lcIds, nameof(lcIds));
            if (ids.Count == 0)
                return true;

            LoadCaseType family = isReferenceLoad ? LoadCaseType.ReferenceLoad : LoadCaseType.PrimaryLoad;
            var available = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, family));
            foreach (int id in ids)
            {
                if (!available.Contains(id))
                    throw new InvalidOperationException($"OpenSTAAD has no {(isReferenceLoad ? "reference" : "primary")} load case {id}.");
            }

            object reply = ((dynamic)binding).ClearPrimaryLoadCase(ids.ToArray(), isReferenceLoad);
            return NativeValues.ReadBoolean(reply, "ClearPrimaryLoadCase status");
        }
    }
}
