using System;

namespace com.rpg4online.effects
{
    public enum DamageType
    {
        Pure = 1 << 0,
        Physical = 1 << 1,
        Magical = 1 << 2
    }
}
