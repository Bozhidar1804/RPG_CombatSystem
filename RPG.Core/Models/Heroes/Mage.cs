using System;

namespace RPG.Core.Models.Heroes
{
    public class Mage : Character
    {
        public Mage(string name) : base(name, 100, 100) { }
        public override string BasicAttack(Character target)
        {
            int damage = rng.Next(5, 16);
            target.TakeDamage(damage);
            RestoreEnergy(15);
            return $"{Name} нанесе обикновена атака върху {target.Name} за {damage} щета и възстанови 15 енергия.";
        }

        public override string SpecialAttack(Character target)
        {
            if (Energy >= 30)
            {
                Energy -= 30;
                int damage = rng.Next(35, 51);
                target.TakeDamage(damage);
                return $"{Name} изстреля специална атака по {target.Name} за {damage} щета!";
            }
            return $"{Name} опита да направи магия, но няма енергия и пропусна ход!";
        }
    }
}