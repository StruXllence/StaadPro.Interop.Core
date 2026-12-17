using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class SelfWeightAssignment
    {
        internal static void Add(object binding, int loadCaseId, LoadCaseType lcType, IEnumerable<int> entities,
            SelfWeightDirection loadDirection, double factor)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(loadCaseId);
            if (lcType is not (LoadCaseType.PrimaryLoad or LoadCaseType.ReferenceLoad))
                throw new NotSupportedException("Select a primary or reference load case for self-weight.");
            if (!Enum.IsDefined(loadDirection))
                throw new ArgumentOutOfRangeException(nameof(loadDirection));
            if (!double.IsFinite(factor))
                throw new ArgumentOutOfRangeException(nameof(factor), "The self-weight factor must be finite.");

            int[] ids = LoadCaseMetadataReader.CaptureIds(entities, nameof(entities)).ToArray();
            if (ids.Length == 0)
                return;

            LoadCaseActivation.Activate(binding, loadCaseId, lcType);
            object reply = ((dynamic)binding).AddSelfWeightInXYZToGeometry(ids, (int)loadDirection, factor);
            bool accepted = reply is bool flag ? flag : NativeValues.ReadInt32(reply, "AddSelfWeightInXYZToGeometry status") is 1 or -1;
            if (!accepted)
                throw new InvalidOperationException("OpenSTAAD did not confirm the self-weight assignment. Inspect the model before retrying.");

            LoadCaseActivation.RequireActiveCase(binding, loadCaseId, "self-weight assignment");
        }
    }
}
