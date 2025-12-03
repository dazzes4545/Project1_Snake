using System;

namespace Snake
{
    static class ZagruzochnyiEkran
    {
        public static void Pokazat()
        {
            Console.Clear();

            Console.WriteLine("ИГРА 'ЗМЕЙКА'\n");

            Console.WriteLine("Cложность:\n1 - Легко:\n2 - Средне:\n3 - Сложно:\n");

            Console.WriteLine("Управление:\nСтрелки - движение\nP - пауза\nEsc - выход в меню\n");


            Console.WriteLine("Нажмите ENTER для начала игры\nИли ESC для выхода из игры");

            while (true)
            {
                var nazhatie = Console.ReadKey(true).Key;

                if (nazhatie == ConsoleKey.Enter)
                {
                    Console.Clear();
                    return;
                }
                else if (nazhatie == ConsoleKey.Escape)
                {
                    Environment.Exit(0);
                }
                else if (nazhatie >= ConsoleKey.D1 && nazhatie <= ConsoleKey.D3)
                {
                    switch (nazhatie)
                    {
                        case ConsoleKey.D1:
                            Nastroiki.Skorost = 150;
                            break;
                        case ConsoleKey.D2:
                            Nastroiki.Skorost = 100;
                            break;
                        case ConsoleKey.D3:
                            Nastroiki.Skorost = 50;
                            break;
                    }

                    Console.Clear();
                    return;
                }
            }
        }
    }
}