// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLPhoneValidatorTests.cs" project="Gmtl.HandyLib.Tests" date="2025-12-15 18:29">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------


using Xunit;
using System;

namespace Gmtl.HandyLib.Tests
{
    public class HLAssertTests
    {
        #region String overload tests

        [Fact]
        public void AssertArgument_String_ParamNameNull_ThrowsArgumentNullExceptionForParamName()
        {
            // paramName is null -> method should throw ArgumentNullException for the paramName parameter itself
            var ex = Assert.Throws<ArgumentNullException>(() => HLAssert.AssertArgument("value", null));
            Assert.Equal("paramName", ex.ParamName);
        }

        [Fact]
        public void AssertArgument_String_ArgumentNull_ThrowsArgumentNullException_WithProvidedParamName()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => HLAssert.AssertArgument((string)null, "myParam"));
            Assert.Equal("myParam", ex.ParamName);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void AssertArgument_String_EmptyOrWhitespace_ThrowsArgumentException_WithProvidedParamName(string input)
        {
            var ex = Assert.Throws<ArgumentException>(() => HLAssert.AssertArgument(input, "p"));
            Assert.Equal("p", ex.ParamName);
            Assert.Contains("empty or whitespace", ex.Message.ToLowerInvariant());
        }

        [Fact]
        public void AssertArgument_String_Valid_DoesNotThrow()
        {
            Assert.Null(Record.Exception(() => HLAssert.AssertArgument("valid", "p")));
        }

        [Fact]
        public void AssertArgument_String_EmptyParamName_AllowsEmptyParamNameAndUsesItInException()
        {
            // paramName is empty string - method only checks for null, so empty is allowed.
            var ex = Assert.Throws<ArgumentNullException>(() => HLAssert.AssertArgument((string)null, string.Empty));
            Assert.Equal(string.Empty, ex.ParamName);
        }

        #endregion

        #region Object overload tests

        [Fact]
        public void AssertArgument_Object_ParamNameNull_ThrowsArgumentNullExceptionForParamName()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => HLAssert.AssertArgument((object)null, null));
            Assert.Equal("paramName", ex.ParamName);
        }

        [Fact]
        public void AssertArgument_Object_ArgumentNull_ThrowsArgumentNullException_WithProvidedParamName()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => HLAssert.AssertArgument((object)null, "objParam"));
            Assert.Equal("objParam", ex.ParamName);
        }

        [Fact]
        public void AssertArgument_Object_NotNull_DoesNotThrow()
        {
            Assert.Null(Record.Exception(() => HLAssert.AssertArgument(new object(), "objParam")));
        }

        [Fact]
        public void AssertArgument_Object_EmptyParamName_AllowsEmptyParamNameAndUsesItInException()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => HLAssert.AssertArgument((object)null, string.Empty));
            Assert.Equal(string.Empty, ex.ParamName);
        }

        #endregion

        #region Overload resolution and ambiguity checks

        [Fact]
        public void AssertArgument_NullCastToString_InvokesStringOverload()
        {
            // Explicit cast to string should call the string overload and therefore throw with provided param name
            var ex = Assert.Throws<ArgumentNullException>(() => HLAssert.AssertArgument((string)null, "sParam"));
            Assert.Equal("sParam", ex.ParamName);
        }

        [Fact]
        public void AssertArgument_NullCastToObject_InvokesObjectOverload()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => HLAssert.AssertArgument((object)null, "oParam"));
            Assert.Equal("oParam", ex.ParamName);
        }

        #endregion

    }
}
