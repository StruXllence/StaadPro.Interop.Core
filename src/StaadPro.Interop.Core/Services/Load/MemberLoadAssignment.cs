using System;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class MemberLoadAssignment
    {
        private delegate object WriteLoad(dynamic load, int[] members, int direction, double[] values);

        internal static void Add(object binding, ILoadCase lc, Beam beam, MemberLoad ml)
        {
            ArgumentNullException.ThrowIfNull(lc);
            ArgumentNullException.ThrowIfNull(beam);
            ArgumentNullException.ThrowIfNull(ml);
            int memberId = beam.Id;
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(memberId, nameof(beam));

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

            int caseId = LoadCaseActivation.Activate(binding, lc);
            object reply = assignment.Write(binding, [memberId], (int)direction, assignment.Values);
            int status = NativeValues.ReadInt32(reply, "member load status");
            if (status != 0 || LoadCaseActivation.ReadActiveCase(binding) != caseId)
                throw new InvalidOperationException($"OpenSTAAD could not confirm the load on member {memberId} in case {caseId} (status {status}). Inspect the model before retrying.");
        }
    }
}
