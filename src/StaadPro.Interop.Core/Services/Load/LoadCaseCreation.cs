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

        internal static void CreatePrimaryBatch(object binding, HashSet<ILoadCase> primaryLoads)
        {
            if (primaryLoads == null || primaryLoads.Count == 0)
                return;
            if (primaryLoads.Count > LoadCaseMetadataReader.MaximumCases)
                throw new ArgumentException("At most 100,000 primary definitions may be submitted.", nameof(primaryLoads));

            var definitions = new List<PrimaryDefinition>(primaryLoads.Count);
            var requested = new HashSet<int>();
            foreach (ILoadCase loadCase in primaryLoads)
            {
                if (loadCase == null || loadCase.CaseType != LoadCaseType.PrimaryLoad)
                    throw new ArgumentException("Every definition must be a non-null primary load case.", nameof(primaryLoads));

                int id = loadCase.Id;
                string title = loadCase.Title;
                LoadType type = loadCase.Type;
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(primaryLoads));
                ValidateDefinition(title, type);
                if (!requested.Add(id))
                    throw new ArgumentException($"The batch repeats primary load case number {id}.", nameof(primaryLoads));
                definitions.Add(new PrimaryDefinition(id, title, type));
            }

            var occupied = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.PrimaryLoad));
            occupied.UnionWith(LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.LoadCombination));
            foreach (int id in requested)
            {
                if (occupied.Contains(id))
                    throw new InvalidOperationException($"OpenSTAAD already has a primary load case or load combination numbered {id}.");
            }

            definitions.Sort((left, right) => left.Id.CompareTo(right.Id));
            foreach (PrimaryDefinition definition in definitions)
                WriteNumbered(binding, definition.Id, definition.Title, definition.Type, LoadCaseType.PrimaryLoad);

            ConfirmBatchInventory(binding, LoadCaseType.PrimaryLoad, requested, "primary load case");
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

        private sealed record PrimaryDefinition(int Id, string Title, LoadType Type);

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
