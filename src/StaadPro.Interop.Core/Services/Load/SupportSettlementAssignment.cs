using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class SupportSettlementAssignment
    {
        internal static void Add(object binding, ILoadCase lc, int nodeId, SettlementDirection direction,
            double mmSettlement, string nodeParameter)
        {
            var (caseId, family) = LoadCaseActivation.Capture(lc);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId, nodeParameter);
            ValidateSettlement(direction, mmSettlement);
            Write(binding, caseId, family, [nodeId], direction, mmSettlement);
        }

        internal static void Add(object binding, ILoadCase lc, IEnumerable<int> nodeIds,
            SettlementDirection direction, double mmSettlement, string nodeParameter)
        {
            var (caseId, family) = LoadCaseActivation.Capture(lc);
            ArgumentNullException.ThrowIfNull(nodeIds, nodeParameter);
            ValidateSettlement(direction, mmSettlement);

            var selection = new List<int>();
            foreach (int nodeId in nodeIds)
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId, nodeParameter);
                if (selection.Count == LoadAssignmentBuffers.MaximumCount)
                    throw new ArgumentException("Supply at most 100,000 nodes per settlement assignment.", nodeParameter);
                selection.Add(nodeId);
            }

            if (selection.Count != 0)
                Write(binding, caseId, family, selection.ToArray(), direction, mmSettlement);
        }

        private static void ValidateSettlement(SettlementDirection direction, double mmSettlement)
        {
            if (!Enum.IsDefined(direction))
                throw new ArgumentOutOfRangeException(nameof(direction));
            if (!double.IsFinite(mmSettlement))
                throw new ArgumentOutOfRangeException(nameof(mmSettlement), "The settlement must be finite.");
        }

        private static void Write(object binding, int caseId, LoadCaseType family, int[] nodeIds,
            SettlementDirection direction, double mmSettlement)
        {
            LoadCaseActivation.Activate(binding, caseId, family);
            object reply = ((dynamic)binding).AddSupportDisplacement(nodeIds, (int)direction, mmSettlement / 1000d);
            int status = NativeValues.ReadInt32(reply, "AddSupportDisplacement status");
            if (status != 0)
                throw new InvalidOperationException($"OpenSTAAD returned support displacement status {status}. Inspect the model before retrying.");

            LoadCaseActivation.RequireActiveCase(binding, caseId, "support settlement assignment");
        }
    }
}
