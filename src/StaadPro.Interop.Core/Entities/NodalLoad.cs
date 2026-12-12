using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Entities
{
    /// <summary>Contains the six global components of one assigned nodal load in the requested case.</summary>
    /// <remarks>Values are copied from the native arrays in the server's read-back units. Each record owns its editable force and moment components.</remarks>
    public sealed class NodalLoad
    {
        internal NodalLoad(ILoadCase loadCase, Forces forces)
        {
            LoadCase = loadCase;
            Forces = forces;
        }

        /// <summary>Gets the caller's load-case object used to retrieve the assignment.</summary>
        public ILoadCase LoadCase { get; }

        /// <summary>Gets the detached global force and moment components. Changes to this object are managed edits.</summary>
        public Forces Forces { get; }
    }
}
