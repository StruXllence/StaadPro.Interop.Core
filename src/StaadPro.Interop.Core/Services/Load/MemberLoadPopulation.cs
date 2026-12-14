using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class MemberLoadPopulation
    {
        internal static void Append<T>(object binding, IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases,
            Func<object, ILoadCase, int, List<T>> read) where T : MemberLoad
        {
            ArgumentNullException.ThrowIfNull(forBeams);
            ArgumentNullException.ThrowIfNull(fromLoadCases);
            var beams = CaptureBeams(forBeams);
            var cases = CaptureCases(fromLoadCases);
            if (beams.Count == 0 || cases.Count == 0)
                return;

            var additions = new Dictionary<Beam, List<MemberLoad>>(ReferenceEqualityComparer.Instance);
            foreach (var (source, lookup) in cases)
            {
                foreach (var (beam, id) in beams)
                {
                    List<T> assignments = read(binding, lookup, id);
                    if (assignments.Count == 0)
                        continue;

                    if (!additions.TryGetValue(beam, out var pending))
                    {
                        pending = [];
                        additions.Add(beam, pending);
                    }
                    foreach (T assignment in assignments)
                    {
                        assignment.LoadCase = source;
                        pending.Add(assignment);
                    }
                }
            }

            foreach (var (beam, id) in beams)
            {
                if (beam.Id != id)
                    throw new InvalidOperationException("A selected member ID changed during load population.");
            }
            foreach (var (source, lookup) in cases)
            {
                if (source.Id != lookup.Id || source.CaseType != lookup.CaseType)
                    throw new InvalidOperationException("A selected load case ID or family changed during load population.");
            }

            // Reserve capacity across the batch before changing any list contents.
            foreach (var (beam, pending) in additions)
                beam.MemberLoadItems.EnsureCapacity(checked(beam.MemberLoadItems.Count + pending.Count));
            foreach (var (beam, pending) in additions)
                beam.MemberLoadItems.AddRange(pending);
        }

        private static List<(Beam Beam, int Id)> CaptureBeams(IEnumerable<Beam> forBeams)
        {
            var beams = new List<(Beam, int)>();
            foreach (Beam beam in forBeams)
            {
                if (beam is null)
                    throw new ArgumentException("The member sequence contains a null entry.", nameof(forBeams));
                int id = beam.Id;
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(forBeams));
                beams.Add((beam, id));
            }
            return beams;
        }

        internal static List<(ILoadCase Source, LoadCase Lookup)> CaptureCases(IEnumerable<ILoadCase> fromLoadCases)
        {
            var cases = new List<(ILoadCase, LoadCase)>();
            foreach (ILoadCase loadCase in fromLoadCases)
            {
                if (loadCase is null)
                    throw new ArgumentException("The load case sequence contains a null entry.", nameof(fromLoadCases));
                int id = loadCase.Id;
                LoadCaseType family = loadCase.CaseType;
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(fromLoadCases));
                if (family is not (LoadCaseType.PrimaryLoad or LoadCaseType.ReferenceLoad))
                    throw new NotSupportedException("Select primary or reference load cases.");
                // Use captured identity for native dispatch and retain the caller's object in the appended assignments.
                cases.Add((loadCase, new LoadCase(id, null, family)));
            }
            return cases;
        }
    }
}
