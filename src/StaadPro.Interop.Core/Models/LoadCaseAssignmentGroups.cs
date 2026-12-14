using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;

namespace StaadPro.Interop.Core.Models
{
    /// <summary>Contains the assignment groups observed for one load case.</summary>
    /// <typeparam name="TLoad">The managed assignment type.</typeparam>
    /// <typeparam name="TEntity">The managed node or member type.</typeparam>
    public sealed class LoadCaseAssignmentGroups<TLoad, TEntity>
    {
        internal LoadCaseAssignmentGroups(ILoadCase loadCase, IReadOnlyList<LoadAssignmentGroup<TLoad, TEntity>> groups)
        {
            LoadCase = loadCase;
            Groups = groups;
        }

        /// <summary>Gets the first supplied case object represented by these groups.</summary>
        /// <remarks>Load case number and family delimit the grouping. Primary and reference cases with the same number have separate groups.</remarks>
        public ILoadCase LoadCase { get; }

        /// <summary>Gets the materialized groups in first-observed definition order.</summary>
        public IReadOnlyList<LoadAssignmentGroup<TLoad, TEntity>> Groups { get; }
    }
}
