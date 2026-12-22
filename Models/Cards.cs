using System;

namespace RpgCartasPOO.Models
{
    // Defines what kind of effect a card has when played
    public enum CardType
    {
        Attack,
        Heal,
        ArmourBuff,
        DamageBuff,
        ArmourDebuff,
        DamageDebuff
    }

    // Represents a single playable card in the game
    public class Card
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public CardType Type { get; private set; }
        public int Value { get; private set; }
        public int Cost { get; private set; }

        public Card(string name, string description, CardType type, int value, int cost = 1)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Card name cannot be empty.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Card description cannot be empty.");

            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Card value cannot be negative.");

            if (cost < 0)
                throw new ArgumentOutOfRangeException(nameof(cost), "Card cost cannot be negative.");

            Name = name;
            Description = description;
            Type = type;
            Value = value;
            Cost = cost;
        }

        // Executes the card's effect from the user onto the target
        public void Play(Character user, Character target)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user), "Card user cannot be null.");

            if (target == null)
                throw new ArgumentNullException(nameof(target), "Card target cannot be null.");

            switch (Type)
            {
                case CardType.Attack:
                    // Add the user's base Damage stat to the card's Value
                    int totalDamage = Value + user.Damage;
                    target.TakeDamage(totalDamage);
                    break;

                case CardType.Heal:
                    target.Heal(Value);
                    break;

                case CardType.ArmourBuff:
                    target.IncreaseArmour(Value);
                    break;

                case CardType.DamageBuff:
                    target.IncreaseDamage(Value);
                    break;

                case CardType.ArmourDebuff:
                    target.DecreaseArmour(Value);
                    break;

                case CardType.DamageDebuff:
                    target.DecreaseDamage(Value);
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported card type: {Type}");
            }
        }
    }
}