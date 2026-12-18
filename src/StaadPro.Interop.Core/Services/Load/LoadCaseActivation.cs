using System;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadCaseActivation
    {
        internal static int Activate(object binding, ILoadCase lc)
        {
            var (caseId, family) = Capture(lc);
            Activate(binding, caseId, family);
            return caseId;
        }

        internal static (int Id, LoadCaseType Family) Capture(ILoadCase lc, string parameterName = null)
        {
            parameterName ??= nameof(lc);
            ArgumentNullException.ThrowIfNull(lc, parameterName);
            int caseId = lc.Id;
            LoadCaseType family = lc.CaseType;
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(caseId, parameterName);
            if (family is not (LoadCaseType.PrimaryLoad or LoadCaseType.ReferenceLoad))
                throw new NotSupportedException("Select a primary or reference load case.");

            return (caseId, family);
        }

        internal static void ActivatePrimary(object binding, int caseId) =>
            Activate(binding, caseId, LoadCaseType.PrimaryLoad);

        internal static void Activate(object binding, int caseId, LoadCaseType family)
        {
            bool isPrimary = family == LoadCaseType.PrimaryLoad;
            string name = isPrimary ? "primary" : "reference";
            if (Array.IndexOf(LoadCaseMetadataReader.ReadIds(binding, family), caseId) < 0)
                throw new InvalidOperationException($"OpenSTAAD has no {name} load case {caseId}.");

            ActivateInventoriedCase(binding, caseId, family);
        }

        // The repeat-load scan takes one qualified inventory for the batch and verifies it after reading.
        internal static void ActivateInventoriedPrimary(object binding, int caseId) =>
            ActivateInventoriedCase(binding, caseId, LoadCaseType.PrimaryLoad);

        internal static void ActivateInventoriedCase(object binding, int caseId, LoadCaseType family)
        {
            bool isPrimary = family == LoadCaseType.PrimaryLoad;
            dynamic load = binding;
            bool acknowledged;
            if (isPrimary)
            {
                object status = load.SetLoadActive(caseId);
                acknowledged = status is bool flag ? flag : NativeValues.ReadInt32(status, "SetLoadActive result") is 1 or -1;
            }
            else
            {
                object status = load.SetReferenceLoadActive(caseId);
                acknowledged = NativeValues.ReadInt32(status, "SetReferenceLoadActive result") == caseId;
            }

            if (!acknowledged || ReadActiveCase(binding) != caseId)
                throw new InvalidOperationException($"OpenSTAAD could not activate {(isPrimary ? "primary" : "reference")} load case {caseId}.");
        }

        internal static int ReadActiveCase(object binding) =>
            NativeValues.ReadInt32((object)((dynamic)binding).GetActiveLoad(), "active case number");

        internal static void RequireActiveCase(object binding, int id, string operation)
        {
            if (ReadActiveCase(binding) != id)
                throw new InvalidOperationException($"Load case {id} is no longer active during the {operation}.");
        }
    }
}
