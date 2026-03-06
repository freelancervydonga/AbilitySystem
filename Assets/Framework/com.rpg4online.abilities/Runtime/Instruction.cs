namespace com.rpg4online.abilities
{
    [System.Serializable]
    public struct Instruction
    {
        public InstructionType Op;
        public int A;
        public int B;
        public float F0;
        public float F1;
        public ushort Flags;
    }
    /// <summary>
    /// Atomic style.
    /// </summary>
    public enum InstructionType : byte
    {
        // ===== Flow (0-31) =====
        Nop = 0,
        Jump = 1,
        JumpIfTrue = 2,
        JumpIfFalse = 3,
        Wait = 8,
        EndAbility = 10,

        // ===== VM Core (32-63) =====
        PushConstant = 32,
        SetVariable = 34,
        Add = 36,
        Compare = 40,
        RandomRange = 41,

        // ===== Targeting (64-95) =====
        SelectPrimaryTarget = 64,
        SelectTargetsInRadius = 68,
        ClearTargetSlot = 73,

        // ===== Combat (96-127) =====
        ApplyDamage = 96,
        ApplyHeal = 97,
        ApplyBuff = 99,
        ModifyStat = 101,

        // ===== Spawn (128-159) =====
        SpawnProjectile = 128,
        Teleport = 132,

        // ===== Visual (192-223) =====
        PlayAnimation = 192,
        SpawnVFX = 194,
    }
}