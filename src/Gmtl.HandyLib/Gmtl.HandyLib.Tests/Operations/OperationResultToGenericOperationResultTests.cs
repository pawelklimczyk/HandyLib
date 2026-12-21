using Gmtl.HandyLib.Operations;
using Xunit;

namespace Gmtl.HandyLib.Tests.Operations
{
    public class OperationResultToGenericOperationResultTests
    {
        [Fact]
        public void SuccessOperationResultShouldBeImplicitlyCastToTrue()
        {
            OperationResult<string> result = (OperationResult<string>)OperationResult.Success("test", "ok");

            Assert.True(result == true);
            Assert.Equal("test", result.Value);
            Assert.Equal("ok", result.Message);
        }

        [Fact]
        public void ErrorOperationResultShouldBeImplicitlyCastToFalse()
        {
            OperationResult<string> result = (OperationResult<string>)OperationResult.Error("test", "error");

            Assert.True(result == false);
            Assert.Equal("test", result.Value);
        }

        [Fact]
        public void SuccessFromOperationResultShouldBeConvertedToGenericOperationResult()
        {
            OperationResult baseResult = OperationResult.Success("test message");
            OperationResult<string> result = OperationResult<string>.FromOperationResult("test value", baseResult);

            Assert.True(result == true);
            Assert.Equal("test value", result.Value);
            Assert.Equal("test message", result.Message);
        }

        [Fact]
        public void ErrorFromOperationResultShouldBeConvertedToGenericOperationResult()
        {
            OperationResult baseResult = OperationResult.Error("test error message");
            OperationResult<string> result = OperationResult<string>.FromOperationResult("test value", baseResult);

            Assert.True(result == false);
            Assert.Equal("test value", result.Value);
            Assert.Equal("test error message", result.Message);
        }

        [Fact]
        public void ErrorFromOperationResultWithoutValueShouldBeConvertedToGenericOperationResult()
        {
            OperationResult baseResult = OperationResult.Error("test error message");
            OperationResult<object> result = OperationResult<object>.FromOperationResult(new object(), baseResult);

            Assert.True(result == false);
            Assert.NotNull(result.Value);
            Assert.Equal("test error message", result.Message);
        }

        [Fact]
        public void SuccessFromOperationResultWithoutValueShouldBeConvertedToGenericOperationResult()
        {
            OperationResult baseResult = OperationResult.Success("test success message");
            OperationResult<object> result = OperationResult<object>.FromOperationResult(new object(), baseResult);

            Assert.True(result == true);
            Assert.NotNull(result.Value);
            Assert.Equal("test success message", result.Message);
        }
    }
}