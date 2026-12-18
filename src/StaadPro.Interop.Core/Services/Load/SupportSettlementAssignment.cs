using System;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class SupportSettlementAssignment
    {
        internal static void Add(object binding, ILoadCase lc, int nodeId, SettlementDirection direction, double mmSettlement)
        {
            var (caseId, family) = LoadCaseActivation.Capture(lc);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId);
            if (!Enum.IsDefined(direction))
                throw new ArgumentOutOfRangeException(nameof(direction));
            if (!double.IsFinite(mmSettlement))
                throw new ArgumentOutOfRangeException(nameof(mmSettlement), "The settlement must be finite.");

            LoadCaseActivation.Activate(binding, caseId, family);
            object reply = ((dynamic)binding).AddSupportDisplacement(new[] { nodeId }, (int)direction, mmSettlement / 1000d);
            int status = NativeValues.ReadInt32(reply, "AddSupportDisplacement status");
            if (status != 0)
                throw new InvalidOperationException($"OpenSTAAD returned support displacement status {status}. Inspect the model before retrying.");

            LoadCaseActivation.RequireActiveCase(binding, caseId, "support settlement assignment");
        }
    }
}
