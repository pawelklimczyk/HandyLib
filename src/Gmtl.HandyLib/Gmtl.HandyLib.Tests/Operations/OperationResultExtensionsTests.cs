using Gmtl.HandyLib.Operations;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests.Operations
{
    [TestFixture]
    public class OperationResultExtensionsTests
    {
        [Test]
        public void ToOperationResult_wrapsItemInSuccessfulResult()
        {
            var result = 42.ToOperationResult();

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(42, result.Value);
            Assert.IsEmpty(result.Errors);
        }

        [Test]
        public void ToOperationResult_onNull_wrapsNullValue()
        {
            string item = null;

            var result = item.ToOperationResult();

            Assert.IsTrue(result.IsSuccess);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void ToOtherOperationResult_copiesStatusAndMessage()
        {
            var source = new SourceResult { Status = OperationStatus.Error, Message = "failed" };

            var target = source.ToOtherOperationResult<SourceResult, TargetResult>();

            Assert.IsInstanceOf<TargetResult>(target);
            Assert.AreEqual(OperationStatus.Error, target.Status);
            Assert.AreEqual("failed", target.Message);
            Assert.IsFalse(target.IsSuccess);
        }

        [Test]
        public void ToOtherOperationResult_copiesErrors()
        {
            var source = new SourceResult();
            source.AddError(OperationResult.GeneralError, "failed");
            source.AddError("field", "required");

            var target = source.ToOtherOperationResult<SourceResult, TargetResult>();

            Assert.AreEqual(2, target.Errors.Count);
            Assert.AreEqual("failed", target.Errors[OperationResult.GeneralError]);
            Assert.AreEqual("required", target.Errors["field"]);
            Assert.AreEqual(OperationStatus.Error, target.Status);
        }

        [Test]
        public void ToOtherOperationResult_keepsSourceStatusEvenWhenErrorsPresent()
        {
            // Status is a public setter, so a result can carry errors yet be marked Success; the copy keeps it.
            var source = new SourceResult();
            source.AddError("warning", "minor");
            source.Status = OperationStatus.Success;

            var target = source.ToOtherOperationResult<SourceResult, TargetResult>();

            Assert.IsTrue(target.IsSuccess);
            Assert.AreEqual("minor", target.Errors["warning"]);
        }

        [Test]
        public void ToOtherOperationResult_ofSuccess_isSuccess()
        {
            var source = new SourceResult { Status = OperationStatus.Success, Message = "done" };

            var target = source.ToOtherOperationResult<SourceResult, TargetResult>();

            Assert.IsTrue(target.IsSuccess);
            Assert.AreEqual("done", target.Message);
        }

        [Test]
        public void GetFirstError_returnsMessageOfFirstFailedResult()
        {
            var results = new[]
            {
                OperationResult<int>.Success(1),
                OperationResult<int>.Error("first"),
                OperationResult<int>.Error("second")
            };

            Assert.AreEqual("first", results.GetFirstError());
        }

        [Test]
        public void GetFirstError_whenAllSucceeded_returnsNull()
        {
            var results = new[] { OperationResult<int>.Success(1), OperationResult<int>.Success(2) };

            Assert.IsNull(results.GetFirstError());
        }

        [Test]
        public void GetFirstError_onEmptyArray_returnsNull()
        {
            Assert.IsNull(new OperationResult<int>[0].GetFirstError());
        }

        [Test]
        public void CombineOperationResults_allSuccessfulAndTrue_returnsSuccessTrue()
        {
            var results = new[] { OperationResult<bool>.Success(true), OperationResult<bool>.Success(true) };

            var combined = results.CombineOperationResults();

            Assert.IsTrue(combined.IsSuccess);
            Assert.IsTrue(combined.Value);
        }

        [Test]
        public void CombineOperationResults_allSuccessfulOneFalse_returnsSuccessFalse()
        {
            var results = new[] { OperationResult<bool>.Success(true), OperationResult<bool>.Success(false) };

            var combined = results.CombineOperationResults();

            Assert.IsTrue(combined.IsSuccess);
            Assert.IsFalse(combined.Value);
        }

        [Test]
        public void CombineOperationResults_anyFailed_returnsErrorWithFirstFailureMessage()
        {
            var results = new[]
            {
                OperationResult<bool>.Success(true),
                OperationResult<bool>.Error(true, "first failure"),
                OperationResult<bool>.Error(false, "second failure")
            };

            var combined = results.CombineOperationResults();

            Assert.IsFalse(combined.IsSuccess);
            Assert.IsFalse(combined.Value);
            Assert.AreEqual("first failure", combined.Message);
        }

        [Test]
        public void CombineOperationResults_failedWithNullMessage_usesFallbackMessage()
        {
            var failed = OperationResult<bool>.Success(true);
            failed.Status = OperationStatus.Error;
            failed.Message = null;

            var combined = new[] { failed }.CombineOperationResults();

            Assert.IsFalse(combined.IsSuccess);
            Assert.AreEqual("Unknown error occurred.", combined.Message);
        }

        [Test]
        public void CombineOperationResults_onEmptyArray_returnsError()
        {
            var combined = new OperationResult<bool>[0].CombineOperationResults();

            Assert.IsFalse(combined.IsSuccess);
            Assert.AreEqual("No operations provided.", combined.Message);
        }

        [Test]
        public void CombineOperationResults_onNull_returnsError()
        {
            OperationResult<bool>[] results = null;

            var combined = results.CombineOperationResults();

            Assert.IsFalse(combined.IsSuccess);
            Assert.AreEqual("No operations provided.", combined.Message);
        }

        public class SourceResult : OperationResult
        {
        }

        public class TargetResult : OperationResult
        {
        }
    }
}
