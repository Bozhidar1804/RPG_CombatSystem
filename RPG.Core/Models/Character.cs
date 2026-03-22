namespace RPG.Core.Models
{
    public abstract class Character
    {
        private int health;
        private string name;

        public string Name => name;
        public int Health
        {
            get => health;
            protected set => health = Math.Max(0, value);
        }

        protected Character(string name, int health)
        {
            this.name = name;
            this.health = health;
        }
        public abstract void PerformAction(Character target);
    }
}
