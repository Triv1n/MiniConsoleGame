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
            number = 2; //номер уровня
            SetDifficulty(2); // установление сложности

            SpawnEnemies(); // спавн врагов

            ReloadEnemyHP(); // восстановление врага

            IStartLevel(); // начальный текст
            FightInfo(); // отчет о начале боя
            FightSystem(); // бой

            while (_enemy.EnemiesCount > 0 && !Enemywin)
            {
                EnemiesControl();
            }

            if (!Enemywin)
            {

                Console.WriteLine($"\nВы прошли {number} уровень! Поздравляю");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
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
