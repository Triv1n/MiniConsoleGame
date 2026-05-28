namespace MiniConsoleGame;

internal class Program
{
    static void Main(string[] args)
    {
        Player player = new Player();
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu: \n1 - Start level. 2 - Controls. 3 - Shop");

            string Choose = Console.ReadLine();
            switch (Choose)
            {
                case "1":
                    ShowLevels(player);
                    break;

                case "2":
                    ShowControls();
                    break;

                case "3":
                    ShowShop(player);
                    break;

                default:
                    Console.WriteLine("Error");
                    break;
            }
        }
        Console.WriteLine("\nLevel locked!");
        Console.ReadKey();
    }

    public static void ShowLevels(Player player)
    {
        Console.Clear();
        Console.WriteLine($"1 - First level\n2 - Second level\n3 - Third level\n4 - Fourth level\n5 - Fifth level");
        string LvlChoose = Console.ReadLine();
        switch (LvlChoose)
        {
            case "1":
                if (!Level.IsCompleted1)
                {
                    Level firstLevel = new FirstLevel(player);
                    firstLevel.StartLevel();
                }
                else
                {
                    Console.WriteLine("Level already completed!");
                    Console.ReadKey();
                }
                break;
            case "2":
                if (!Level.IsCompleted2)
                {
                    Level secondLevel = new SecondLevel(player);
                    secondLevel.StartLevel();
                }
                else
                {
                    Console.WriteLine("Level already completed!");
                    Console.ReadKey();
                }
                break;
            case "3":
                if (!Level.IsCompleted3)
                {
                    Level thirdLevel = new ThirdLevel(player);
                    thirdLevel.StartLevel();
                }
                else
                {
                    Console.WriteLine("Level already completed!");
                    Console.ReadKey();
                }
                break;
            case "4":
                if (!Level.IsCompleted4)
                {
                    Level fourLevel = new FourthLevel(player);
                    fourLevel.StartLevel();
                }
                else
                {
                    Console.WriteLine("Level already completed!");
                    Console.ReadKey();
                }
                break;
            case "5":
                if (!Level.IsCompleted5)
                {
                    Level fiveLevel = new FiveLevel(player);
                    fiveLevel.StartLevel();
                }
                else
                {
                    Console.WriteLine("Level already completed!");
                    Console.ReadKey();
                }
                break;
            case "boss":
                if (!Level.IsCompletedBoss)
                {
                    Level bossLevel = new BossLevel(player);
                    bossLevel.StartLevel();
                }
                else
                {
                    Console.WriteLine("Boss already defeated!");
                    Console.ReadKey();
                }
                break;
            default:
                Console.WriteLine("That level does not exist");
                Console.ReadKey();
                break;
        }
    }

    public static void ShowControls()
    {
        Console.Clear();
        Console.WriteLine("1 - Attack. 2 - Heal");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    public static void ShowShop(Player player)
    {


        Console.Clear();
        string shop;
        Console.WriteLine("----------Shop-------");
        Console.WriteLine($"Your points: {Level.Points}");


        Console.WriteLine("\n1 - +5 damage (5 points)");
        Console.WriteLine("\n2 - +5 health (5 points)");
        shop = Console.ReadLine();

        switch (shop)
        {
            case "1":
                if (Level.Points >= 5)
                {
                    Console.WriteLine("Purchased");
                    player.PDamage += 5;
                }
                else
                {
                    Console.WriteLine("Not enough points");
                }
                break;

            case "2":
                if (Level.Points >= 5)
                {
                    Console.WriteLine("Purchased");
                    player.PHealth += 5;
                }
                else
                {
                    Console.WriteLine("Not enough points");
                }
                break;

            default:
                Console.WriteLine("That item does not exist!");
                break;
        }

        Console.ReadKey();
    }
}
