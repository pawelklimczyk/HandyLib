using Gmtl.HandyLib.Operations;
using Xunit;

namespace Gmtl.HandyLib.Tests.Operations
{
    public class OperationResultExtensionsTests
    {
        [Fact]
        public void ToOperationResult_wrapsItemInSuccessfulResult()
        {
            var result = 42.ToOperationResult();

            Assert.True(result.IsSuccess);
            Assert.Equal(42, result.Value);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void ToOperationResult_onNull_wrapsNullValue()
        {
            string item = null;

            var result = item.ToOperationResult();

            Assert.True(result.IsSuccess);
            Assert.Null(result.Value);
        }

        [Fact]
        public void ToOtherOperationResult_copiesStatusAndMessage()
        {
            var source = new SourceResult { Status = OperationStatus.Error, Message = "failed" };

            var target = source.ToOtherOperationResult<SourceResult, TargetResult>();

            Assert.IsAssignableFrom<TargetResult>(target);
            Assert.Equal(OperationStatus.Error, target.Status);
            Assert.Equal("failed", target.Message);
            Assert.False(target.IsSuccess);
        }

        [Fact]
        public void ToOtherOperationResult_copiesErrors()
        {
            var source = new SourceResult();
            source.AddError(OperationResult.GeneralError, "failed");
            source.AddError("field", "required");

            var target = source.ToOtherOperationResult<SourceResult, TargetResult>();

            Assert.Equal(2, target.Errors.Count);
            Assert.Equal("failed", target.Errors[OperationResult.GeneralError]);
            Assert.Equal("required", target.Errors["field"]);
            Assert.Equal(OperationStatus.Error, target.Status);
        }

        [Fact]
        public void ToOtherOperationResult_keepsSourceStatusEvenWhenErrorsPresent()
        {
            // Status is a public setter, so a result can carry errors yet be marked Success; the copy keeps it.
            var source = new SourceResult();
            source.AddError("warning", "minor");
            source.Status = OperationStatus.Success;

            var target = source.ToOtherOperationResult<SourceResult, TargetResult>();

            Assert.True(target.IsSuccess);
            Assert.Equal("minor", target.Errors["warning"]);
        }

        [Fact]
        public void ToOtherOperationResult_ofSuccess_isSuccess()
        {
            var source = new SourceResult { Status = OperationStatus.Success, Message = "done" };

            var target = source.ToOtherOperationResult<SourceResult, TargetResult>();

            Assert.True(target.IsSuccess);
            Assert.Equal("done", target.Message);
        }

        [Fact]
        public void GetFirstError_returnsMessageOfFirstFailedResult()
        {
            var results = new[]
            {
                OperationResult<int>.Success(1),
                OperationResult<int>.Error("first"),
                OperationResult<int>.Error("second")
            };

            Assert.Equal("first", results.GetFirstError());
        }

        [Fact]
        public void GetFirstError_whenAllSucceeded_returnsNull()
        {
            var results = new[] { OperationResult<int>.Success(1), OperationResult<int>.Success(2) };

            Assert.Null(results.GetFirstError());
        }

        [Fact]
        public void GetFirstError_onEmptyArray_returnsNull()
        {
            Assert.Null(new OperationResult<int>[0].GetFirstError());
        }

        [Fact]
        public void CombineOperationResults_allSuccessfulAndTrue_returnsSuccessTrue()
        {
            var results = new[] { OperationResult<bool>.Success(true), OperationResult<bool>.Success(true) };

            var combined = results.CombineOperationResults();

            Assert.True(combined.IsSuccess);
            Assert.True(combined.Value);
        }

        [Fact]
        public void CombineOperationResults_allSuccessfulOneFalse_returnsSuccessFalse()
        {
            var results = new[] { OperationResult<bool>.Success(true), OperationResult<bool>.Success(false) };

            var combined = results.CombineOperationResults();

            Assert.True(combined.IsSuccess);
            Assert.False(combined.Value);
        }

        [Fact]
        public void CombineOperationResults_anyFailed_returnsErrorWithFirstFailureMessage()
        {
            var results = new[]
            {
                OperationResult<bool>.Success(true),
                OperationResult<bool>.Error(true, "first failure"),
                OperationResult<bool>.Error(false, "second failure")
            };

            var combined = results.CombineOperationResults();

            Assert.False(combined.IsSuccess);
            Assert.False(combined.Value);
            Assert.Equal("first failure", combined.Message);
        }

        [Fact]
        public void CombineOperationResults_failedWithNullMessage_usesFallbackMessage()
        {
            var failed = OperationResult<bool>.Success(true);
            failed.Status = OperationStatus.Error;
            failed.Message = null;

            var combined = new[] { failed }.CombineOperationResults();

            Assert.False(combined.IsSuccess);
            Assert.Equal("Unknown error occurred.", combined.Message);
        }

        [Fact]
        public void CombineOperationResults_onEmptyArray_returnsError()
        {
            var combined = new OperationResult<bool>[0].CombineOperationResults();

            Assert.False(combined.IsSuccess);
            Assert.Equal("No operations provided.", combined.Message);
        }

        [Fact]
        public void CombineOperationResults_onNull_returnsError()
        {
            OperationResult<bool>[] results = null;

            var combined = results.CombineOperationResults();

            Assert.False(combined.IsSuccess);
            Assert.Equal("No operations provided.", combined.Message);
        }

        public class SourceResult : OperationResult
        {
        }

        public class TargetResult : OperationResult
        {
        }
    }
}
