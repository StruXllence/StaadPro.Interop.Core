using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class MemberLoadAssignment
    {
        private delegate object WriteLoad(dynamic load, int[] members, int direction, double[] values);
        private sealed record Assignment(int[] Members, int Direction, double[] Values, WriteLoad Write);
        private sealed record CaseAssignments(int Id, LoadCaseType Family, List<Assignment> Assignments);

        internal static void Add(object binding, ILoadCase lc, Beam beam, MemberLoad ml)
        {
            ArgumentNullException.ThrowIfNull(lc);
            ArgumentNullException.ThrowIfNull(beam);
            ArgumentNullException.ThrowIfNull(ml);
            int memberId = beam.Id;
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(memberId, nameof(beam));
            Assignment assignment = Prepare(ml, [memberId]);
            int caseId = LoadCaseActivation.Activate(binding, lc);
            Write(binding, caseId, assignment);
        }

        internal static void Add(object binding, ILoadCase lc, IEnumerable<Beam> beams, MemberLoad ml)
        {
            var (caseId, family) = LoadCaseActivation.Capture(lc);
            ArgumentNullException.ThrowIfNull(beams);
            ArgumentNullException.ThrowIfNull(ml);
            int memberCount = 0;
            Assignment assignment = Prepare(ml, CaptureMembers(beams, nameof(beams), ref memberCount));
            LoadCaseActivation.Activate(binding, caseId, family);
            Write(binding, caseId, assignment);
        }

        internal static void AddGroups(object binding, IEnumerable<LoadCaseAssignmentGroups<MemberLoad, Beam>> grouped)
        {
            ArgumentNullException.ThrowIfNull(grouped);
            var cases = new List<CaseAssignments>();
            int caseCount = 0;
            int groupCount = 0;
            int memberCount = 0;
            foreach (var entry in grouped)
            {
                if (++caseCount > LoadAssignmentBuffers.MaximumCount)
                    throw new ArgumentException("The case selection exceeds the supported size.", nameof(grouped));
                if (entry is null)
                    throw new ArgumentException("The case selection contains a null entry.", nameof(grouped));
                if (entry.Groups.Count == 0)
                    continue;

                var (id, family) = LoadCaseActivation.Capture(entry.LoadCase);
                var assignments = new List<Assignment>();
                foreach (var group in entry.Groups)
                {
                    if (++groupCount > LoadAssignmentBuffers.MaximumCount)
                        throw new ArgumentException("The group selection exceeds the supported size.", nameof(grouped));
                    if (group?.Load is null)
                        throw new ArgumentException("Supply a definition for each group.", nameof(grouped));
                    int[] members = CaptureMembers(group.Entities, nameof(grouped), ref memberCount);
                    assignments.Add(Prepare(group.Load, members));
                }
                cases.Add(new CaseAssignments(id, family, assignments));
            }

            var inventories = new Dictionary<LoadCaseType, HashSet<int>>();
            foreach (CaseAssignments entry in cases)
            {
                if (!inventories.TryGetValue(entry.Family, out HashSet<int> available))
                {
                    available = new HashSet<int>(LoadCaseMetadataReader.ReadIds(binding, entry.Family));
                    inventories.Add(entry.Family, available);
                }
                if (!available.Contains(entry.Id))
                    throw new InvalidOperationException($"OpenSTAAD has no {entry.Family} case {entry.Id}.");
            }

            foreach (CaseAssignments entry in cases)
            {
                LoadCaseActivation.ActivateInventoriedCase(binding, entry.Id, entry.Family);
                foreach (Assignment assignment in entry.Assignments)
                    Write(binding, entry.Id, assignment);
            }
        }

        private static int[] CaptureMembers(IEnumerable<Beam> beams, string parameter, ref int count)
        {
            ArgumentNullException.ThrowIfNull(beams, parameter);
            var members = new List<int>();
            var seen = new HashSet<int>();
            foreach (Beam beam in beams)
            {
                if (++count > LoadAssignmentBuffers.MaximumCount)
                    throw new ArgumentException("The member selection exceeds the supported size.", parameter);
                if (beam is null)
                    throw new ArgumentException("The member selection contains a null entry.", parameter);
                int id = beam.Id;
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, parameter);
                if (seen.Add(id))
                    members.Add(id);
            }
            if (members.Count == 0)
                throw new ArgumentException("Select at least one beam.", parameter);
            return members.ToArray();
        }

        private static Assignment Prepare(MemberLoad ml, int[] members)
        {
            // Capture values in native argument order before activating the case.
            (double[] Values, WriteLoad Write) assignment = ml switch
            {
                MemberConcentratedLoad force => (
                    [force.Magnitude, force.Position, force.Eccentricity],
                    static (load, members, axis, values) => load.AddMemberConcForce(members, axis, values[0], values[1], values[2])),
                MemberConcentratedMoment moment => (
                    [moment.Magnitude, moment.Position, moment.Eccentricity],
                    static (load, members, axis, values) => load.AddMemberConcMoment(members, axis, values[0], values[1], values[2])),
                MemberLinearVaryingLoad varying => (
                    [varying.WStart, varying.WEnd, varying.WMiddle],
                    static (load, members, axis, values) => load.AddMemberLinearVari(members, axis, values[0], values[1], values[2])),
                MemberTrapezoidalLoad trapezoidal => (
                    [trapezoidal.WStart, trapezoidal.WEnd, trapezoidal.SPosition, trapezoidal.EPosition],
                    static (load, members, axis, values) => load.AddMemberTrapezoidal(members, axis, values[0], values[1], values[2], values[3])),
                MemberUniformlyDistributedLoad uniformForce => (
                    [uniformForce.Magnitude, uniformForce.SPosition, uniformForce.EPosition, uniformForce.Eccentricity],
                    static (load, members, axis, values) => load.AddMemberUniformForce(members, axis, values[0], values[1], values[2], values[3])),
                MemberUniformMoment uniformMoment => (
                    [uniformMoment.Magnitude, uniformMoment.SPosition, uniformMoment.EPosition, uniformMoment.Eccentricity],
                    static (load, members, axis, values) => load.AddMemberUniformMoment(members, axis, values[0], values[1], values[2], values[3])),
                _ => throw new NotSupportedException($"Member load type '{ml.GetType().Name}' is not supported.")
            };

            LoadDirection direction = ml.Direction;
            if (!Enum.IsDefined(direction))
                throw new ArgumentOutOfRangeException(nameof(ml), "The member load direction is undefined.");
            foreach (double value in assignment.Values)
            {
                if (!double.IsFinite(value))
                    throw new ArgumentOutOfRangeException(nameof(ml), "All member load values must be finite.");
            }

            return new Assignment(members, (int)direction, assignment.Values, assignment.Write);
        }

        private static void Write(object binding, int caseId, Assignment assignment)
        {
            object reply = assignment.Write(binding, assignment.Members, assignment.Direction, assignment.Values);
            int status = NativeValues.ReadInt32(reply, "member load status");
            if (status != 0 || LoadCaseActivation.ReadActiveCase(binding) != caseId)
            {
                string targets = assignment.Members.Length == 1
                    ? $"member {assignment.Members[0]}"
                    : $"{assignment.Members.Length} members";
                throw new InvalidOperationException($"OpenSTAAD could not confirm the load on {targets} in case {caseId} (status {status}). Inspect the model before retrying.");
            }
        }
    }
}
