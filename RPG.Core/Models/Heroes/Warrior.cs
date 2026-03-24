namespace RPG.Core.Models.Heroes
{
    public class Warrior : Character
    {
        public Warrior(string name) : base(name, 150, 100) { }
        public override string BasicAttack(Character target)
        {
            int damage = rng.Next(10, 21);
            target.TakeDamage(damage);
            RestoreEnergy(10);
            return $"{Name} нанесе обикновен удар на {target.Name} за {damage} щета и възстанови 10 енергия.";
        }

        public override string SpecialAttack(Character target)
        {
            if (Energy >= 25)
            {
                Energy -= 25;
                int damage = rng.Next(25, 41);
                target.TakeDamage(damage);
                return $"{Name} използва специална атака срещу {target.Name} за {damage} щета!";
            }
            return $"{Name} опита специална атака, но няма енергия и пропусна ход!";
        }
    }
}