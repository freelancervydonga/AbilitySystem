namespace com.rpg4online.effects
{
    /// <summary>
    /// Instant: Directly invokes SetCurrentValue on the AttributeSet. No runtime instance is required, ensuring minimal memory overhead for immediate modifications.
    /// Duration: Spawns a runtime instance that injects an AttributeModifier into the AttributeSet. The effect persists for a specified duration (𝑋 seconds) before being automatically revoked and cleaned up.
    /// Periodic (Tick): Spawns a runtime instance that executes an "Instant" logic (e.g., health reduction) at regular intervals (Y seconds) over a total duration (X seconds) Ideal for Damage-over-Time (DoT) or Regeneration mechanics.
    /// </summary>
    public enum EffectDurationType { Instant, Duration, Periodic }
}
