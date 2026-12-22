using System;
using System.Collections.Generic;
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
                    if (pressures.Count == LoadAssignmentBuffers.MaximumCount)
                        throw new ArgumentException("Supply at most 100,000 wind intensity pairs.", nameof(intensities));

                    double pressure = pressureValues.Current;
                    double elevation = heightValues.Current;
                    if (!double.IsFinite(pressure))
                        throw new ArgumentOutOfRangeException(nameof(intensities), "Every wind pressure must be finite.");
                    if (!double.IsFinite(elevation) || elevation < 0)
                        throw new ArgumentOutOfRangeException(nameof(heights), "Every height must be finite and nonnegative.");

                    pressures.Add(pressure);
                    elevations.Add(elevation);
                }

                if (heightValues.MoveNext())
                    throw new ArgumentException("Pressure and height sequences must contain the same number of entries.", nameof(heights));
                if (pressures.Count == 0)
                    throw new ArgumentException("Supply at least one pressure and height pair.", nameof(intensities));
            }

            object status = ((dynamic)binding).AddWindIntensity(typeNo, pressures.ToArray(), elevations.ToArray());
            return NativeValues.ReadInt32(status, "AddWindIntensity status");
        }
    }
}
