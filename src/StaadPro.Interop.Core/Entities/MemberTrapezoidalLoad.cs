using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Entities
{
    /// <summary>Represents an assigned trapezoidal force distribution over all or part of an analytical member.</summary>
    /// <remarks>Queries retain the signed intensities and along-member distances in the units returned by OpenSTAAD.</remarks>
    public sealed class MemberTrapezoidalLoad : MemberLoad
    {
        /// <summary>Creates a detached definition with zero-valued fields and no associated load case.</summary>
        public MemberTrapezoidalLoad() { }

        /// <summary>Creates a detached trapezoidal load definition.</summary>
        /// <param name="direction">Local, global or projected force direction.</param>
        /// <param name="wStart">Signed force per length at the start of loading.</param>
        /// <param name="wEnd">Signed force per length at the end of loading.</param>
        /// <param name="sPosition">Distance along the member from its starting end to the start of loading.</param>
        /// <param name="ePosition">Distance along the member from its starting end to the end of loading.</param>
        public MemberTrapezoidalLoad(LoadDirection direction, double wStart, double wEnd, double sPosition, double ePosition)
        {
            Direction = direction;
            WStart = wStart;
            WEnd = wEnd;
            SPosition = sPosition;
            EPosition = ePosition;
        }

        /// <summary>Gets or sets the signed intensity at the start of loading, in force-per-length units.</summary>
        public double WStart { get; set; }

        /// <summary>Gets or sets the signed intensity at the end of loading, in force-per-length units.</summary>
        public double WEnd { get; set; }

        /// <summary>Gets or sets the distance to the start of loading measured along the member, in length units.</summary>
        public double SPosition { get; set; }

        /// <summary>Gets or sets the distance to the end of loading measured along the member, in length units.</summary>
        /// <remarks>When OpenSTAAD reports zero distances for a full-span assignment, queries retain those zero values.</remarks>
        public double EPosition { get; set; }
    }
}
