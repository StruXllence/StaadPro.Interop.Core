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
            ValidateDefinition(lcTitle, loadType);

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
            ConfirmInventory(binding, family, created, kind);
            return created;
        }

        internal static int CreatePrimary(object binding, string lcTitle, LoadType loadType)
        {
            ValidateDefinition(lcTitle, loadType);
            int[] existingPrimary = LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.PrimaryLoad);
            int[] existingCombinations = LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.LoadCombination);

            object reply = ((dynamic)binding).CreateNewPrimaryLoadEx(lcTitle, (int)loadType);
            int created = NativeValues.ReadInt32(reply, "primary load case creation result");
            if (created <= 0)
                throw new InvalidOperationException($"OpenSTAAD returned {created} when creating a primary load case. Inspect the model before retrying.");
            if (Array.IndexOf(existingPrimary, created) >= 0 || Array.IndexOf(existingCombinations, created) >= 0)
                throw new InvalidOperationException($"OpenSTAAD returned previously occupied load case number {created}. Inspect the model before retrying.");

            ConfirmInventory(binding, LoadCaseType.PrimaryLoad, created, "primary load case");
            return created;
        }

        private static void ValidateDefinition(string lcTitle, LoadType loadType)
        {
            ArgumentNullException.ThrowIfNull(lcTitle);
            if (!Enum.IsDefined(loadType))
                throw new ArgumentOutOfRangeException(nameof(loadType), "The engineering load type is undefined.");
        }

        private static void ConfirmInventory(object binding, LoadCaseType family, int id, string kind)
        {
            if (!Contains(binding, family, id))
                throw new InvalidOperationException($"OpenSTAAD returned {id}, but the {kind} inventory does not contain that number. Inspect the model before retrying.");
        }

        private static bool Contains(object binding, LoadCaseType family, int id) =>
            Array.IndexOf(LoadCaseMetadataReader.ReadIds(binding, family), id) >= 0;
    }
}
