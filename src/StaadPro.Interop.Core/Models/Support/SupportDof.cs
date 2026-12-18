using StaadPro.Interop.Core.Enums.Support;

namespace StaadPro.Interop.Core.Models.Support
{
    /// <summary>Stores an observed support degree and its recorded spring stiffness.</summary>
    public readonly struct SupportDof
    {
        /// <summary>Creates an immutable snapshot of one observed degree.</summary>
        /// <param name="state">The observed native state.</param>
        /// <param name="springStiffness">The observed stiffness in the model's units for this degree.</param>
        /// <remarks>Retains the supplied values for a later conversion. A default value represents a fixed degree with zero stiffness.</remarks>
        public SupportDof(SupportDofState state, double springStiffness)
        {
            State = state;
            SpringStiffness = springStiffness;
        }

        /// <summary>Gets the observed restraint state.</summary>
        public SupportDofState State { get; }

        /// <summary>Gets the observed stiffness in force per length or moment per angle, according to the degree.</summary>
        public double SpringStiffness { get; }
    }
}
