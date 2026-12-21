// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="RandomStringTests.cs" project="Gmtl.HandyLib.Tests" date="2015-09-20 15:59:22">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests
{
    [TestFixture]
    public class RandomStringTests
    {
        [Test]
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
            Assert.That(uniqueStringList, Is.Unique);
        }

        [TestCase(4)]
        [TestCase(16)]
        [TestCase(32)]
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
                Assert.That(uniqueStringList[i].Length, Is.EqualTo(stringLength));
            }
        }

        [Test]
        public void RandomString_Next_withoutArguments_shouldReturnNonEmptyBoundedString()
        {
            for (int i = 0; i < 100; i++)
            {
                Assert.That(HLRandomizer.RandomString.Next().Length, Is.InRange(1, 32));
            }
        }

        [TestCase(1)]
        [TestCase(5)]
        public void RandomString_NextWithMax_shouldNotExceedMax(int max)
        {
            for (int i = 0; i < 100; i++)
            {
                Assert.That(HLRandomizer.RandomString.Next(max).Length, Is.InRange(1, max));
            }
        }

        [Test]
        public void RandomString_shouldContainOnlyLetters()
        {
            Assert.That(HLRandomizer.RandomString.NextExact(200), Does.Match("^[a-zA-Z]+$"));
        }

        [TestCase(0, 5)]
        [TestCase(-1, 5)]
        [TestCase(5, 4)]
        public void RandomString_invalidLengths_shouldThrow(int min, int max)
        {
            Assert.Throws<System.ArgumentException>(() => HLRandomizer.RandomString.Next(min, max));
        }
    }
}
