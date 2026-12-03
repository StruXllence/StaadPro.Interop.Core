using System;
using System.Globalization;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Support
{
    /// <summary>Formats STAAD input commands for guided supports.</summary>
    public static class GuidedSupportCommands
    {
        /// <summary>Formats the support line for a pin free to slide along one global axis.</summary>
        /// <param name="nodeId">The positive STAAD node number receiving the support.</param>
        /// <param name="slidingAxis">The global axis along which translation is free.</param>
        /// <returns>One culture-invariant FIXED BUT support line for use below a SUPPORTS header, without a newline.</returns>
        /// <remarks>
        /// The two transverse translations are fixed and all three rotations are released.
        /// The line represents a frictionless guide with no stops or springs. Review model stability before analysis.
        /// Formatting uses only the supplied values and never accesses or modifies a live model or file.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive or the axis is undefined.</exception>
        /// <example><code>
        /// var line = StaadPro.Interop.Core.Models.Support.GuidedSupportCommands.FormatGuidedPin(17, StaadPro.Interop.Core.Enums.GlobalAxis.X);
        /// Console.WriteLine(line);
        /// </code></example>
        public static string FormatGuidedPin(int nodeId, GlobalAxis slidingAxis)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId);
            string release = slidingAxis switch
            {
                GlobalAxis.X => "FX",
                GlobalAxis.Y => "FY",
                GlobalAxis.Z => "FZ",
                _ => throw new ArgumentOutOfRangeException(nameof(slidingAxis))
            };

            return string.Create(CultureInfo.InvariantCulture, $"{nodeId} FIXED BUT {release} MX MY MZ");
        }
    }
}
