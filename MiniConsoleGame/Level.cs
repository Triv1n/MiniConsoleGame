using System;
using System.Collections.Generic;
using System.Text;

namespace MiniConsoleGame;

public class Level
{
    protected Enemy _enemy;
    protected Player _player;

    public Level(Player player)
    {
        _enemy = new Enemy();
        _player = player;

        _player.SetEnemy(_enemy);
        _player.SetLevel(this);

        _enemy.SetLevel(this);
        _enemy.SetPlayer(_player);
    }




    public int number;
    public int Difficulty;
    public static int Points;




    public static bool IsCompleted1 = false;
    public static bool IsCompleted2 = false;
    public static bool IsCompleted3 = false;
    public static bool IsCompleted4 = false;
    public static bool IsCompleted5 = false;
    public static bool IsCompletedBoss = false;





    public bool IsFightActive;


    public bool Enemywin;





    public virtual void StartLevel() { }
    public virtual void StopLevel() { }
    public virtual void SpawnEnemies() { }

    public void FightInfo()
    {
        Console.WriteLine("\nБитва начнется через: ");
        for (int i = 4; i >= 1; i--)
        {
            Console.WriteLine(i);
            Thread.Sleep(1000);
        }
        IsFightActive = true;
    }


    Thread enemyThread;
    public void FightSystem()
    {
        enemyThread = new Thread(_enemy.EFight);
        enemyThread.Start();
        _player.PFight();
    }
    public void StopEnemyFight()
    {
        _enemy.EnemyCanFight = false;
        enemyThread.Join();
    }




    public void SetDifficulty(int Diff)
    {
        Difficulty = Diff;
    }


    public void ReloadEnemyHP()
    {
        switch (Difficulty)
        {
            case 1:
                _enemy.EnemyHP = 100;
                _enemy.EnemyDamage = 10;
                break;

            case 2:
                _enemy.EnemyHP = 150;
                _enemy.EnemyDamage = 15;
                break;

            case 3:
                _enemy.EnemyHP = 200;
                _enemy.EnemyDamage = 20;
                break;

            case 4:
                _enemy.EnemyHP = 300;
                _enemy.EnemyDamage = 25;
                break;

            case 5:
                _enemy.EnemyHP = 400;
                _enemy.EnemyDamage = 30;
                break;
            case 6:
                _enemy.EnemyHP = 1000;
                _enemy.EnemyDamage = 50;
                break;
        }
    }

    public void IStartLevel()
    {
        Console.Clear();
        Console.WriteLine($"\nУровень запущен! Уровень: {number} Сложность: {Difficulty}");
        Thread.Sleep(1000);
        Console.WriteLine($"\nВы появились на {number} уровне крепости, пройдите все 5 уровень что бы добратся до вершины и стать новым королем!");
        Thread.Sleep(1000);
        Console.WriteLine($"\nВрагов на уровне {_enemy.EnemiesCount}");
        Thread.Sleep(1000);
        Console.WriteLine($"\nВаше здороье: {_player.PHealth} Ваш урон: {_player.PDamage}");

        Console.WriteLine($"\nПеред вами встает противник. Его здоровье {_enemy.EnemyHP}.");
        Thread.Sleep(1000);
    }


    public void EnemiesControl()
    {
        ReloadEnemyHP();
        Thread.Sleep(1000);
        Console.WriteLine($"\nПеред вами новый противник! Его здоровье {_enemy.EnemyHP}.");
        FightInfo();
        FightSystem();
    }
}
