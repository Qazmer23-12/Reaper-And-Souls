namespace ReaperAndSouls.Core
{
    /// <summary>Anything that can receive damage: the player, souls, the boss.</summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(float amount, bool isCrit);
    }
}
