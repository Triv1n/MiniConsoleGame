using System;
using System.Collections.Generic;
using System.Text;

namespace MiniConsoleGame
{
    public class BossLevel : Level
    {
        public BossLevel(Player player) : base(player) { }
        public override void StartLevel()
        {
            number = 6;
            SetDifficulty(6);

            SpawnEnemies();

            ReloadEnemyHP();

            Console.WriteLine("Boss is in front of you! Can you defeat it?");
            FightInfo();
            FightSystem();

            while (_enemy.EnemiesCount > 0 && !Enemywin)
            {
                EnemiesControl();
            }


            if (!Enemywin)
            {

                Console.WriteLine($"\nYou defeated the boss! Congratulations");
                Console.WriteLine("Press any key to continue...");
            }
            StopLevel();
        }

        public override void StopLevel()
        {
            Enemywin = false;
            IsFightActive = false;

            Points += 5;
            IsCompletedBoss = true;
            _player.ResetHuman();
            Console.ReadKey();
        }
        public override void SpawnEnemies()
        {
            _enemy.EnemiesCount = 1;
        }
    }
}
