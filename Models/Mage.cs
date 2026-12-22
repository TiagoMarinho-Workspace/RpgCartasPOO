using System;

namespace RpgCartasPOO.Models
{
    public class Mage : Character
    {
        public Mage(string name = "Mage", int maxHealth = 85, int baseArmour = 1, int baseDamage = 4, int level = 1)
            : base(name, maxHealth, baseArmour, baseDamage, level)
        {
        }

        // Mages gain slightly less max health per level than warriors
        public override void LevelUp(int healthGain = 8)
        {
            base.LevelUp(healthGain);
        }
    }
}