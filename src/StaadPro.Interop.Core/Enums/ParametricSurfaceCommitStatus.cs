namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Reports the outcome of adding a parametric surface definition and merging its mesh.</summary>
    public enum ParametricSurfaceCommitStatus
    {
        /// <summary>OpenSTAAD rejected addition. Mesh commit was skipped.</summary>
        AdditionRejected = 0,

        /// <summary>OpenSTAAD accepted addition and rejected the mesh merge. The definition can remain added.</summary>
        MeshCommitRejected = 1,

        /// <summary>OpenSTAAD acknowledged both the addition and the mesh merge.</summary>
        Committed = 2
    }
}
