using System;

namespace Snake
{
    class Eda
    {
        public Pozitsiya Pozitsiya { get; private set; }
        private Random random;

        public Eda()
        {
            random = new Random();
            Pozitsiya = new Pozitsiya(0, 0);
            SozdatNovuyuEdu();
        }

        public void SozdatNovuyuEdu()
        {
            int x = random.Next(1, Nastroiki.Shirina - 1);
            int y = random.Next(1, Nastroiki.Vysota - 1);

            Pozitsiya = new Pozitsiya(x, y);
        }

        public void Narisovat()
        {
            Console.SetCursorPosition(Pozitsiya.X, Pozitsiya.Y);
            Console.Write(Nastroiki.SimvolEdy);
        }
    }
}