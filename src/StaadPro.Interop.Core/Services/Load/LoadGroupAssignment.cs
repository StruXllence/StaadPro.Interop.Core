using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadGroupAssignment
    {
        private sealed record CaseAssignments<T>(int Id, LoadCaseType Family, List<T> Assignments);

        internal static void Add<TLoad, TEntity, TAssignment>(object binding,
            IEnumerable<LoadCaseAssignmentGroups<TLoad, TEntity>> grouped, string entityName,
            Func<TLoad, int[], TAssignment> prepare, Action<object, int, TAssignment> write)
            where TLoad : class where TEntity : class, IEntity
        {
            ArgumentNullException.ThrowIfNull(grouped);
            var cases = new List<CaseAssignments<TAssignment>>();
            int caseCount = 0;
            int groupCount = 0;
            int entityCount = 0;
            foreach (var entry in grouped)
            {
                if (++caseCount > LoadAssignmentBuffers.MaximumCount)
                    throw new ArgumentException("The case selection exceeds the supported size.", nameof(grouped));
                if (entry is null)
                    throw new ArgumentException("The case selection contains a null entry.", nameof(grouped));
                if (entry.Groups.Count == 0)
                    continue;

                var (id, family) = LoadCaseActivation.Capture(entry.LoadCase);
                var assignments = new List<TAssignment>();
                foreach (var group in entry.Groups)
                {
                    if (++groupCount > LoadAssignmentBuffers.MaximumCount)
                        throw new ArgumentException("The group selection exceeds the supported size.", nameof(grouped));
                    if (group?.Load is null)
                        throw new ArgumentException("Supply a definition for each group.", nameof(grouped));
                    int[] ids = LoadAssignmentBuffers.CaptureSelection(group.Entities, nameof(grouped), entityName, ref entityCount);
                    assignments.Add(prepare(group.Load, ids));
                }
                cases.Add(new CaseAssignments<TAssignment>(id, family, assignments));
            }

            var inventories = new Dictionary<LoadCaseType, HashSet<int>>();
            foreach (CaseAssignments<TAssignment> entry in cases)
            {
                if (!inventories.TryGetValue(entry.Family, out HashSet<int> available))
                {
                    available = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, entry.Family));
                    inventories.Add(entry.Family, available);
                }
                if (!available.Contains(entry.Id))
                    throw new InvalidOperationException($"OpenSTAAD has no {entry.Family} case {entry.Id}.");
            }

            foreach (CaseAssignments<TAssignment> entry in cases)
            {
                LoadCaseActivation.ActivateInventoriedCase(binding, entry.Id, entry.Family);
                foreach (TAssignment assignment in entry.Assignments)
                    write(binding, entry.Id, assignment);
            }
        }
    }
}
