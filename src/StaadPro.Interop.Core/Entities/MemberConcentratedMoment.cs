using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Entities
{
    /// <summary>Represents an assigned concentrated moment at a position along an analytical member.</summary>
    /// <remarks>Queries retain the signed magnitude, location and offset in the units returned by OpenSTAAD.</remarks>
    public sealed class MemberConcentratedMoment : MemberLoad
    {
        /// <summary>Creates a detached definition with zero-valued fields and no associated load case.</summary>
        public MemberConcentratedMoment() { }

        /// <summary>Creates a detached concentrated moment definition.</summary>
        /// <param name="direction">Direction of the moment axis.</param>
        /// <param name="magnitude">Signed moment magnitude.</param>
        /// <param name="position">Distance along the member from its starting end to the moment.</param>
        /// <param name="eccentricity">Signed perpendicular offset from the shear center to the loading plane. Defaults to zero.</param>
        public MemberConcentratedMoment(LoadDirection direction, double magnitude, double position, double eccentricity = 0.0)
        {
            Direction = direction;
            Magnitude = magnitude;
            Position = position;
            Eccentricity = eccentricity;
        }

        /// <summary>Gets or sets the signed concentrated moment magnitude in force-times-length units.</summary>
        public double Magnitude { get; set; }

        /// <summary>Gets or sets the distance along the member from its starting end, in length units.</summary>
        public double Position { get; set; }

        /// <summary>Gets or sets the signed perpendicular offset from the shear center to the loading plane in length units.</summary>
        public double Eccentricity { get; set; }
    }
}
