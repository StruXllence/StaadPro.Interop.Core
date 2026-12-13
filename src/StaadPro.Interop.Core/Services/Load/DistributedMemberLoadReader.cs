using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class DistributedMemberLoadReader
    {
        internal static List<MemberLinearVaryingLoad> ReadLinearVarying(object binding, ILoadCase lc, int mId)
        {
            const string assignment = "linearly varying load";
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mId);
            int caseId = LoadCaseActivation.Activate(binding, lc);
            dynamic load = binding;
            int count = LoadAssignmentBuffers.ReadMemberCount((object)load.GetLinearVaryingLoadCount(mId), assignment, mId);
            LoadCaseActivation.RequireActiveCase(binding, caseId, assignment + " query");
            if (count == 0)
                return [];

            object directions = new int[count];
            object start = LoadAssignmentBuffers.NewDoubleColumn(count);
            object end = LoadAssignmentBuffers.NewDoubleColumn(count);
            object middle = LoadAssignmentBuffers.NewDoubleColumn(count);
            object status = load.GetLinearVaryingLoads(mId, ref directions, ref start, ref end, ref middle);
            RequireSuccessfulFetch(status, assignment, mId);
            Recheck(binding, caseId, count, (object)load.GetLinearVaryingLoadCount(mId), assignment, mId);

            LoadDirection[] axes = LoadAssignmentBuffers.ReadDirectionColumn(directions, count, assignment, mId);
            double[] starts = LoadAssignmentBuffers.ReadDoubleColumn(start, count, "WStart");
            double[] ends = LoadAssignmentBuffers.ReadDoubleColumn(end, count, "WEnd");
            double[] middles = LoadAssignmentBuffers.ReadDoubleColumn(middle, count, "WMiddle");
            var result = new List<MemberLinearVaryingLoad>(count);
            // OpenSTAAD returns start/end/middle. The managed constructor takes start/middle/end.
            for (int i = 0; i < count; i++)
                result.Add(new MemberLinearVaryingLoad(axes[i], starts[i], middles[i], ends[i]) { LoadCase = lc });
            return result;
        }

        internal static List<MemberTrapezoidalLoad> ReadTrapezoidal(object binding, ILoadCase lc, int mId)
        {
            const string assignment = "trapezoidal load";
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mId);
            int caseId = LoadCaseActivation.Activate(binding, lc);
            dynamic load = binding;
            int count = LoadAssignmentBuffers.ReadMemberCount((object)load.GetTrapLoadCount(mId), assignment, mId);
            LoadCaseActivation.RequireActiveCase(binding, caseId, assignment + " query");
            if (count == 0)
                return [];

            object directions = new int[count];
            object start = LoadAssignmentBuffers.NewDoubleColumn(count);
            object end = LoadAssignmentBuffers.NewDoubleColumn(count);
            object startPosition = LoadAssignmentBuffers.NewDoubleColumn(count);
            object endPosition = LoadAssignmentBuffers.NewDoubleColumn(count);
            object status = load.GetTrapLoads(mId, ref directions, ref start, ref end, ref startPosition, ref endPosition);
            RequireSuccessfulFetch(status, assignment, mId);
            Recheck(binding, caseId, count, (object)load.GetTrapLoadCount(mId), assignment, mId);

            LoadDirection[] axes = LoadAssignmentBuffers.ReadDirectionColumn(directions, count, assignment, mId);
            double[] starts = LoadAssignmentBuffers.ReadDoubleColumn(start, count, "WStart");
            double[] ends = LoadAssignmentBuffers.ReadDoubleColumn(end, count, "WEnd");
            double[] positionsFrom = LoadAssignmentBuffers.ReadDoubleColumn(startPosition, count, "SPosition");
            double[] positionsTo = LoadAssignmentBuffers.ReadDoubleColumn(endPosition, count, "EPosition");
            var result = new List<MemberTrapezoidalLoad>(count);
            for (int i = 0; i < count; i++)
                result.Add(new MemberTrapezoidalLoad(axes[i], starts[i], ends[i], positionsFrom[i], positionsTo[i]) { LoadCase = lc });
            return result;
        }

        internal static List<MemberUniformlyDistributedLoad> ReadUniformForces(object binding, ILoadCase lc, int mId) =>
            ReadUniform(binding, lc, mId, moments: false,
                static (axis, magnitude, start, end, eccentricity) => new MemberUniformlyDistributedLoad(axis, magnitude, start, end, eccentricity));

        internal static List<MemberUniformMoment> ReadUniformMoments(object binding, ILoadCase lc, int mId) =>
            ReadUniform(binding, lc, mId, moments: true,
                static (axis, magnitude, start, end, eccentricity) => new MemberUniformMoment(axis, magnitude, start, end, eccentricity));

        private static List<T> ReadUniform<T>(object binding, ILoadCase lc, int mId, bool moments,
            Func<LoadDirection, double, double, double, double, T> create) where T : MemberLoad
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mId);
            int caseId = LoadCaseActivation.Activate(binding, lc);
            string assignment = moments ? "uniform moment" : "uniform force";
            int count = LoadAssignmentBuffers.ReadMemberCount(GetUniformCount(binding, mId, moments), assignment, mId);
            LoadCaseActivation.RequireActiveCase(binding, caseId, assignment + " query");
            if (count == 0)
                return [];

            object directions = new int[count];
            object magnitudes = LoadAssignmentBuffers.NewDoubleColumn(count);
            object starts = LoadAssignmentBuffers.NewDoubleColumn(count);
            object ends = LoadAssignmentBuffers.NewDoubleColumn(count);
            object eccentricities = LoadAssignmentBuffers.NewDoubleColumn(count);
            dynamic load = binding;
            object status = moments
                ? load.GetUNIMoments(mId, ref directions, ref magnitudes, ref starts, ref ends, ref eccentricities)
                : load.GetUDLLoads(mId, ref directions, ref magnitudes, ref starts, ref ends, ref eccentricities);
            RequireSuccessfulFetch(status, assignment, mId);
            Recheck(binding, caseId, count, GetUniformCount(binding, mId, moments), assignment, mId);

            LoadDirection[] axes = LoadAssignmentBuffers.ReadDirectionColumn(directions, count, assignment, mId);
            double[] intensities = LoadAssignmentBuffers.ReadDoubleColumn(magnitudes, count, "Magnitude");
            double[] startPositions = LoadAssignmentBuffers.ReadDoubleColumn(starts, count, "SPosition");
            double[] endPositions = LoadAssignmentBuffers.ReadDoubleColumn(ends, count, "EPosition");
            double[] offsets = LoadAssignmentBuffers.ReadDoubleColumn(eccentricities, count, "Eccentricity");
            var result = new List<T>(count);
            for (int i = 0; i < count; i++)
            {
                T item = create(axes[i], intensities[i], startPositions[i], endPositions[i], offsets[i]);
                item.LoadCase = lc;
                result.Add(item);
            }
            return result;
        }

        private static object GetUniformCount(object binding, int member, bool moments)
        {
            dynamic load = binding;
            return moments ? load.GetUNIMomentCount(member) : load.GetUDLLoadCount(member);
        }

        private static void RequireSuccessfulFetch(object status, string assignment, int mId)
        {
            if (NativeValues.ReadInt32(status, assignment + " status") != 0)
                throw new InvalidOperationException($"OpenSTAAD could not read {assignment} assignments for member {mId}.");
        }

        private static void Recheck(object binding, int caseId, int count, object afterFetch, string assignment, int mId)
        {
            if (LoadAssignmentBuffers.ReadMemberCount(afterFetch, assignment, mId) != count)
                throw new InvalidOperationException($"The {assignment} count changed during retrieval for member {mId}.");
            LoadCaseActivation.RequireActiveCase(binding, caseId, assignment + " query");
        }
    }
}
