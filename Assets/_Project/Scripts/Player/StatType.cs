namespace ReaperAndSouls.Player
{
    /// <summary>
    /// Player stats. Percent stats (MoveSpeed, Damage, AttackSpeed, Range) are bonuses
    /// in percent with base 0; the rest are flat values.
    /// </summary>
    public enum StatType
    {
        MaxHealth,
        MoveSpeed,
        Damage,
        AttackSpeed,
        Range,
        Armor,
        PickupRadius,
        Regeneration,
        CritChance
    }
}
