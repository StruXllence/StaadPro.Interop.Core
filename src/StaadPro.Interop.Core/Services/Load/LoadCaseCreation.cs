using System;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadCaseCreation
    {
        internal static void Create(object binding, ILoadCase lc)
        {
            var (id, family) = LoadCaseActivation.Capture(lc);
            Create(binding, id, lc.Title, lc.Type, family);
        }

        internal static int Create(object binding, int lcId, string lcTitle, LoadType loadType, LoadCaseType family)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lcId);
            ArgumentNullException.ThrowIfNull(lcTitle);
            if (!Enum.IsDefined(loadType))
                throw new ArgumentOutOfRangeException(nameof(loadType), "The engineering load type is undefined.");

            bool primary = family == LoadCaseType.PrimaryLoad;
            string kind = primary ? "primary load case" : "reference load definition";
            if (Contains(binding, family, lcId))
                throw new InvalidOperationException($"OpenSTAAD already has a {kind} numbered {lcId}.");
            if (primary && Contains(binding, LoadCaseType.LoadCombination, lcId))
                throw new InvalidOperationException($"OpenSTAAD already has a load combination numbered {lcId}.");

            dynamic load = binding;
            object reply = primary
                ? load.CreateNewPrimaryLoadEx2(lcTitle, (int)loadType, lcId)
                : load.CreateNewReferenceLoad(lcId, lcTitle, (int)loadType);
            int created = NativeValues.ReadInt32(reply, $"{kind} creation result");
            if (created != lcId)
                throw new InvalidOperationException($"OpenSTAAD returned {created} when creating {kind} {lcId}. Inspect the model before retrying.");
            if (!Contains(binding, family, lcId))
                throw new InvalidOperationException($"OpenSTAAD returned {created}, but the {kind} inventory does not contain that number. Inspect the model before retrying.");

            return created;
        }

        private static bool Contains(object binding, LoadCaseType family, int id) =>
            Array.IndexOf(LoadCaseMetadataReader.ReadIds(binding, family), id) >= 0;
    }
}
