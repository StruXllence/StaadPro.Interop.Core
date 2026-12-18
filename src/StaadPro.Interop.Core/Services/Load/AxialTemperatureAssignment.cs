using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class AxialTemperatureAssignment
    {
        internal static void Add(object binding, int loadCaseId, LoadCaseType family, IEnumerable<int> entities,
            double axialThermalGradient)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(loadCaseId);
            if (!double.IsFinite(axialThermalGradient))
                throw new ArgumentOutOfRangeException(nameof(axialThermalGradient), "The temperature change must be finite.");

            int[] ids = LoadCaseMetadataReader.CaptureIds(entities, nameof(entities)).ToArray();
            if (ids.Length == 0)
                return;

            LoadCaseActivation.Activate(binding, loadCaseId, family);
            object reply = ((dynamic)binding).AddTemperatureLoad(ids, axialThermalGradient, 0d, 0d);
            int status = NativeValues.ReadInt32(reply, "AddTemperatureLoad status");
            if (status != 0)
                throw new InvalidOperationException($"OpenSTAAD returned temperature load status {status}. Inspect the model before retrying.");

            LoadCaseActivation.RequireActiveCase(binding, loadCaseId, "temperature load assignment");
        }
    }
}
