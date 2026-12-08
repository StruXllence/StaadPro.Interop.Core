using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Entities
{
    /// <summary>Describes a named analytical group with a set of hydrated or supplied entity objects.</summary>
    /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type used by Geometry group readers.</typeparam>
    public sealed class EntityGroup<T> where T : IEntity
    {
        /// <summary>Creates an empty editable group with a default entity comparer.</summary>
        public EntityGroup() { }

        /// <summary>Gets or sets the name of the group. Geometry reads preserve the native name.</summary>
        public string GroupName { get; set; }

        /// <summary>Gets or sets the member set. Members may be detached model objects or the caller's supplied objects.</summary>
        public HashSet<T> Entities { get; set; } = new();

        /// <summary>Gets the analytical family represented by the entity type.</summary>
        /// <exception cref="NotSupportedException">The entity type is outside the three analytical families.</exception>
        public EntityType EntityType => Family;

        internal static EntityType Family
        {
            get
            {
                if (typeof(T) == typeof(Node)) return EntityType.Nodes;
                if (typeof(T) == typeof(Beam)) return EntityType.Beams;
                if (typeof(T) == typeof(Plate)) return EntityType.Plates;
                throw new NotSupportedException($"Entity type {typeof(T).Name} is not supported by Geometry group queries.");
            }
        }
    }
}
