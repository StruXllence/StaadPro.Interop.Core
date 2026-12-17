using System;
using System.Collections.Generic;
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

            WriteNumbered(binding, lcId, lcTitle, loadType, family);
            ConfirmInventory(binding, family, lcId, kind);
            return lcId;
        }

        internal static void CreatePrimaryBatch(object binding, HashSet<ILoadCase> primaryLoads) =>
            CreateBatch(binding, primaryLoads, LoadCaseType.PrimaryLoad, nameof(primaryLoads));

        internal static void CreateReferenceBatch(object binding, HashSet<ILoadCase> referenceLoads) =>
            CreateBatch(binding, referenceLoads, LoadCaseType.ReferenceLoad, nameof(referenceLoads));

        private static void CreateBatch(object binding, HashSet<ILoadCase> cases, LoadCaseType family, string parameterName)
        {
            if (cases == null || cases.Count == 0)
                return;

            bool primary = family == LoadCaseType.PrimaryLoad;
            string kind = primary ? "primary load case" : "reference load definition";
            if (cases.Count > LoadCaseMetadataReader.MaximumCases)
                throw new ArgumentException($"At most {LoadCaseMetadataReader.MaximumCases:N0} {kind} entries may be submitted.", parameterName);

            var definitions = new List<NumberedDefinition>(cases.Count);
            var requested = new HashSet<int>();
            foreach (ILoadCase loadCase in cases)
            {
                if (loadCase == null || loadCase.CaseType != family)
                    throw new ArgumentException($"Every entry must be a non-null {kind}.", parameterName);

                int id = loadCase.Id;
                string title = loadCase.Title;
                LoadType type = loadCase.Type;
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, parameterName);
                ValidateDefinition(title, type);
                if (!requested.Add(id))
                    throw new ArgumentException($"The batch repeats {kind} number {id}.", parameterName);
                definitions.Add(new NumberedDefinition(id, title, type));
            }

            var occupied = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, family));
            string occupiedKind = kind;
            if (primary)
            {
                occupied.UnionWith(LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.LoadCombination));
                occupiedKind += " or load combination";
            }
            foreach (int id in requested)
            {
                if (occupied.Contains(id))
                    throw new InvalidOperationException($"OpenSTAAD already has a {occupiedKind} numbered {id}.");
            }

            definitions.Sort((left, right) => left.Id.CompareTo(right.Id));
            foreach (NumberedDefinition definition in definitions)
                WriteNumbered(binding, definition.Id, definition.Title, definition.Type, family);

            ConfirmBatchInventory(binding, family, requested, kind);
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

        private static void WriteNumbered(object binding, int id, string title, LoadType type, LoadCaseType family)
        {
            bool primary = family == LoadCaseType.PrimaryLoad;
            dynamic load = binding;
            object reply = primary
                ? load.CreateNewPrimaryLoadEx2(title, (int)type, id)
                : load.CreateNewReferenceLoad(id, title, (int)type);
            RequireCreatedNumber(reply, id, primary ? "primary load case" : "reference load definition");
        }

        internal static void RequireCreatedNumber(object reply, int requested, string kind)
        {
            int created = NativeValues.ReadInt32(reply, $"{kind} creation result");
            if (created != requested)
                throw new InvalidOperationException($"OpenSTAAD returned {created} when creating {kind} {requested}. Inspect the model before retrying.");
        }

        internal static void ConfirmBatchInventory(object binding, LoadCaseType family, HashSet<int> requested, string kind)
        {
            var observed = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, family));
            foreach (int id in requested)
            {
                if (!observed.Contains(id))
                    throw new InvalidOperationException($"OpenSTAAD acknowledged {kind} {id}, but its inventory does not contain that number. Inspect the model before retrying.");
            }
        }

        private sealed record NumberedDefinition(int Id, string Title, LoadType Type);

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
