namespace StaadPro.Interop.Core.Models
{
    /// <summary>One node's global X and Z forces from a torque distribution.</summary>
    public sealed class TorqueNodalForce
    {
        internal TorqueNodalForce(int nodeId, double fx, double fz)
        {
            NodeId = nodeId;
            Fx = fx;
            Fz = fz;
        }

        /// <summary>Gets the positive analytical node ID.</summary>
        public int NodeId { get; }

        /// <summary>Gets the signed force along global X in the force unit implied by the supplied torque and model length units.</summary>
        public double Fx { get; }

        /// <summary>Gets the signed force along global Z in the force unit implied by the supplied torque and model length units.</summary>
        public double Fz { get; }
    }
}
