using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadEnvelopeCreation
    {
        internal static void Create(object binding, int envelopId, LoadEnvelopType envelopType, IEnumerable<int> loadCaseList) =>
            Create(binding, envelopId, envelopType, loadCaseList, nameof(loadCaseList));

        internal static void Create(object binding, int envelopId, LoadEnvelopType envelopType, IEnumerable<EditorLoadCombination> loadCombinations) =>
            Create(binding, envelopId, envelopType, SelectCombinationIds(loadCombinations), nameof(loadCombinations));

        private static void Create(object binding, int envelopId, LoadEnvelopType envelopType, IEnumerable<int> source, string parameterName)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(envelopId);
            if (!Enum.IsDefined(envelopType))
                throw new ArgumentOutOfRangeException(nameof(envelopType));

            int[] ids = LoadCaseMetadataReader.CaptureIds(source, parameterName).ToArray();
            object reply = ((dynamic)binding).CreateLoadEnvelop(envelopId, (int)envelopType, ids);
            bool accepted = reply is bool flag ? flag : NativeValues.ReadInt32(reply, "CreateLoadEnvelop status") is 1 or -1;
            if (!accepted)
                throw new InvalidOperationException("OpenSTAAD did not confirm envelope creation. Inspect the model before retrying.");
        }

        private static IEnumerable<int> SelectCombinationIds(IEnumerable<EditorLoadCombination> loadCombinations)
        {
            ArgumentNullException.ThrowIfNull(loadCombinations);
            int count = 0;
            foreach (EditorLoadCombination combination in loadCombinations)
            {
                if (++count > LoadCaseMetadataReader.MaximumCases)
                    throw new ArgumentException("At most 100,000 combination records may be requested.", nameof(loadCombinations));
                if (EditorLoadCombination.IsValid(combination))
                    yield return combination.Id;
            }
        }
    }
}
