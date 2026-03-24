namespace RPG.Core.Models
{
    public abstract class Character
    {
        public string Name { get; private set; }
        public int Health { get; protected set; }
        public int MaxHealth { get; private set; }
        public int Energy { get; protected set; }
        public int MaxEnergy { get; private set; }
        protected static Random rng = new Random();
        protected Character(string name, int maxHealth, int maxEnergy)
        {
            Name = name;
            Health = maxHealth;
            MaxHealth = maxHealth;
            Energy = maxEnergy;
            MaxEnergy = maxEnergy;
        }
        public abstract string BasicAttack(Character target);
        public abstract string SpecialAttack(Character target);

        public virtual void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
        }
        protected void RestoreEnergy(int amount)
        {
            Energy = Math.Min(MaxEnergy, Energy + amount);
        }

        public bool IsAlive => Health > 0;
    }
}