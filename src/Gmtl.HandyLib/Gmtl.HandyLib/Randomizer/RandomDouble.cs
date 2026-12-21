// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="RandomDouble.cs" project="Gmtl.HandyLib" date="2015-10-06 20:14">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System;

namespace Gmtl.HandyLib.Randomizer
{
    internal class RandomDouble : IRandomDouble
    {
        private static readonly System.Random sharedRandom = new System.Random();
        private const int defaultPrecision = 5;

        private readonly System.Random random;

        public RandomDouble() : this(sharedRandom)
        {
        }

        internal RandomDouble(System.Random random)
        {
            this.random = random;
        }

        public double Next()
        {
            return Next(0, 1, defaultPrecision);
        }

        public double Next(int precision)
        {
            return Next(0, int.MaxValue, precision);
        }

        public double Next(double max, int precision)
        {
            return Next(0, max, precision);
        }
        
        public double Next(double min, double max)
        {
            return Next(min, max, 0);
        }

        public double Next(double min, double max, int precision)
        {
            return NextDouble(min, max, precision);
        }

        public int Next(int min, int max)
        {
            return NextInt(min, max);
        }

        private double NextDouble(double min, double max, int precision)
        {
            if (min >= max) throw new ArgumentException("min must be lesser then max");

            double value = Math.Round(random.NextDouble() * (max - min) + min, precision);

            // Rounding can push the value just outside [min, max]; clamp it back.
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private int NextInt(int min, int max)
        {
            if (min >= max) throw new ArgumentException("min must be lesser then max");
            return random.Next(min, max);
        }
    }
}