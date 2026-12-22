using System;

namespace RpgCartasPOO.Models
{
    // Class shared by playable heroes (Warrior, Mage) and enemies
    public abstract class Character
    {
        // Prevent outside classes from setting invalid states directly
        public string Name { get; protected set; }
        public int Level { get; protected set; }
        public int MaxHealth { get; protected set; }
        public int CurrentHealth { get; protected set; }
        public int Armour { get; protected set; }
        public int Damage { get; protected set; }

        public bool IsAlive => CurrentHealth > 0;

        protected Character(string name, int maxHealth, int baseArmour = 0, int baseDamage = 0, int level = 1)
        {
            // Guard against invalid starting values
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Character name cannot be empty.");

            if (maxHealth <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxHealth), "Max health must be greater than zero.");

            if (baseArmour < 0)
                throw new ArgumentOutOfRangeException(nameof(baseArmour), "Base armour cannot be negative.");

            if (baseDamage < 0)
                throw new ArgumentOutOfRangeException(nameof(baseDamage), "Base damage cannot be negative.");

            if (level < 1)
                throw new ArgumentOutOfRangeException(nameof(level), "Level must be at least 1.");

            Name = name;
            Level = level;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Armour = baseArmour;
            Damage = baseDamage;
        }

        // Increases level and boosts natural MaxHealth, Armour, and Damage.
        // healthGain has a default of 10 so subclasses can override or pass their own value.
        public virtual void LevelUp(int healthGain = 10)
        {
            if (healthGain < 0)
                throw new ArgumentOutOfRangeException(nameof(healthGain), "Health gain cannot be negative.");

            Level++;
            MaxHealth += healthGain;
            CurrentHealth += healthGain; // Also heal by the amount gained
            Armour += 1;
            Damage += 1;
        }

        // Reduces incoming damage using Armour
        public void TakeDamage(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Damage amount cannot be negative.");

            // Prevents negative damage (healing)
            int finalDamage = Math.Max(0, amount - Armour);

            // Clamp health at 0 so it never drops below zero
            CurrentHealth = Math.Max(0, CurrentHealth - finalDamage);
        }

        // Restores health; defeated characters cannot be healed here
        public void Heal(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Heal amount cannot be negative.");

            if (!IsAlive)
                return;

            CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
        }

        // Increases Armour (from equipping gear or a buff card)
        public void IncreaseArmour(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Armour increase cannot be negative.");

            Armour += amount;
        }

        // Decrease Armour (from an enemy debuff card or removing gear)
        public void DecreaseArmour(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Armour reduction cannot be negative.");

            // Clamp Armour at 0 so it never becomes negative
            Armour = Math.Max(0, Armour - amount);
        }

        // Increases Damage (e.g., from a buff card or equipment)
        public void IncreaseDamage(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Damage increase cannot be negative.");

            Damage += amount;
        }

        // Decreases Damage (e.g., from a buff card or equipment)
        public void DecreaseDamage(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Damage decrease cannot be negative.");

            Damage = Math.Max(0, Damage - amount);
        }
    }
}