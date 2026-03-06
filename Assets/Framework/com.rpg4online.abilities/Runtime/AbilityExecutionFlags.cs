using System;

namespace com.rpg4online.abilities
{
    /// <summary>
    /// Wait / coroutine
    /// Branch
    /// Server-authoritative
    /// Deterministic requirement
    /// AI decision
    /// Client/server split
    /// </summary>
    [Flags]
    public enum AbilityExecutionFlags : ushort
    {
        None = 0,

        // ===== Flow =====
        HasBranch = 1 << 0,
        HasWait = 1 << 1,
        HasLoop = 1 << 2,

        // ===== Runtime =====
        RequiresRuntimeState = 1 << 3,
        Deterministic = 1 << 4,

        // ===== Targeting =====
        RequiresPrimaryTarget = 1 << 5,
        UsesAreaTargeting = 1 << 6,

        // ===== Gameplay =====
        AppliesDamage = 1 << 7,
        AppliesHeal = 1 << 8,
        AppliesBuff = 1 << 9,

        // ===== Network =====
        ServerOnly = 1 << 10,
        ClientVisualOnly = 1 << 11
    }
}