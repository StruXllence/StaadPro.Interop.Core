using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;

namespace StaadPro.Interop.Core.Models
{
    /// <summary>Contains the detached triangular mesh generated for a simple polygon.</summary>
    /// <remarks>The generator allocates fresh lists. The lists and their entities are mutable.</remarks>
    public class PolygonMeshResult
    {
        /// <summary>Gets or sets the original boundary nodes in the caller's order. The generator preserves their identities, IDs and coordinates.</summary>
        public List<Node> BoundaryNodes { get; set; } = new List<Node>();

        /// <summary>Gets or sets the nodes inserted during refinement, including vertices added along original boundary segments.</summary>
        public List<Node> InteriorNodes { get; set; } = new List<Node>();

        /// <summary>Gets or sets the triangular plates with corner order matching the supplied boundary winding.</summary>
        public List<Plate> Plates { get; set; } = new List<Plate>();

        /// <summary>Gets or sets the smallest measured interior angle of the generated plates, in degrees.</summary>
        public double AchievedMinimumAngleDegrees { get; set; }

        /// <summary>Gets or sets whether the generated mesh meets the minimum angle and any enabled maximum edge-length target.</summary>
        /// <remarks>A false value indicates that the insertion budget or numerical progress limited the achieved quality.</remarks>
        public bool ReachedTargetQuality { get; set; }
    }
}
