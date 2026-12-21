using Gmtl.HandyLib.Operations;
using Xunit;
using System;
using System.Collections.Generic;

namespace Gmtl.HandyLib.Tests.Operations
{
    public class OperationResultExtendedTests
    {
        [Fact]
        public void AddError_ShouldUpdateStatusToError()
        {
            var result = new OperationResult();

            result.AddError("TestKey", "Test error message");

            Assert.Equal(OperationStatus.Error, result.Status);
            Assert.True(result.Errors.ContainsKey("TestKey"));
            Assert.Equal("Test error message", result.Errors["TestKey"]);
        }

        [Fact]
        public void AddErrors_ShouldAddMultipleErrors()
        {
            var result = new OperationResult();
            var errors = new Dictionary<string, string>
            {
                { "Error1", "First error" },
                { "Error2", "Second error" }
            };

            result.AddErrors(errors);

            Assert.Equal(2, result.Errors.Count);
            Assert.Equal("First error", result.Errors["Error1"]);
            Assert.Equal("Second error", result.Errors["Error2"]);
        }

        [Fact]
        public void FromBool_ShouldReturnCorrectOperationResult()
        {
            var successResult = OperationResult.FromBool(true, "Success", "Error");
            var errorResult = OperationResult.FromBool(false, "Success", "Error");

            Assert.True(successResult.IsSuccess);
            Assert.Equal("Success", successResult.Message);

            Assert.False(errorResult.IsSuccess);
            Assert.Equal("Error", errorResult.Message);
        }

        [Fact]
        public void GenericSuccess_ShouldSetCorrectValue()
        {
            var result = OperationResult<string>.Success("TestValue", "Success message");

            Assert.True(result.IsSuccess);
            Assert.Equal("TestValue", result.Value);
            Assert.Equal("Success message", result.Message);
        }

        [Fact]
        public void GenericError_ShouldSetCorrectValueAndMessage()
        {
            var result = OperationResult<string>.Error("TestValue", "Error message");

            Assert.False(result.IsSuccess);
            Assert.Equal("TestValue", result.Value);
            Assert.Equal("Error message", result.Message);
        }

        [Fact]
        public void CombineOperationResults_ShouldReturnCombinedResult()
        {
            var operations = new[]
            {
                OperationResult<bool>.Success(true),
                OperationResult<bool>.Success(false),
                OperationResult<bool>.Error(false, "Error occurred")
            };

            var combinedResult = operations.CombineOperationResults();

            Assert.False(combinedResult.IsSuccess);
            Assert.Equal("Error occurred", combinedResult.Message);
        }
    }
}