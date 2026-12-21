// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="RandomStringTests.cs" project="Gmtl.HandyLib.Tests" date="2015-09-20 15:59:22">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class RandomStringTests
    {
        [Fact]
        public void RandomString_shouldReturnRandomString()
        {
            //Arrange
            List<string> uniqueStringList = new List<string>();

            //Act
            for (int i = 0; i < 100; i++)
            {
                uniqueStringList.Add(HLRandomizer.RandomString.Next(10, 100));
            }

            //Assert
            Assert.Equal(uniqueStringList.Count, new HashSet<string>(uniqueStringList).Count);
        }

        [Theory]
        [InlineData(4)]
        [InlineData(16)]
        [InlineData(32)]
        public void RandomString_shouldReturnRandomStringOfSizeX(int stringLength)
        {
            //Arrange
            int itemsCount = 100;
            List<string> uniqueStringList = new List<string>();

            //Act
            for (int i = 0; i < itemsCount; i++)
            {
                uniqueStringList.Add(HLRandomizer.RandomString.NextExact(stringLength));
            }

            //Assert
            for (int i = 0; i < itemsCount; i++)
            {
                Assert.Equal(stringLength, uniqueStringList[i].Length);
            }
        }

        [Fact]
        public void RandomString_Next_withoutArguments_shouldReturnNonEmptyBoundedString()
        {
            for (int i = 0; i < 100; i++)
            {
                Assert.InRange(HLRandomizer.RandomString.Next().Length, 1, 32);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        public void RandomString_NextWithMax_shouldNotExceedMax(int max)
        {
            for (int i = 0; i < 100; i++)
            {
                Assert.InRange(HLRandomizer.RandomString.Next(max).Length, 1, max);
            }
        }

        [Fact]
        public void RandomString_shouldContainOnlyLetters()
        {
            Assert.Matches("^[a-zA-Z]+$", HLRandomizer.RandomString.NextExact(200));
        }

        [Theory]
        [InlineData(0, 5)]
        [InlineData(-1, 5)]
        [InlineData(5, 4)]
        public void RandomString_invalidLengths_shouldThrow(int min, int max)
        {
            Assert.Throws<System.ArgumentException>(() => HLRandomizer.RandomString.Next(min, max));
        }
    }
}
