using System;
using System.Collections.Generic;

namespace Snake
{
    class Zmeika
    {
        public List<Pozitsiya> Telo { get; private set; }
        public Napravlenie NapravlenieDvizheniya { get; set; }
        public bool Zhiva { get; private set; }

        public Zmeika()
        {
            Telo = new List<Pozitsiya>();
            Zhiva = true;

            NachalnayaPozitsiya();
        }

        private void NachalnayaPozitsiya()
        {
            Telo.Clear();

            int nachaloX = Nastroiki.Shirina / 2;
            int nachaloY = Nastroiki.Vysota / 2;

            for (int i = 0; i < 3; i++)
            {
                Telo.Add(new Pozitsiya(nachaloX - i, nachaloY));
            }

            NapravlenieDvizheniya = Napravlenie.Vpravo;
        }

        public void Dvigatsya()
        {
            if (!Zhiva) return;

            var golova = Telo[0];

            var novayaPozitsiya = new Pozitsiya(golova.X, golova.Y);

            switch (NapravlenieDvizheniya)
            {
                case Napravlenie.Vverh:
                    novayaPozitsiya.Y--;
                    break;
                case Napravlenie.Vniz:
                    novayaPozitsiya.Y++;
                    break;
                case Napravlenie.Vlevo:
                    novayaPozitsiya.X--;
                    break;
                case Napravlenie.Vpravo:
                    novayaPozitsiya.X++;
                    break;
            }

            if (novayaPozitsiya.X <= 0)
            {
                novayaPozitsiya.X = Nastroiki.Shirina - 2;
            }
            else if (novayaPozitsiya.X >= Nastroiki.Shirina - 1)
            {
                novayaPozitsiya.X = 1;
            }
            else if (novayaPozitsiya.Y <= 0)
            {
                novayaPozitsiya.Y = Nastroiki.Vysota - 2;
            }
            else if (novayaPozitsiya.Y >= Nastroiki.Vysota - 1)
            {
                novayaPozitsiya.Y = 1;
            }

            foreach (var chast in Telo)
            {
                if (novayaPozitsiya == chast)
                {
                    Zhiva = false;
                    return;
                }
            }

            Telo.Insert(0, novayaPozitsiya);
        }

        public void UbratHvost()
        {
            Telo.RemoveAt(Telo.Count - 1);
        }

        public void Narisovat()
        {
            foreach (var chast in Telo)
            {
                Console.SetCursorPosition(chast.X, chast.Y);
                Console.Write(Nastroiki.SimvolZmei);
            }
        }

        public bool SelaEdu(Pozitsiya pozitsiyaEdy)
        {
            return Telo[0] == pozitsiyaEdy;
        }

        public void Vosstanovit()
        {
            NachalnayaPozitsiya();
            Zhiva = true;
        }
    }

    enum Napravlenie
    {
        Vverh,
        Vniz,
        Vlevo,
        Vpravo
    }
}