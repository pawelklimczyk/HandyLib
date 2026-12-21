using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Gmtl.HandyLib.Tests;

[TestFixture]
public class HLHashTests
{
    [TestCaseSource(nameof(TestCases))]
    public void HLHash_hasingSameInput_shouldReturnOtherHash(string input)
    {
        string hash1 = HLHash.ComputeHash(input);
        string hash2 = HLHash.ComputeHash(input);

        Assert.AreNotEqual(hash1, hash2);
    }

    [TestCaseSource(nameof(TestCases))]
    public void HLHash_providingSameInputAndSameSalt_shouldGenerateSameHash(string input)
    {
        byte[] salt1 = Encoding.UTF8.GetBytes("salt1-16-bytes!"); // >= 8 bytes: required on .NET Framework / Core 3.1

        string hash1 = HLHash.ComputeHashWithSalt(input, salt1);
        string hash2 = HLHash.ComputeHashWithSalt(input, salt1);

        Assert.AreEqual(hash1, hash2);
    }

    [TestCaseSource(nameof(TestCases))]
    public void HLHash_forProvidedInputAndHash_validationShouldBeTrue(string input)
    {
        string hash = HLHash.ComputeHash(input);

        bool isTheSamePassword = HLHash.ValidateHash(hash, input);

        Assert.IsTrue(isTheSamePassword);
    }

    [TestCaseSource(nameof(TestCases))]
    public void HLHash_forProvidedInputAndHash_validationShouldBeFalse(string input)
    {
        string hash1 = HLHash.ComputeHash(input);

        bool isTheSamePassword = HLHash.ValidateHash(hash1, "otherInput");

        Assert.IsFalse(isTheSamePassword);
    }

    [Test]
    public void HLHash_forNullInput_computeHashShouldThrowArgumentNullException()
    {
        string input = null;

        Assert.Throws<ArgumentNullException>(() => HLHash.ComputeHash(input));
    }

    [Test]
    public void HLHash_saltOfExactlyEightBytes_validationShouldBeTrue()
    {
        byte[] salt = { 1, 2, 3, 4, 5, 6, 7, 8 };
        string hash = Convert.ToBase64String(salt) + ":" + HLHash.ComputeHashWithSalt("test", salt);

        Assert.IsTrue(HLHash.ValidateHash(hash, "test"));
    }

    [Test]
    public void HLHash_saltShorterThanEightBytes_validationShouldBeFalse()
    {
        string hash = Convert.ToBase64String(new byte[7]) + ":" + Convert.ToBase64String(new byte[32]);

        Assert.IsFalse(HLHash.ValidateHash(hash, "test"));
    }

    [TestCase(31)]
    [TestCase(33)]
    public void HLHash_hashPartOfWrongLength_validationShouldBeFalse(int hashLength)
    {
        byte[] salt = new byte[32];
        byte[] validHash = Convert.FromBase64String(HLHash.ComputeHashWithSalt("test", salt));
        byte[] resized = new byte[hashLength];
        Array.Copy(validHash, resized, Math.Min(validHash.Length, hashLength));

        Assert.IsFalse(HLHash.ValidateHash(Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(resized), "test"));
    }

    private static IEnumerable<string> TestCases()
    {
        yield return "test";
        yield return "test2";
        yield return "!@#$%^&*()_+{}[]|\"':;<>,.?/~";
        yield return "";
        yield return "a";
        yield return new string('a', 1000);
    }
}
