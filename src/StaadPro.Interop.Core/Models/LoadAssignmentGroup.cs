using System.Collections.Generic;

namespace StaadPro.Interop.Core.Models
{
    /// <summary>Associates one observed load definition with the entities that share it.</summary>
    /// <typeparam name="TLoad">The managed assignment type.</typeparam>
    /// <typeparam name="TEntity">The managed node or member type.</typeparam>
    public sealed class LoadAssignmentGroup<TLoad, TEntity>
    {
        internal LoadAssignmentGroup(TLoad load, IReadOnlyList<TEntity> entities)
        {
            Load = load;
            Entities = entities;
        }

        /// <summary>Gets the observed load record from one of the grouped entities.</summary>
        /// <remarks>The record is also present in the populated managed entity. Editing it does not apply the change to STAAD or to other entities in the group.</remarks>
        public TLoad Load { get; }

        /// <summary>Gets a read-only list of supplied entity references with one entry per entity number.</summary>
        /// <remarks>Repeated equal assignments on a single entity are represented in additional groups.</remarks>
        public IReadOnlyList<TEntity> Entities { get; }
    }
}
