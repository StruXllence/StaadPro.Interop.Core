using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;

namespace StaadPro.Interop.Core.Models
{
    /// <summary>Stores members sharing a representative undirected XZ plan angle.</summary>
    public class PhysicalMemberPlanAngleGroup
    {
        /// <summary>Gets or sets the first matching member's plan angle, in degrees from 0 inclusive to 180 exclusive.</summary>
        public double PlanAngleInDegrees { get; set; }

        /// <summary>Gets or sets the editable list of original member references in this group.</summary>
        public List<Member> Members { get; set; } = new List<Member>();
    }
}
