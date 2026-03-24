using RPG.Core.Models;
using RPG.Core.Models.Heroes;

namespace RPG.Core.Engine
{
    public delegate void BattleLogHandler(string message);
    public class CombatManager
    {
        public Character Player { get; private set; }
        public Character Enemy { get; private set; }
        public event BattleLogHandler OnBattleMessage;
        public bool IsBattleOver => (Player != null && !Player.IsAlive) || (Enemy != null && !Enemy.IsAlive);
        public void SetupBattle(string playerName, string playerClass, string enemyClass)
        {
            Player = CreateCharacter(playerName, playerClass);
            Enemy = CreateCharacter("Опонентът", enemyClass);
        }

        private Character CreateCharacter(string name, string characterClass)
        {
            if (characterClass == "Warrior") return new Warrior(name);
            if (characterClass == "Mage") return new Mage(name);
            return new Warrior(name);
        }
        public void PlayTurn(bool useSpecialAttack)
        {
            if (IsBattleOver) return;

            if (useSpecialAttack)
            {
                OnBattleMessage?.Invoke(Player.SpecialAttack(Enemy));
            }
            else
            {
                OnBattleMessage?.Invoke(Player.BasicAttack(Enemy));
            }

            if (!Enemy.IsAlive)
            {
                OnBattleMessage?.Invoke($"\nПобеда! {Enemy.Name} е победен!");
                return;
            }

            if (Enemy.Energy >= 30)
            {
                OnBattleMessage?.Invoke(Enemy.SpecialAttack(Player));
            }
            else
            {
                OnBattleMessage?.Invoke(Enemy.BasicAttack(Player));
            }

            if (!Player.IsAlive)
            {
                OnBattleMessage?.Invoke($"\nЗагуба... {Player.Name} загуби битката.");
            }
        }
    }
}