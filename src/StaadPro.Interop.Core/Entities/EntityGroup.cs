using System.Collections.Generic;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Entities
{
    /// <summary>Describes a named group of nodes, beam members or plates in the active analytical model.</summary>
    /// <remarks>Populate the name, family and member numbers before calling Geometry.CreateGroupFrom. The adapter captures them before native dispatch.</remarks>
    public sealed class EntityGroup
    {
        /// <summary>The maximum length of a supplied group name.</summary>
        public const int MaximumNameLength = 24;

        /// <summary>Creates an empty editable group definition.</summary>
        public EntityGroup() { }

        /// <summary>Gets or sets the group name. Supply a nonempty name of up to 24 characters without spaces or control characters.</summary>
        public string GroupName { get; set; }

        /// <summary>Gets or sets the family of every entity in the group.</summary>
        public EntityType EntityType { get; set; }

        /// <summary>Gets or sets the set of existing positive analytical entity IDs.</summary>
        public HashSet<int> Entities { get; set; } = new();
    }
}
