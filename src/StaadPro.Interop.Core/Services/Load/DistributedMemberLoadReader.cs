using System;
using System.Collections.Generic;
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
