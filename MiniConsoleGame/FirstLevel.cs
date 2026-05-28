using System;
using System.Collections.Generic;
using System.Text;

namespace MiniConsoleGame;

public class FirstLevel : Level
{
    public FirstLevel(Player player) : base(player) { }

    public override void StartLevel()
    {
        Enemywin = false;
        number = 1; //номер уровня
        SetDifficulty(1); // установление сложности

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

        IsCompleted1 = true;

        Points += 5;
        _player.ResetHuman();
        Console.ReadKey();
    }
    public override void SpawnEnemies()
    {
        _enemy.EnemiesCount = 1;
    }
}
