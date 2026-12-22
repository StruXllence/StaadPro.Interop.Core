using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Models.Loads.Wind;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class WindIntensityAssignment
    {
        internal static int Add(object binding, int typeNo, IEnumerable<double> intensities, IEnumerable<double> heights)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(typeNo);
            ArgumentNullException.ThrowIfNull(intensities);
            ArgumentNullException.ThrowIfNull(heights);

            var pressures = new List<double>();
            var elevations = new List<double>();
            using (var pressureValues = intensities.GetEnumerator())
            using (var heightValues = heights.GetEnumerator())
            {
                while (pressureValues.MoveNext())
                {
                    if (!heightValues.MoveNext())
                        throw new ArgumentException("Pressure and height sequences must contain the same number of entries.", nameof(heights));
                    AddPair(pressures, elevations, pressureValues.Current, heightValues.Current, nameof(intensities), nameof(heights));
                }

                if (heightValues.MoveNext())
                    throw new ArgumentException("Pressure and height sequences must contain the same number of entries.", nameof(heights));
            }

            return Write(binding, typeNo, pressures, elevations, nameof(intensities));
        }

        internal static int Add(object binding, int typeNo, IEnumerable<WindIntensityPair> pairs)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(typeNo);
            ArgumentNullException.ThrowIfNull(pairs);

            var pressures = new List<double>();
            var elevations = new List<double>();
            foreach (WindIntensityPair pair in pairs)
                AddPair(pressures, elevations, pair.Intensity, pair.Height, nameof(pairs), nameof(pairs));

            return Write(binding, typeNo, pressures, elevations, nameof(pairs));
        }

        private static void AddPair(List<double> pressures, List<double> elevations, double pressure, double height,
            string pressureParameter, string heightParameter)
        {
            if (pressures.Count == LoadAssignmentBuffers.MaximumCount)
                throw new ArgumentException("Supply at most 100,000 wind intensity pairs.", pressureParameter);
            if (!double.IsFinite(pressure))
                throw new ArgumentOutOfRangeException(pressureParameter, "Every wind pressure must be finite.");
            if (!double.IsFinite(height) || height < 0)
                throw new ArgumentOutOfRangeException(heightParameter, "Every height must be finite and nonnegative.");

            pressures.Add(pressure);
            elevations.Add(height);
        }

        private static int Write(object binding, int typeNo, List<double> pressures, List<double> elevations, string parameter)
        {
            if (pressures.Count == 0)
                throw new ArgumentException("Supply at least one pressure and height pair.", parameter);

            object status = ((dynamic)binding).AddWindIntensity(typeNo, pressures.ToArray(), elevations.ToArray());
            return NativeValues.ReadInt32(status, "AddWindIntensity status");
        }
    }
}
