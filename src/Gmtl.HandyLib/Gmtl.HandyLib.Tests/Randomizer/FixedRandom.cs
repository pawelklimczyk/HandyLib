using System;

namespace Gmtl.HandyLib.Tests.Randomizer
{
    /// <summary>
    /// A System.Random that returns fixed values, to drive the randomizers into edge cases on demand.
    /// </summary>
    internal class FixedRandom : Random
    {
        private readonly int _next;
        private readonly double _nextDouble;

        /// <param name="next">Returned by Next().</param>
        /// <param name="nextDouble">Returned by NextDouble().</param>
        public FixedRandom(int next = 0, double nextDouble = 0)
        {
            _next = next;
            _nextDouble = nextDouble;
        }

        public override int Next() => _next;

        // The largest allowed value: drives a length draw to its maximum.
        public override int Next(int minValue, int maxValue) => maxValue > minValue ? maxValue - 1 : minValue;

        public override int Next(int maxValue) => 0;

        public override double NextDouble() => _nextDouble;
    }
}
