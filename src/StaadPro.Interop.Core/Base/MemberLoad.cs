using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Base
{
    /// <summary>Holds the direction and case of a managed member load assignment.</summary>
    /// <remarks>Editing an assignment record changes its managed values only.</remarks>
    public abstract class MemberLoad
    {
        /// <summary>Gets or sets the direction of the force or the axis of the moment.</summary>
        public LoadDirection Direction { get; set; }

        /// <summary>Gets or sets the associated load case.</summary>
        /// <value>A query assigns the original supplied case object. A manually constructed record starts without a case.</value>
        public ILoadCase LoadCase { get; set; }
    }
}
