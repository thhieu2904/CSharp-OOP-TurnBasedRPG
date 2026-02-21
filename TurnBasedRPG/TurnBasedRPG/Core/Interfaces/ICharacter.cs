using System;

namespace TurnBasedRPG.Core.Interfaces
{
    /// <summary>
    /// Interface định nghĩa các thuộc tính và phương thức chung cho mọi nhân vật.
    /// Thể hiện tính ABSTRACTION trong OOP.
    /// </summary>
    public interface ICharacter
    {
        string Name { get; }
        int CurrentHP { get; }
        int MaxHP { get; }
        int Attack { get; }
        int Defense { get; }
        bool IsDead { get; }

        int TakeDamage(int amount);
        void Heal(int amount);
    }
}
