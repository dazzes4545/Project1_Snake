namespace Snake
{
    class Pozitsiya
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Pozitsiya(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static bool operator ==(Pozitsiya a, Pozitsiya b)
        {
            return a.X == b.X && a.Y == b.Y;
        }

        public static bool operator !=(Pozitsiya a, Pozitsiya b)
        {
            return !(a == b);
        }
    }
}