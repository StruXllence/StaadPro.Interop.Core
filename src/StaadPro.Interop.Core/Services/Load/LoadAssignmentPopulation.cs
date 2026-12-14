using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class LoadAssignmentPopulation
    {
        internal static IEnumerable<Beam> PopulateMembers(object binding, IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases)
        {
            var batch = Read(binding, forBeams, fromLoadCases, nameof(forBeams), ReadMemberAssignments);
            batch.Replace(static beam => beam.MemberLoadItems);
            return batch.Selection;
        }

        internal static IEnumerable<Node> PopulateNodes(object binding, IEnumerable<Node> forNodes, IEnumerable<ILoadCase> fromLoadCases)
        {
            var batch = Read(binding, forNodes, fromLoadCases, nameof(forNodes), ReadNodalAssignments);
            batch.Replace(static node => node.NodalLoadItems);
            return batch.Selection;
        }

        internal static IReadOnlyList<LoadCaseAssignmentGroups<MemberLoad, Beam>> GroupMembers(
            object binding, IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases)
        {
            var batch = Read(binding, forBeams, fromLoadCases, nameof(forBeams), ReadMemberAssignments);
            var groups = Group(batch, static load => load.LoadCase, MemberDefinition);
            batch.Replace(static beam => beam.MemberLoadItems);
            return groups;
        }

        internal static IReadOnlyList<LoadCaseAssignmentGroups<NodalLoad, Node>> GroupNodes(
            object binding, IEnumerable<Node> forNodes, IEnumerable<ILoadCase> fromLoadCases)
        {
            var batch = Read(binding, forNodes, fromLoadCases, nameof(forNodes), ReadNodalAssignments);
            var groups = Group(batch, static load => load.LoadCase, NodalDefinition);
            batch.Replace(static node => node.NodalLoadItems);
            return groups;
        }

        private static readonly Func<object, ILoadCase, int, IEnumerable<MemberLoad>>[] MemberReaders =
        [
            ConcentratedMemberLoadReader.ReadForces,
            ConcentratedMemberLoadReader.ReadMoments,
            DistributedMemberLoadReader.ReadUniformForces,
            DistributedMemberLoadReader.ReadUniformMoments,
            DistributedMemberLoadReader.ReadLinearVarying,
            DistributedMemberLoadReader.ReadTrapezoidal
        ];

        private static IEnumerable<MemberLoad> ReadMemberAssignments(object binding, ILoadCase source, LoadCase lookup, int id)
        {
            foreach (var reader in MemberReaders)
                foreach (MemberLoad item in reader(binding, lookup, id))
                {
                    item.LoadCase = source;
                    yield return item;
                }
        }

        private static IEnumerable<NodalLoad> ReadNodalAssignments(object binding, ILoadCase source, LoadCase lookup, int id) =>
            NodalLoadReader.Read(binding, lookup, id, source);

        private static Batch<TEntity, TLoad> Read<TEntity, TLoad>(
            object binding, IEnumerable<TEntity> entities, IEnumerable<ILoadCase> fromLoadCases, string parameter,
            Func<object, ILoadCase, LoadCase, int, IEnumerable<TLoad>> read)
            where TEntity : class, IEntity
        {
            ArgumentNullException.ThrowIfNull(entities, parameter);
            ArgumentNullException.ThrowIfNull(fromLoadCases);

            var captured = new List<(TEntity Entity, int Id)>();
            var staged = new Dictionary<TEntity, List<TLoad>>(ReferenceEqualityComparer.Instance);
            foreach (TEntity entity in entities)
            {
                if (entity is null)
                    throw new ArgumentException("The entity sequence contains a null entry.", parameter);
                int id = entity.Id;
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, parameter);
                captured.Add((entity, id));
                staged.TryAdd(entity, []);
            }

            var cases = MemberLoadPopulation.CaptureCases(fromLoadCases);
            ValidateSelection();
            foreach (var (source, lookup) in cases)
                foreach (var (entity, id) in captured)
                    staged[entity].AddRange(read(binding, source, lookup, id));

            ValidateSelection();
            return new Batch<TEntity, TLoad>(captured, staged);

            void ValidateSelection()
            {
                foreach (var (entity, id) in captured)
                    if (entity.Id != id)
                        throw new InvalidOperationException("A selected entity ID changed during load population.");

                foreach (var (source, lookup) in cases)
                    if (source.Id != lookup.Id || source.CaseType != lookup.CaseType)
                        throw new InvalidOperationException("A selected load case ID or family changed during load population.");
            }
        }

        private static IReadOnlyList<LoadCaseAssignmentGroups<TLoad, TEntity>> Group<TEntity, TLoad>(
            Batch<TEntity, TLoad> batch, Func<TLoad, ILoadCase> loadCase, Func<TLoad, DefinitionKey> key)
            where TEntity : class
        {
            var assignments = batch.DistinctEntities.SelectMany(
                row => batch.Assignments[row.Entity].Select(item => (row.Entity, row.Id, Item: item, Case: loadCase(item))));
            var result = new List<LoadCaseAssignmentGroups<TLoad, TEntity>>();
            foreach (var byCase in assignments.GroupBy(row => (row.Case.CaseType, row.Case.Id)))
            {
                var groups = new List<LoadAssignmentGroup<TLoad, TEntity>>();
                foreach (var byDefinition in byCase.GroupBy(row => key(row.Item)))
                {
                    var buckets = new List<(TLoad Load, List<TEntity> Entities)>();
                    foreach (var byEntity in byDefinition.GroupBy(row => row.Id))
                    {
                        int index = 0;
                        foreach (var occurrence in byEntity)
                        {
                            if (index == buckets.Count)
                                buckets.Add((occurrence.Item, []));
                            buckets[index++].Entities.Add(occurrence.Entity);
                        }
                    }

                    foreach (var (load, entities) in buckets)
                        groups.Add(new LoadAssignmentGroup<TLoad, TEntity>(load, entities.AsReadOnly()));
                }
                result.Add(new LoadCaseAssignmentGroups<TLoad, TEntity>(byCase.First().Case, groups.AsReadOnly()));
            }
            return result.AsReadOnly();
        }

        private static DefinitionKey MemberDefinition(MemberLoad load) => load switch
        {
            MemberConcentratedLoad x => new(1, x.Direction, x.Magnitude, x.Position, x.Eccentricity),
            MemberConcentratedMoment x => new(2, x.Direction, x.Magnitude, x.Position, x.Eccentricity),
            MemberUniformlyDistributedLoad x => new(3, x.Direction, x.Magnitude, x.SPosition, x.EPosition, x.Eccentricity),
            MemberUniformMoment x => new(4, x.Direction, x.Magnitude, x.SPosition, x.EPosition, x.Eccentricity),
            MemberLinearVaryingLoad x => new(5, x.Direction, x.WStart, x.WMiddle, x.WEnd),
            MemberTrapezoidalLoad x => new(6, x.Direction, x.WStart, x.WEnd, x.SPosition, x.EPosition),
            _ => throw new InvalidOperationException("The assignment has an unsupported member load definition.")
        };

        private static DefinitionKey NodalDefinition(NodalLoad load)
        {
            Forces values = load.Forces;
            return new DefinitionKey(0, default, values.Fx, values.Fy, values.Fz, values.Mx, values.My, values.Mz);
        }

        private readonly record struct DefinitionKey(int Kind, LoadDirection Direction, double First, double Second,
            double Third, double Fourth = 0, double Fifth = 0, double Sixth = 0);

        private sealed class Batch<TEntity, TLoad> where TEntity : class
        {
            internal Batch(List<(TEntity Entity, int Id)> captured, Dictionary<TEntity, List<TLoad>> assignments)
            {
                DistinctEntities = captured.DistinctBy(row => row.Entity, ReferenceEqualityComparer.Instance).ToArray();
                Selection = Array.AsReadOnly(captured.Select(row => row.Entity).ToArray());
                Assignments = assignments;
            }

            internal (TEntity Entity, int Id)[] DistinctEntities { get; }
            internal IReadOnlyList<TEntity> Selection { get; }
            internal Dictionary<TEntity, List<TLoad>> Assignments { get; }

            internal void Replace(Func<TEntity, List<TLoad>> list)
            {
                foreach (var (entity, _) in DistinctEntities)
                    list(entity).EnsureCapacity(Assignments[entity].Count);

                foreach (var (entity, _) in DistinctEntities)
                {
                    List<TLoad> destination = list(entity);
                    destination.Clear();
                    destination.AddRange(Assignments[entity]);
                }
            }
        }
    }
}
