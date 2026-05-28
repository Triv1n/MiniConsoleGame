using System;
using System.Collections.Generic;
using System.Text;

namespace MiniConsoleGame;

public class Enemy
{
    private Level _level;
    private Player _player;

    public void SetPlayer(Player player)
    {
        _player = player;
    }
    public void SetLevel(Level level)
    {
        _level = level;
    }


    public void EAP()
    {
        _player.PHealth -= EnemyDamage;
    }

    public int EnemyHP;
    public int EnemiesCount;
    public int EnemyDamage;


    public bool EnemyCanFight;


    public void EFight()
    {
        EnemyCanFight = true;

        while (EnemyCanFight && EnemyHP > 0 && _player.PHealth > 0)
        {
            Console.WriteLine($"\nThe enemy attacks you! Your health: {_player.PHealth}");
            if (_player.PHealth <= 0 || EnemyHP <= 0)
            {
                _level.Enemywin = true;
                _level.StopEnemyFight();
                break;
            }

            EAP();

            switch (_level.Difficulty)
            {
                case 1:
                    Thread.Sleep(1500);
                    break;
                case 2:
                    Thread.Sleep(1000);
                    break;
                case 3:
                    Thread.Sleep(900);
                    break;
                case 4:
                    Thread.Sleep(800);
                    break;
                case 5:
                    Thread.Sleep(700);
                    break;
                case 6:
                    Thread.Sleep(900);
                    break;
            }
        }
    }
}
