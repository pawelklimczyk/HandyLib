using Gmtl.HandyLib.Operations;
using Xunit;
using System;
using System.Text.Json;

namespace Gmtl.HandyLib.Tests.Operations
{
    public class OperationResultGenericsTests
    {
        [Fact]
        public void SuccessOperationResultShouldBeImplicitlyCastToTrue()
        {
            OperationResult<string> result = OperationResult<string>.Success("test");

            Assert.True(result == true);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void ErrorOperationResultShouldBeImplicitlyCastToFalse()
        {
            var randomErrorMessage = Guid.NewGuid().ToString();
            OperationResult<string> result = OperationResult<string>.Error(randomErrorMessage);

            Assert.True(result == false);
        }
        
        [Fact]
        public void ErrorOperationResultShouldPopulateErrorList()
        {
            var randomErrorMessage = Guid.NewGuid().ToString();
            OperationResult<string> result = OperationResult<string>.Error(randomErrorMessage);

            Assert.Single(result.Errors);
            Assert.True(result.Errors.ContainsKey(OperationResult.GeneralError));
            Assert.Equal(randomErrorMessage, result.Errors[OperationResult.GeneralError]);
        }

        [Fact]
        public void OperationShouldBeReturnedAsJsonString()
        {
            string result = OperationResult<string>.Error("test value", "test message").AsJson();

            var jsonDocument = EnsureValidJson(result);
            Assert.Contains("false", result);
            Assert.Contains("test message", result);
            Assert.Contains("test value", result);
        }

        [Fact]
        public void OperationShouldBeReturnedAsJsonInt()
        {
            string result = OperationResult<int>.Error(123, "test message").AsJson();

            var jsonDocument = EnsureValidJson(result);
            Assert.Contains("false", result);
            Assert.Contains("test message", result);
            Assert.Contains("123", result);
        }

        [Fact]
        public void OperationShouldBeReturnedAsJsonStringWithAComplexObject()
        {
            var jsonObj = "{\"field1\":\"value1\", \"field2\":\"value2\"}";
            string result = OperationResult<object>.Error(jsonObj, "test").AsJson();

            var jsonDocument = EnsureValidJson(result);
            Assert.Contains("false", result);
            Assert.Contains("value1", result);
            Assert.Contains("value2", result);
        }

        [Fact]
        public void OperationShouldBeReturnedAsJsonStringWithAComplexObjectProvidedAsParam()
        {
            var jsonObj = "{\"field1-edited\":\"value1\", \"field2-edited\":\"value2\"}";
            string result = OperationResult<object>.Error(jsonObj, "test").AsJson();

            var jsonDocument = EnsureValidJson(result);
            Assert.Contains("false", result);
            Assert.Contains("test", result);
            Assert.Contains(jsonObj, result);
            Assert.DoesNotContain("\"{", result);
        }

        // AsJson is [Obsolete]: these only pin its existing output for the branches not covered above.
        [Fact]
        public void AsJson_Success_ShouldReportStatusTrue()
        {
            string result = OperationResult<int>.Success(1).AsJson();

            EnsureValidJson(result);
            Assert.Contains("\"status\":\"true\"", result);
        }

        [Fact]
        public void AsJson_NullOrBlankMessage_ShouldWriteEmptyMessage()
        {
            string nullMessage = OperationResult<int>.Success(1, null).AsJson();
            string blankMessage = OperationResult<int>.Success(1, "   ").AsJson();

            Assert.Contains("\"message\":\"\"", nullMessage);
            Assert.Contains("\"message\":\"\"", blankMessage);
        }

        [Fact]
        public void AsJson_NullStringValue_ShouldWriteEmptyString()
        {
            string result = OperationResult<string>.Success(null, "OK").AsJson();

            EnsureValidJson(result);
            Assert.Contains("\"data\":\"\"", result);
        }

        [Fact]
        public void AsJson_NullObjectValue_ShouldWriteEmptyObject()
        {
            string result = OperationResult<object>.Success(null, "OK").AsJson();

            EnsureValidJson(result);
            Assert.Contains("\"data\":{}", result);
        }

        [Fact]
        public void AsJson_ObjectNotStartingWithBrace_ShouldBeWrappedInBraces()
        {
            string result = OperationResult<object>.Success("\"field\":1", "OK").AsJson();

            EnsureValidJson(result);
            Assert.Contains("\"data\":{\"field\":1}", result);
        }

        [Fact]
        public void AsJson_WithErrors_ShouldListThem()
        {
            var operationResult = OperationResult<int>.Error(1, "failed");
            operationResult.AddError("field", "is required");

            string result = operationResult.AsJson();

            EnsureValidJson(result);
            Assert.Contains("\"errors\": [", result);
            Assert.Contains("{\"field\":\"is required\"}", result);
        }

        private JsonDocument EnsureValidJson(string result)
        {
            try
            {
                return JsonDocument.Parse(result);

            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
                throw;
            }
        }
    }
}