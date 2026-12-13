using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Entities
{
    /// <summary>Represents an assigned uniform moment over all or part of an analytical member.</summary>
    /// <remarks>Queries retain the direction, signed moment-per-length intensity and distances in OpenSTAAD's read-back units.</remarks>
    public sealed class MemberUniformMoment : MemberLoad
    {
        /// <summary>Creates a detached definition with zero-valued fields and no associated load case.</summary>
        public MemberUniformMoment() { }

        /// <summary>Creates a detached uniform moment definition.</summary>
        /// <param name="direction">Local, global or projected moment direction.</param>
        /// <param name="magnitude">Signed moment per unit length.</param>
        /// <param name="sPosition">Distance from the member's starting end to the start of the distribution.</param>
        /// <param name="ePosition">Distance from the member's starting end to the end of the distribution.</param>
        /// <param name="eccentricity">Signed perpendicular offset from the shear center to the loading plane.</param>
        public MemberUniformMoment(LoadDirection direction, double magnitude, double sPosition, double ePosition, double eccentricity)
        {
            Direction = direction;
            Magnitude = magnitude;
            SPosition = sPosition;
            EPosition = ePosition;
            Eccentricity = eccentricity;
        }

        /// <summary>Gets or sets the signed uniform moment intensity, in moment-per-length units.</summary>
        public double Magnitude { get; set; }

        /// <summary>Gets or sets the distance along the member to the start of the distribution, in length units.</summary>
        public double SPosition { get; set; }

        /// <summary>Gets or sets the distance along the member to the end of the distribution, in length units.</summary>
        /// <remarks>Queries preserve a reported zero that denotes the member end.</remarks>
        public double EPosition { get; set; }

        /// <summary>Gets or sets the signed perpendicular shear-center offset to the loading plane, in length units.</summary>
        public double Eccentricity { get; set; }
    }
}
