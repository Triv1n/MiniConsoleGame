using System;
using System.Collections.Generic;
using System.Text;

namespace MiniConsoleGame
{
    public class SecondLevel : Level
    {
        public SecondLevel(Player player) : base(player) { }
        public override void StartLevel()
        {
            number = 2;
            SetDifficulty(2);

            SpawnEnemies();

            ReloadEnemyHP();

            IStartLevel();
            FightInfo();
            FightSystem();

            while (_enemy.EnemiesCount > 0 && !Enemywin)
            {
                EnemiesControl();
            }

            if (!Enemywin)
            {

                Console.WriteLine($"\nYou completed level {number}! Congratulations");
                Console.WriteLine("Press any key to continue...");
            }
            StopLevel();
        }

        public override void StopLevel()
        {
            Enemywin = false;
            IsFightActive = false;

            Points += 5;
            IsCompleted2 = true;
            _player.ResetHuman();
            Console.ReadKey();
        }
        public override void SpawnEnemies()
        {
            _enemy.EnemiesCount = 2;
        }
    }
}
