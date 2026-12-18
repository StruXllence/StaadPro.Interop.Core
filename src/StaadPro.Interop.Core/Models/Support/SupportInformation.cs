using System;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Support
{
    /// <summary>Holds the observed support type and six restraint values for one analytical node.</summary>
    /// <remarks>The snapshot retains the supplied axes and values. Before converting it to global restraints, verify the axes, units and absence of directional spring overlays.</remarks>
    public sealed class SupportInformation
    {
        /// <summary>Stores a supplied support observation for later use.</summary>
        /// <param name="nodeId">Positive analytical node number.</param>
        /// <param name="type">Observed support type.</param>
        /// <param name="fx">X translation restraint.</param>
        /// <param name="fy">Y translation restraint.</param>
        /// <param name="fz">Z translation restraint.</param>
        /// <param name="mx">X rotation restraint.</param>
        /// <param name="my">Y rotation restraint.</param>
        /// <param name="mz">Z rotation restraint.</param>
        /// <exception cref="ArgumentOutOfRangeException">The node number is nonpositive.</exception>
        public SupportInformation(int nodeId, SupportType type, SupportDof fx, SupportDof fy, SupportDof fz,
            SupportDof mx, SupportDof my, SupportDof mz)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId);
            NodeId = nodeId;
            Type = type;
            Fx = fx;
            Fy = fy;
            Fz = fz;
            Mx = mx;
            My = my;
            Mz = mz;
        }

        /// <summary>Gets the positive analytical node number.</summary>
        public int NodeId { get; }

        /// <summary>Gets the observed support type.</summary>
        public SupportType Type { get; }

        /// <summary>Gets the observed X translation restraint.</summary>
        public SupportDof Fx { get; }

        /// <summary>Gets the observed Y translation restraint.</summary>
        public SupportDof Fy { get; }

        /// <summary>Gets the observed Z translation restraint.</summary>
        public SupportDof Fz { get; }

        /// <summary>Gets the observed X rotation restraint.</summary>
        public SupportDof Mx { get; }

        /// <summary>Gets the observed Y rotation restraint.</summary>
        public SupportDof My { get; }

        /// <summary>Gets the observed Z rotation restraint.</summary>
        public SupportDof Mz { get; }
    }
}
