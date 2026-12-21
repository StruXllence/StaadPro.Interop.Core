using System;
using System.Collections.Generic;

namespace StaadPro.Interop.Core.Models.Support
{
    /// <summary>Stores an immutable snapshot of six global release flags and spring stiffnesses.</summary>
    /// <remarks>The order is FX, FY, FZ, MX, MY and MZ. The definition can be used with <see cref="SlotBaseRestraints.FromFixedBut(int, FixedButSupportDefinition)"/> and retains the original model units.</remarks>
    public sealed class FixedButSupportDefinition
    {
        internal FixedButSupportDefinition(bool[] releaseFlags, double[] springStiffnesses)
        {
            ReleaseFlags = Array.AsReadOnly(releaseFlags);
            SpringStiffnesses = Array.AsReadOnly(springStiffnesses);
        }

        /// <summary>Gets the six read-only release flags. True means the degree is free.</summary>
        public IReadOnlyList<bool> ReleaseFlags { get; }

        /// <summary>Gets the six read-only stiffness values. A zero indicates that the degree has no spring.</summary>
        public IReadOnlyList<double> SpringStiffnesses { get; }
    }
}
