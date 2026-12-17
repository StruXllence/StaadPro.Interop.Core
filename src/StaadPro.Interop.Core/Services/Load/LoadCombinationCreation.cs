using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadCombinationCreation
    {
        internal static void Create(object binding, IEnumerable<EditorLoadCombination> loadCombinations)
        {
            if (loadCombinations == null)
                return;

            var requested = new HashSet<int>();
            List<Definition> definitions = Capture(loadCombinations, requested);
            if (definitions.Count == 0)
                return;

            var primaryIds = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.PrimaryLoad));
            var combinationIds = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, LoadCaseType.LoadCombination));
            foreach (Definition definition in definitions)
            {
                if (primaryIds.Contains(definition.Id) || combinationIds.Contains(definition.Id))
                    throw new InvalidOperationException($"OpenSTAAD already has a primary load case or load combination numbered {definition.Id}.");

                foreach (int source in definition.Factors.Keys)
                {
                    if (!primaryIds.Contains(source))
                        throw new InvalidOperationException($"Load combination {definition.Id} references primary load case {source}, which is missing from the model.");
                }
            }

            dynamic load = binding;
            foreach (Definition definition in definitions)
            {
                object reply = load.CreateNewLoadCombination(definition.Title, definition.Id);
                LoadCaseCreation.RequireCreatedNumber(reply, definition.Id, "load combination");
                foreach (KeyValuePair<int, double> factor in definition.Factors)
                {
                    object status = load.AddLoadAndFactorToCombination(definition.Id, factor.Key, factor.Value);
                    if (NativeValues.ReadInt32(status, "AddLoadAndFactorToCombination status") != 0)
                        throw new InvalidOperationException($"OpenSTAAD failed to add case {factor.Key} to combination {definition.Id}. Inspect the model before retrying.");
                }
            }
            LoadCaseCreation.ConfirmBatchInventory(binding, LoadCaseType.LoadCombination, requested, "load combination");
        }

        private static List<Definition> Capture(IEnumerable<EditorLoadCombination> loadCombinations, HashSet<int> requested)
        {
            var definitions = new List<Definition>();
            int count = 0;
            int availableFactors = LoadCaseMetadataReader.MaximumCases;
            foreach (EditorLoadCombination combination in loadCombinations)
            {
                if (++count > LoadCaseMetadataReader.MaximumCases)
                    throw new ArgumentException("At most 100,000 combination records may be submitted.", nameof(loadCombinations));
                if (combination == null)
                    continue;

                Dictionary<int, double> factors = combination.Factors;
                if (!EditorLoadCombination.HasUsableFactors(factors))
                    continue;

                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(combination.Id, nameof(loadCombinations));
                if (combination.Title == null)
                    throw new ArgumentException($"Load combination {combination.Id} must have a title.", nameof(loadCombinations));
                if (!requested.Add(combination.Id))
                    throw new ArgumentException($"The batch repeats load combination number {combination.Id}.", nameof(loadCombinations));
                if (factors.Count > availableFactors)
                    throw new ArgumentException("At most 100,000 retained factors may be submitted.", nameof(loadCombinations));

                availableFactors -= factors.Count;
                definitions.Add(new Definition(combination.Id, combination.Title, factors));
            }
            return definitions;
        }

        private sealed record Definition(int Id, string Title, Dictionary<int, double> Factors);
    }
}
