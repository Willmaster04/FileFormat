namespace Demo.WVector
{
   public class WVector(int x, int y)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;

        public static WVector operator +(WVector a, WVector b)
        {
            return new WVector(a.X + b.X, a.Y + b.Y);
        }
    } 
}
