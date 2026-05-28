using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniConsoleGame;

public class Player
{
    private Level _level;
    private Enemy _enemy;


    public void SetEnemy(Enemy enemy)
    {
        _enemy = enemy;
    }

    public void SetLevel(Level level)
    {
        _level = level;
    }
    public int PHealth { get; set; } = 100;
    public int PDamage { get; set; } = 10;

    private int HPHeal = 10;
    public void sPHealth()
    {
        PHealth += HPHeal;
    }

    public void PFight()
    {
        while (_enemy.EnemyHP > 0 && PHealth > 0)
        {
            if (Console.KeyAvailable)
            {


                var key = Console.ReadKey(true).Key;
                switch (key)
                {

                    case ConsoleKey.D1:
                        _enemy.EnemyHP -= PDamage;
                        Console.WriteLine($"\nYou attacked the enemy! Its health is {_enemy.EnemyHP}");
                        break;

                    case ConsoleKey.D2:
                        if (PHealth >= 90)
                        {
                            Console.WriteLine($"\nHealth is full! Your health: {PHealth}");
                        }
                        else
                        {
                            Console.WriteLine($"\nHealth restored! Your health: {PHealth}");
                            sPHealth();
                        }
                        break;
                    default:
                        Console.WriteLine("\nError!");
                        break;
                }
            }
            if (_enemy.EnemyHP <= 0)
            {
                Console.WriteLine($"\nEnemy defeated! Remaining: {_enemy.EnemiesCount - 1}");
                _level.StopEnemyFight();
                _enemy.EnemiesCount--;
                break;
            }
            else if (PHealth <= 0)
            {
                _enemy.EnemyCanFight = false;
                _level.Enemywin = true;
                Console.WriteLine("\nYou lost!");
                break;
            }
        }
    }

    public void ResetHuman()
    {
        PHealth = 100;
    }

}
