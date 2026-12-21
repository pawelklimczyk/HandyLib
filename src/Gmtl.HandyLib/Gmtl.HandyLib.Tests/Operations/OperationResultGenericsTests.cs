using Gmtl.HandyLib.Operations;
using NUnit.Framework;
using System;
using System.Text.Json;

namespace Gmtl.HandyLib.Tests.Operations
{
    [TestFixture]
    public class OperationResultGenericsTests
    {
        [Test]
        public void SuccessOperationResultShouldBeImplicitlyCastToTrue()
        {
            OperationResult<string> result = OperationResult<string>.Success("test");

            Assert.That(result == true, Is.EqualTo(true));
            Assert.That(result.Errors.Count, Is.EqualTo(0));
        }

        [Test]
        public void ErrorOperationResultShouldBeImplicitlyCastToFalse()
        {
            var randomErrorMessage = Guid.NewGuid().ToString();
            OperationResult<string> result = OperationResult<string>.Error(randomErrorMessage);

            Assert.That(result == false, Is.EqualTo(true));
        }
        
        [Test]
        public void ErrorOperationResultShouldPopulateErrorList()
        {
            var randomErrorMessage = Guid.NewGuid().ToString();
            OperationResult<string> result = OperationResult<string>.Error(randomErrorMessage);

            Assert.That(result.Errors.Count, Is.EqualTo(1));
            Assert.That(result.Errors.ContainsKey(OperationResult.GeneralError), Is.True);
            Assert.That(result.Errors[OperationResult.GeneralError], Is.EqualTo(randomErrorMessage));
        }

        [Test]
        public void OperationShouldBeReturnedAsJsonString()
        {
            string result = OperationResult<string>.Error("test value", "test message").AsJson();

            var jsonDocument = EnsureValidJson(result);
            Assert.That(result, Contains.Substring("false"));
            Assert.That(result, Contains.Substring("test message"));
            Assert.That(result, Contains.Substring("test value"));
        }

        [Test]
        public void OperationShouldBeReturnedAsJsonInt()
        {
            string result = OperationResult<int>.Error(123, "test message").AsJson();

            var jsonDocument = EnsureValidJson(result);
            Assert.That(result, Contains.Substring("false"));
            Assert.That(result, Contains.Substring("test message"));
            Assert.That(result, Contains.Substring("123"));
        }

        [Test]
        public void OperationShouldBeReturnedAsJsonStringWithAComplexObject()
        {
            var jsonObj = "{\"field1\":\"value1\", \"field2\":\"value2\"}";
            string result = OperationResult<object>.Error(jsonObj, "test").AsJson();

            var jsonDocument = EnsureValidJson(result);
            Assert.That(result, Contains.Substring("false"));
            Assert.That(result, Contains.Substring("value1"));
            Assert.That(result, Contains.Substring("value2"));
        }

        [Test]
        public void OperationShouldBeReturnedAsJsonStringWithAComplexObjectProvidedAsParam()
        {
            var jsonObj = "{\"field1-edited\":\"value1\", \"field2-edited\":\"value2\"}";
            string result = OperationResult<object>.Error(jsonObj, "test").AsJson();

            var jsonDocument = EnsureValidJson(result);
            Assert.That(result, Contains.Substring("false"));
            Assert.That(result, Contains.Substring("test"));
            Assert.That(result, Contains.Substring(jsonObj));
            Assert.That(result, !Contains.Substring("\"{"));
        }

        // AsJson is [Obsolete]: these only pin its existing output for the branches not covered above.
        [Test]
        public void AsJson_Success_ShouldReportStatusTrue()
        {
            string result = OperationResult<int>.Success(1).AsJson();

            EnsureValidJson(result);
            StringAssert.Contains("\"status\":\"true\"", result);
        }

        [Test]
        public void AsJson_NullOrBlankMessage_ShouldWriteEmptyMessage()
        {
            string nullMessage = OperationResult<int>.Success(1, null).AsJson();
            string blankMessage = OperationResult<int>.Success(1, "   ").AsJson();

            StringAssert.Contains("\"message\":\"\"", nullMessage);
            StringAssert.Contains("\"message\":\"\"", blankMessage);
        }

        [Test]
        public void AsJson_NullStringValue_ShouldWriteEmptyString()
        {
            string result = OperationResult<string>.Success(null, "OK").AsJson();

            EnsureValidJson(result);
            StringAssert.Contains("\"data\":\"\"", result);
        }

        [Test]
        public void AsJson_NullObjectValue_ShouldWriteEmptyObject()
        {
            string result = OperationResult<object>.Success(null, "OK").AsJson();

            EnsureValidJson(result);
            StringAssert.Contains("\"data\":{}", result);
        }

        [Test]
        public void AsJson_ObjectNotStartingWithBrace_ShouldBeWrappedInBraces()
        {
            string result = OperationResult<object>.Success("\"field\":1", "OK").AsJson();

            EnsureValidJson(result);
            StringAssert.Contains("\"data\":{\"field\":1}", result);
        }

        [Test]
        public void AsJson_WithErrors_ShouldListThem()
        {
            var operationResult = OperationResult<int>.Error(1, "failed");
            operationResult.AddError("field", "is required");

            string result = operationResult.AsJson();

            EnsureValidJson(result);
            StringAssert.Contains("\"errors\": [", result);
            StringAssert.Contains("{\"field\":\"is required\"}", result);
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