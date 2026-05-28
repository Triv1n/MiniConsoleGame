namespace MiniConsoleGame;

internal class Program
{
    static void Main(string[] args)
    {
        Player player = new Player();
        bool running = true;

        Console.WriteLine("-----------ДОБРО ПОЖАЛОВАТЬ!-----------");


        while (running)
        {
            Console.Clear();
            Console.WriteLine("Меню: \n1 - Запуск уровня. 2 - Управление. 3 - Магазин");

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
                    Console.WriteLine("Ошибка");
                    break;
            }
        }
        Console.WriteLine("\nУровень закрыт!");
        Console.ReadKey();
    }

    public static void ShowLevels(Player player)
    {
        Console.Clear();
        Console.WriteLine($"1 - Первый уровень\n2 - Второй уровень\n3 - Третий уровень\n4 - Четвертый уровень\n5 - Пятый уровень");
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
                    Console.WriteLine("Уровень уже пройден!");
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
                    Console.WriteLine("Уровень уже пройден!");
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
                    Console.WriteLine("Уровень уже пройден!");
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
                    Console.WriteLine("Уровень уже пройден!");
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
                    Console.WriteLine("Уровень уже пройден!");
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
                    Console.WriteLine("Босс уже повержен!");
                    Console.ReadKey();
                }
                break;
            default:
                Console.WriteLine("Такого уровня не существует");
                Console.ReadKey();
                break;
        }
    }

    public static void ShowControls()
    {
        Console.Clear();
        Console.WriteLine("1 - атака. 2 - лечится");
        Console.WriteLine("Нажмите любую клавишу что бы продолжить...");
        Console.ReadKey();
    }

    public static void ShowShop(Player player)
    {


        Console.Clear();
        string shop;
        Console.WriteLine("----------Магазин-------");
        Console.WriteLine($"Ваши поинты: {Level.Points}");


        Console.WriteLine("\n1 - +5 урон (5 поинтов)");
        Console.WriteLine("\n2 - +5 здоровье (5 поинтов)");
        shop = Console.ReadLine();

        switch (shop)
        {
            case "1":
                if (Level.Points >= 5)
                {
                    Console.WriteLine("Куплено");
                    player.PDamage += 5;
                }
                else
                {
                    Console.WriteLine("Недостаточно поинтов");
                }
                break;

            case "2":
                if (Level.Points >= 5)
                {
                    Console.WriteLine("Куплено");
                    player.PHealth += 5;
                }
                else
                {
                    Console.WriteLine("Недостаточно поинтов");
                }
                break;

            default:
                Console.WriteLine("Такого товара нет!");
                break;
        }

        Console.ReadKey();
    }
}
