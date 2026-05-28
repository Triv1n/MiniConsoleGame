using System;
using System.Collections.Generic;
using System.Text;

namespace MiniConsoleGame
{
    public class FourthLevel : Level
    {
        public FourthLevel(Player player) : base(player) { }
        public override void StartLevel()
        {
            number = 4;
            SetDifficulty(4);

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
            IsCompleted4 = true;
            _player.ResetHuman();
            Console.ReadKey();
        }
        public override void SpawnEnemies()
        {
            _enemy.EnemiesCount = 5;
        }
    }
}
