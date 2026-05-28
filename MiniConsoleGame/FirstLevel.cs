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
        number = 1;
        SetDifficulty(1);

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
