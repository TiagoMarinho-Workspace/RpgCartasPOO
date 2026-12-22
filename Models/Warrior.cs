using System;

namespace RpgCartasPOO.Models
{
    public class Warrior : Character
    {
        public Warrior(string name = "Warrior", int maxHealth = 120, int baseArmour = 3, int baseDamage = 2, int level = 1)
            : base(name, maxHealth, baseArmour, baseDamage, level)
        {
        }

        // Warriors gain extra max health per level compared to the base default
        public override void LevelUp(int healthGain = 15)
        {
            base.LevelUp(healthGain);
        }
    }
}