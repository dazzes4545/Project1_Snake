using System;
using System.Threading;

namespace Snake
{
    static class Igra
    {
        private static Zmeika zmeika;
        private static Eda eda;
        private static int schet;

        public static void NachatIgru()
        {
            Inicializirovat();
            NarisovatGranitsy();

            bool pauza = false;
            DateTime posledneeDvizhenie = DateTime.Now;

            while (zmeika.Zhiva)
            {
                if (Console.KeyAvailable)
                {
                    var klavisha = Console.ReadKey(true).Key;

                    switch (klavisha)
                    {
                        case ConsoleKey.UpArrow:
                            if (zmeika.NapravlenieDvizheniya != Napravlenie.Vniz)
                                zmeika.NapravlenieDvizheniya = Napravlenie.Vverh;
                            break;

                        case ConsoleKey.DownArrow:
                            if (zmeika.NapravlenieDvizheniya != Napravlenie.Vverh)
                                zmeika.NapravlenieDvizheniya = Napravlenie.Vniz;
                            break;

                        case ConsoleKey.LeftArrow:
                            if (zmeika.NapravlenieDvizheniya != Napravlenie.Vpravo)
                                zmeika.NapravlenieDvizheniya = Napravlenie.Vlevo;
                            break;

                        case ConsoleKey.RightArrow:
                            if (zmeika.NapravlenieDvizheniya != Napravlenie.Vlevo)
                                zmeika.NapravlenieDvizheniya = Napravlenie.Vpravo;
                            break;

                        case ConsoleKey.P:
                            pauza = !pauza;
                            break;

                        case ConsoleKey.Escape:
                            return;
                    }
                }

                if (pauza)
                {
                    Console.SetCursorPosition(Nastroiki.Shirina / 2 - 5, Nastroiki.Vysota / 2);
                    Console.Write("П А У З А");
                    Thread.Sleep(100);
                    continue;
                }
                else
                {
                    Console.SetCursorPosition(Nastroiki.Shirina / 2 - 5, Nastroiki.Vysota / 2);
                    Console.Write("         ");
                }

                if ((DateTime.Now - posledneeDvizhenie).TotalMilliseconds >= Nastroiki.Skorost)
                {
                    StiratZmeiku();

                    zmeika.Dvigatsya();

                    if (zmeika.SelaEdu(eda.Pozitsiya))
                    {
                        schet++;
                        eda.SozdatNovuyuEdu();

                        bool edaNaZmeike;
                        do
                        {
                            edaNaZmeike = false;
                            foreach (var chast in zmeika.Telo)
                            {
                                if (eda.Pozitsiya == chast)
                                {
                                    edaNaZmeike = true;
                                    eda.SozdatNovuyuEdu();
                                    break;
                                }
                            }
                        } while (edaNaZmeike);
                    }
                    else
                    {
                        zmeika.UbratHvost();
                    }

                    zmeika.Narisovat();
                    eda.Narisovat();
                    PokazatSchet();

                    posledneeDvizhenie = DateTime.Now;
                }

                Thread.Sleep(10);
            }

            PokazatKonecIgry();
        }

        private static void Inicializirovat()
        {
            zmeika = new Zmeika();
            eda = new Eda();
            schet = 0;

            Console.Clear();
            Console.CursorVisible = false;
        }

        private static void StiratZmeiku()
        {
            foreach (var chast in zmeika.Telo)
            {
                Console.SetCursorPosition(chast.X, chast.Y);
                Console.Write(' ');
            }
        }

        private static void NarisovatGranitsy()
        {
            for (int x = 0; x < Nastroiki.Shirina; x++)
            {
                Console.SetCursorPosition(x, 0);
                Console.Write(Nastroiki.SimvolSteny);

                Console.SetCursorPosition(x, Nastroiki.Vysota - 1);
                Console.Write(Nastroiki.SimvolSteny);
            }

            for (int y = 0; y < Nastroiki.Vysota; y++)
            {
                Console.SetCursorPosition(0, y);
                Console.Write(Nastroiki.SimvolSteny);

                Console.SetCursorPosition(Nastroiki.Shirina - 1, y);
                Console.Write(Nastroiki.SimvolSteny);
            }
        }

        private static void PokazatSchet()
        {
            Console.SetCursorPosition(0, Nastroiki.Vysota);
            Console.Write($"Счет: {schet}     ");
        }

        private static void PokazatKonecIgry()
        {
            Console.SetCursorPosition(Nastroiki.Shirina / 2 - 10, Nastroiki.Vysota / 2);
            Console.Write("ИГРА ОКОНЧЕНА!");

            Console.SetCursorPosition(Nastroiki.Shirina / 2 - 15, Nastroiki.Vysota / 2 + 1);
            Console.Write($"Ваш счет: {schet}");

            Console.SetCursorPosition(Nastroiki.Shirina / 2 - 20, Nastroiki.Vysota / 2 + 3);
            Console.Write("Нажмите ENTER для новой игры");

            Console.SetCursorPosition(Nastroiki.Shirina / 2 - 20, Nastroiki.Vysota / 2 + 4);
            Console.Write("Нажмите ESC для выхода в меню");

            while (true)
            {
                var klavisha = Console.ReadKey(true).Key;

                if (klavisha == ConsoleKey.Enter)
                {
                    zmeika.Vosstanovit();
                    NachatIgru();
                    return;
                }
                else if (klavisha == ConsoleKey.Escape)
                {
                    return;
                }
            }
        }
    }
}