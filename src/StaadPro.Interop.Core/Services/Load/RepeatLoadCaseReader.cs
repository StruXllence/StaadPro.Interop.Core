using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class RepeatLoadCaseReader
    {
        internal static HashSet<ILoadCase> Read(object binding)
        {
            int[] primaryIds = LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.PrimaryLoad);
            var result = new HashSet<ILoadCase>();
            foreach (int id in primaryIds)
            {
                LoadCaseActivation.ActivateInventoriedPrimary(binding, id);
                object raw = ((dynamic)binding).GetRepeatLoadCount();
                int count = NativeValues.ReadInt32(raw, "repeat load command count");
                LoadCaseActivation.RequireActiveCase(binding, id, "repeat load discovery");
                if (count < 0)
                    throw new InvalidOperationException($"OpenSTAAD returned a negative repeat load command count for case {id}.");

                if (count > 0)
                {
                    var primary = (LoadCase)LoadCaseMetadataReader.Read(binding, id, true);
                    primary.CaseType = LoadCaseType.RepeatLoad;
                    LoadCaseActivation.RequireActiveCase(binding, id, "repeat load metadata query");
                    result.Add(primary);
                }
            }

            if (primaryIds.Length > 0 &&
                !LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.PrimaryLoad).ToHashSet().SetEquals(primaryIds))
                throw new InvalidOperationException("The primary load case inventory changed during repeat load discovery.");

            return result;
        }
    }
}
