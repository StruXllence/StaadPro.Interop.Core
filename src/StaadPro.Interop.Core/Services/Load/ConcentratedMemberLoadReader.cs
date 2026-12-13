using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class ConcentratedMemberLoadReader
    {
        internal static List<MemberConcentratedLoad> ReadForces(object binding, ILoadCase lc, int mId) =>
            Read(binding, lc, mId, moments: false,
                static (axis, magnitude, position, eccentricity) => new MemberConcentratedLoad(axis, magnitude, position, eccentricity));

        internal static List<MemberConcentratedMoment> ReadMoments(object binding, ILoadCase lc, int mId) =>
            Read(binding, lc, mId, moments: true,
                static (axis, magnitude, position, eccentricity) => new MemberConcentratedMoment(axis, magnitude, position, eccentricity));

        private static List<T> Read<T>(object binding, ILoadCase lc, int mId, bool moments,
            Func<LoadDirection, double, double, double, T> create) where T : MemberLoad
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mId);
            int caseId = LoadCaseActivation.Activate(binding, lc);
            string assignment = moments ? "concentrated moment" : "concentrated force";
            string query = assignment + " query";
            int count = Count(binding, mId, moments, assignment);
            LoadCaseActivation.RequireActiveCase(binding, caseId, query);
            if (count == 0)
                return [];

            object directions = new int[count];
            object magnitudes = LoadAssignmentBuffers.NewDoubleColumn(count);
            object positions = LoadAssignmentBuffers.NewDoubleColumn(count);
            object eccentricities = LoadAssignmentBuffers.NewDoubleColumn(count);
            dynamic load = binding;
            object status = moments
                ? load.GetConcMoments(mId, ref directions, ref magnitudes, ref positions, ref eccentricities)
                : load.GetConcForces(mId, ref directions, ref magnitudes, ref positions, ref eccentricities);
            if (NativeValues.ReadInt32(status, assignment + " status") != 0)
                throw new InvalidOperationException($"OpenSTAAD could not read {assignment} assignments for member {mId}.");

            if (Count(binding, mId, moments, assignment) != count)
                throw new InvalidOperationException($"The {assignment} count changed during retrieval for member {mId}.");
            LoadCaseActivation.RequireActiveCase(binding, caseId, query);

            Array axes = LoadAssignmentBuffers.RequireColumn<int>(directions, count, "Direction");
            int lowerBound = axes.GetLowerBound(0);
            double[] values = LoadAssignmentBuffers.ReadDoubleColumn(magnitudes, count, "Magnitude");
            double[] distances = LoadAssignmentBuffers.ReadDoubleColumn(positions, count, "Position");
            double[] offsets = LoadAssignmentBuffers.ReadDoubleColumn(eccentricities, count, "Eccentricity");
            var result = new List<T>(count);
            for (int i = 0; i < count; i++)
            {
                int axis = (int)axes.GetValue(lowerBound + i);
                if (axis is < (int)LoadDirection.LocalX or > (int)LoadDirection.ProjectedZ)
                    throw new InvalidOperationException($"OpenSTAAD returned an invalid {assignment} direction ({axis}) for member {mId}.");

                T item = create((LoadDirection)axis, values[i], distances[i], offsets[i]);
                item.LoadCase = lc;
                result.Add(item);
            }
            return result;
        }

        private static int Count(object binding, int member, bool moments, string assignment)
        {
            dynamic load = binding;
            object value = moments ? load.GetConcMomentCount(member) : load.GetConcForceCount(member);
            int count = NativeValues.ReadInt32(value, assignment + " count");
            if (count < 0 || count > LoadAssignmentBuffers.MaximumCount)
                throw new InvalidOperationException($"OpenSTAAD returned an invalid {assignment} count ({count}) for member {member}.");
            return count;
        }
    }
}
