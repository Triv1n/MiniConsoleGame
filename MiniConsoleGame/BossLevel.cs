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
            number = 6; //номер уровня
            SetDifficulty(6); // установление сложности

            SpawnEnemies(); // спавн врагов

            ReloadEnemyHP(); // восстановление врага

            Console.WriteLine("Перед вами Босс! Сможете ли победить его?");
            FightInfo(); // отчет о начале боя
            FightSystem(); // бой

            while (_enemy.EnemiesCount > 0 && !Enemywin)
            {
                EnemiesControl();
            }


            if (!Enemywin)
            {

                Console.WriteLine($"\nВы убили босса! Поздравляю");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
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
