using Gmtl.HandyLib.Operations;
using Xunit;

namespace Gmtl.HandyLib.Tests.Operations
{
    public class OperationResultGenericInheritedTests
    {
        [Fact]
        public void CreatingCustomSuccessrOperationResultFromStaticShouldReturnThatCustomObject()
        {
            var result = OperationResult.Success<CustomOperationResult>("test success");

            Assert.True(result is CustomOperationResult);
            Assert.Equal("test success", result.Message);
            Assert.Equal(OperationStatus.Success, result.Status);
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void CreatingCustomSuccessrOperationResultWithCustomPropertyFromStaticShouldReturnThatCustomObject()
        {
            var result = OperationResult.Success<CustomOperationResult>("test success", e => e.CustomProperty = "custom message");

            Assert.True(result is CustomOperationResult);
            Assert.Equal("test success", result.Message);
            Assert.Equal(OperationStatus.Success, result.Status);
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            var resultAsCustom = result as CustomOperationResult;
            Assert.Equal("custom message", resultAsCustom.CustomProperty);
        }

        [Fact]
        public void CreatingCustomSuccessrOperationFromSuccessFactory()
        {
            var result = OperationResult.SuccessFactory<CustomOperationResult>("test success", e => e.CustomProperty = "custom message");

            Assert.True(result is CustomOperationResult);
            Assert.Equal("test success", result.Message);
            Assert.Equal(OperationStatus.Success, result.Status);
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            Assert.Equal("custom message", result.CustomProperty);
        }

        [Fact]
        public void CreatingCustomErrorOperationResultFromStaticShouldReturnThatCustomObject()
        {
            var result = OperationResult.Error<CustomOperationResult>("test error");

            Assert.True(result is CustomOperationResult);
            Assert.Equal("test error", result.Message);
            Assert.Equal(OperationStatus.Error, result.Status);
            Assert.False(result.IsSuccess);
            Assert.NotEmpty(result.Errors);
        }

        [Fact]
        public void CreatingCustomErrorOperationResultWithCustomPropertyFromStaticShouldReturnThatCustomObject()
        {
            var result = OperationResult.Error<CustomOperationResult>("test error", e => e.CustomProperty = "custom message");

            Assert.True(result is CustomOperationResult);
            Assert.Equal("test error", result.Message);
            Assert.Equal(OperationStatus.Error, result.Status);
            Assert.False(result.IsSuccess);
            Assert.NotEmpty(result.Errors);

            var resultAsCustom = result as CustomOperationResult;
            Assert.Equal("custom message", resultAsCustom.CustomProperty);
        }

        [Fact]
        public void CreatingCustomErrorOperationResultFromErrorFactory()
        {
            var result = OperationResult.ErrorFactory<CustomOperationResult>("test error", e => e.CustomProperty = "custom message");

            Assert.Equal("test error", result.Message);
            Assert.Equal(OperationStatus.Error, result.Status);
            Assert.False(result.IsSuccess);
            Assert.NotEmpty(result.Errors);

            Assert.Equal("custom message", result.CustomProperty);
        }

        internal class CustomOperationResult : OperationResult
        {
            public string CustomProperty { get; set; }
        }
    }
}