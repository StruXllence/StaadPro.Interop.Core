using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Services.Geometry
{
    internal static class TorqueDistribution
    {
        internal static List<TorqueNodalForce> Calculate(Node[] nodes, double torque)
        {
            var forces = new List<TorqueNodalForce>(nodes.Length);
            if (nodes.Length == 0)
                return forces;
            if (torque == 0)
            {
                foreach (Node node in nodes)
                    forces.Add(new TorqueNodalForce(node.Id, 0, 0));
                return forces;
            }

            // Work relative to a group node to retain precision when the group is far from the model origin.
            double originX = nodes[0].X, originZ = nodes[0].Z;
            double scale = nodes.Max(node => Math.Max(Math.Abs(node.X - originX), Math.Abs(node.Z - originZ)));
            if (!double.IsFinite(scale))
                throw new InvalidOperationException("The node group's X-Z span exceeds the supported finite range.");
            if (scale == 0)
                throw new InvalidOperationException("Distributing nonzero torque requires distinct node positions in the global X-Z plane.");

            double OffsetX(Node node) => (node.X - originX) / scale;
            double OffsetZ(Node node) => (node.Z - originZ) / scale;

            double centerX = nodes.Average(OffsetX), centerZ = nodes.Average(OffsetZ);
            double radiusSquared = nodes.Sum(node =>
            {
                double x = OffsetX(node) - centerX, z = OffsetZ(node) - centerZ;
                return x * x + z * z;
            });

            double forceScale = scale >= 1 ? (torque / scale) / radiusSquared : (torque / radiusSquared) / scale;
            if (!double.IsFinite(forceScale) || forceScale == 0)
                throw new InvalidOperationException("The torque and node group exceed the supported force range.");

            foreach (Node node in nodes)
            {
                double fx = forceScale * (OffsetZ(node) - centerZ);
                double fz = -forceScale * (OffsetX(node) - centerX);
                if (!double.IsFinite(fx) || !double.IsFinite(fz))
                    throw new InvalidOperationException("The torque distribution produced a force outside the supported finite range.");

                forces.Add(new TorqueNodalForce(node.Id, fx, fz));
            }
            return forces;
        }
    }
}
