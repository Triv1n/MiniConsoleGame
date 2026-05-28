using System;
using System.Collections.Generic;
using System.Text;

namespace MiniConsoleGame
{
    public class FiveLevel : Level
    {
        public FiveLevel(Player player) : base(player) { }
        public override void StartLevel()
        {
            number = 5;
            SetDifficulty(5);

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
            IsCompleted5 = true;
            _player.ResetHuman();
            Console.ReadKey();
        }
        public override void SpawnEnemies()
        {
            _enemy.EnemiesCount = 6;
        }
    }
}
