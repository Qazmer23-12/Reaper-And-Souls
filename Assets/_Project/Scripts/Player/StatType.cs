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

    public static class StatTypeExtensions
    {
        /// <summary>True for stats stored as percent bonuses.</summary>
        public static bool IsPercent(this StatType stat) =>
            stat is StatType.MoveSpeed or StatType.Damage or StatType.AttackSpeed or StatType.Range or StatType.CritChance;

        public static string DisplayName(this StatType stat) => stat switch
        {
            StatType.MaxHealth => "Max HP",
            StatType.MoveSpeed => "Speed",
            StatType.Damage => "Damage",
            StatType.AttackSpeed => "Attack Speed",
            StatType.Range => "Range",
            StatType.Armor => "Armor",
            StatType.PickupRadius => "Pickup Radius",
            StatType.Regeneration => "HP Regen/s",
            StatType.CritChance => "Crit Chance",
            _ => stat.ToString()
        };
    }
}
