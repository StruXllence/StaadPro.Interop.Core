using System.ComponentModel;

namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Specifies the member profile shape for open signs and lattice frameworks in ASCE 7 wind load definitions.</summary>
    public enum OpenSignOrientationType
    {
        /// <summary>Flat-sided structural members (angles, channels, tees, etc.).</summary>
        [Description("Flat Members")]
        Flat = 0,

        /// <summary>Rounded structural members (pipes, tubes, rods).</summary>
        [Description("Rounded Members")]
        Rounded = 1
    }
}
