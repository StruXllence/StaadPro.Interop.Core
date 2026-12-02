using StaadPro.Interop.Core.Entities;

namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Chooses which supplied physical member nodes participate in connectivity grouping.</summary>
    public enum MemberConnectivityScope
    {
        /// <summary>Only <see cref="Member.StartNode"/> and <see cref="Member.EndNode"/> participate.</summary>
        EndpointsOnly = 0,

        /// <summary>Every entry in the supplied <see cref="Member.Nodes"/> set can participate, including interior nodes.</summary>
        AnyNode = 1
    }

    /// <summary>Chooses whether neighboring plates must share a boundary edge or can meet at a corner.</summary>
    public enum PlateConnectivityScope
    {
        /// <summary>Both plates must have the same two distinct consecutive corner nodes, in either direction.</summary>
        SharedEdge = 0,

        /// <summary>Plates can connect through any one shared corner.</summary>
        AnyCorner = 1
    }
}
