using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadListCreation
    {
        internal static object Create(object binding, LoadListType loadListType, IEnumerable<int> loadCaseIds)
        {
            if (!Enum.IsDefined(loadListType))
                throw new ArgumentOutOfRangeException(nameof(loadListType));

            int[] ids = LoadCaseMetadataReader.CaptureIds(loadCaseIds, nameof(loadCaseIds)).ToArray();
            object reply = ((dynamic)binding).CreateLoadList((int)loadListType, ids);
            int status = NativeValues.ReadInt32(reply, "CreateLoadList status");
            if (status != 0)
                throw new InvalidOperationException($"OpenSTAAD CreateLoadList returned status {status}. Inspect the model before retrying.");

            return reply;
        }
    }
}
