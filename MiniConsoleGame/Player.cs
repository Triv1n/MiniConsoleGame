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
                        Console.WriteLine($"\nВы атаковали врага! Его здоровье {_enemy.EnemyHP}");
                        break;

                    case ConsoleKey.D2:
                        if (PHealth >= 90)
                        {
                            Console.WriteLine($"\nЗдоровье полное! Ваше здоровье: {PHealth}");
                        }
                        else
                        {
                            Console.WriteLine($"\nЗдоровье пополнено! Ваше здоровье: {PHealth}");
                            sPHealth();
                        }
                        break;
                    default:
                        Console.WriteLine("\nОшибка!");
                        break;
                }
            }
            if (_enemy.EnemyHP <= 0)
            {
                Console.WriteLine($"\nВраг повержен! Осталось {_enemy.EnemiesCount - 1}");
                _level.StopEnemyFight();
                _enemy.EnemiesCount--;
                break;
            }
            else if (PHealth <= 0)
            {
                _enemy.EnemyCanFight = false;
                _level.Enemywin = true;
                Console.WriteLine("\nВы проиграли!");
                break;
            }
        }
    }

    public void ResetHuman()
    {
        PHealth = 100;
    }

}
