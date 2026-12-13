using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Entities
{
    /// <summary>Represents an assigned linear or triangular force distribution along an analytical member.</summary>
    /// <remarks>Query values use the signed intensities and force-per-length units returned by OpenSTAAD.</remarks>
    public sealed class MemberLinearVaryingLoad : MemberLoad
    {
        /// <summary>Creates a detached definition with zero-valued fields and no associated load case.</summary>
        public MemberLinearVaryingLoad() { }

        /// <summary>Creates a detached definition with intensities at the start, middle and end of the member.</summary>
        /// <param name="direction">Direction in which the distributed force acts.</param>
        /// <param name="wStart">Signed force per length at the member start.</param>
        /// <param name="wMiddle">Signed force per length at midspan for a triangular distribution.</param>
        /// <param name="wEnd">Signed force per length at the member end.</param>
        public MemberLinearVaryingLoad(LoadDirection direction, double wStart, double wMiddle, double wEnd)
        {
            Direction = direction;
            WStart = wStart;
            WMiddle = wMiddle;
            WEnd = wEnd;
        }

        /// <summary>Gets or sets the signed intensity at the member start, in force-per-length units.</summary>
        public double WStart { get; set; }

        /// <summary>Gets or sets the signed intensity at midspan for triangular loading, in force-per-length units.</summary>
        /// <remarks>Queries retain the value in the native midspan field, including zero.</remarks>
        public double WMiddle { get; set; }

        /// <summary>Gets or sets the signed intensity at the member end, in force-per-length units.</summary>
        public double WEnd { get; set; }
    }
}
