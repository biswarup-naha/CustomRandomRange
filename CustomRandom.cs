namespace CustomRandomRange
{
    public static class CustomRandom
    {
        public static int Generate()
        {
            return Guid.NewGuid().GetHashCode();
        }

        public static long Generate(long min, long max)
        {
            long randomPart = DateTime.Now.Ticks % (max - min);
            return randomPart + min;
        }

        public static int Generate(int min, int max)
        {
            long randomPart = DateTime.Now.Ticks % (max - min);
            return (int)randomPart + min;
        }
        public static float Generate(float min, float max)
        {
            long randomPart = DateTime.Now.Ticks % (long)(max - min);
            return randomPart + min;
        }
        public static double Generate(double min, double max)
        {
            long randomPart = DateTime.Now.Ticks % (long)(max - min);
            return randomPart + min;
        }
    }
}
