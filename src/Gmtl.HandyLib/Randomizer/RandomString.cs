// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="RandomString.cs" project="Gmtl.HandyLib" date="2015-09-25 18:26:10">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System;
using System.Text;

namespace Gmtl.HandyLib.Randomizer
{
    internal class RandomString : IRandomString
    {
        private static readonly System.Random sharedRandom = new System.Random((int)DateTime.Now.Ticks);
        private static string lowerCaseLetters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static readonly int lettersCount;

        /// <summary>Longest string Next() (no arguments) returns.</summary>
        internal const int DefaultMaxLength = 32;

        private readonly System.Random random;

        static RandomString()
        {
            lettersCount = lowerCaseLetters.Length;
        }

        public RandomString() : this(sharedRandom)
        {
        }

        internal RandomString(System.Random random)
        {
            this.random = random;
        }

        public string Next()
        {
            return Next(1, DefaultMaxLength);
        }

        public string Next(int max)
        {
            return Next(1, max);
        }

        public string NextExact(int exactStringLength)
        {
            return Next(exactStringLength, exactStringLength);
        }

        public string Next(int min, int max)
        {
            CheckContractInput(min, max);

            StringBuilder builder = new StringBuilder();

            // System.Random is not thread-safe and this one is shared by every instance: serialize the draws.
            lock (random)
            {
                int length = random.Next(min, max + 1);
                for (int i = 0; i < length; i++)
                {
                    builder.Append(lowerCaseLetters[random.Next(lettersCount)]);
                }
            }

            return builder.ToString();
        }

        private void CheckContractInput(int min, int max)
        {
            if (min < 1)
            {
                throw new ArgumentException("'min' must be greater then 0", "min");
            }

            if (max < min)
            {
                throw new ArgumentException("'max' must be must be greater or equal to 'min'");
            }
        }
    }
}