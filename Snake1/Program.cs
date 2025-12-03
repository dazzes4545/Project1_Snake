using System;

namespace Snake
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Змейка";
            Console.CursorVisible = false;

            while (true)
            {
                ZagruzochnyiEkran.Pokazat();
                Igra.NachatIgru();
            }
        }
    }
}
