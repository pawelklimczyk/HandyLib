using Gmtl.HandyLib.Operations;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests.Operations
{
    [TestFixture]
    public class OperationCreateFromResultTests
    {
        [Test]
        public void CreateFromSuccessResult_executeReturnsItAndRunsSuccessCallbacks()
        {
            var given = OperationResult<int>.Success(5, "done");
            bool successCalled = false, errorCalled = false, alwaysCalled = false;

            var operation = Operation<int>.Create(given)
                .IfSuccess(() => successCalled = true)
                .IfError(() => errorCalled = true)
                .Always(() => alwaysCalled = true);
            var result = operation.Execute();

            Assert.AreSame(given, result);
            Assert.AreEqual("done", operation.SuccessMsg);
            Assert.IsNull(operation.ErrorMsg);
            Assert.IsTrue(successCalled);
            Assert.IsFalse(errorCalled);
            Assert.IsTrue(alwaysCalled);
        }

        [Test]
        public void CreateFromErrorResult_executeReturnsItAndRunsErrorCallbacks()
        {
            var given = OperationResult<int>.Error(0, "failed");
            given.AddError("field", "required");
            bool successCalled = false, errorCalled = false;

            var operation = Operation<int>.Create(given)
                .IfSuccess(() => successCalled = true)
                .IfError(() => errorCalled = true);
            var result = operation.Execute();

            Assert.AreSame(given, result);
            Assert.AreEqual(OperationResult.GeneralError + ": failed, field: required", operation.ErrorMsg);
            Assert.IsNull(operation.SuccessMsg);
            Assert.IsFalse(successCalled);
            Assert.IsTrue(errorCalled);
        }

        [Test]
        public void CreateFromNullResult_throwsArgumentNullException()
        {
            var exception = Assert.Throws<System.ArgumentNullException>(() => Operation<int>.Create((OperationResult<int>)null));

            Assert.AreEqual("result", exception.ParamName);
        }

        [Test]
        public void Execute_whenFuncReturnsNull_returnsErrorWithErrorMsg()
        {
            var operation = Operation<int>.Create(() => (OperationResult<int>)null, errorMsg: "no result");

            var result = operation.Execute();

            Assert.IsNotNull(result);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("no result", result.Message);
            Assert.AreEqual("no result", result.Errors[OperationResult.GeneralError]);
        }

        [Test]
        public void Execute_whenFuncReturnsNull_runsErrorAndAlwaysCallbacks()
        {
            bool successCalled = false, errorCalled = false, alwaysCalled = false;

            Operation<int>.Create(() => (OperationResult<int>)null)
                .IfSuccess(() => successCalled = true)
                .IfError(() => errorCalled = true)
                .Always(() => alwaysCalled = true)
                .Execute();

            Assert.IsFalse(successCalled);
            Assert.IsTrue(errorCalled);
            Assert.IsTrue(alwaysCalled);
        }

        [Test]
        public void ExecuteAll_whenFuncReturnsNull_addsErrorResultAndStopsOnExitOnError()
        {
            var nullResult = Operation<int>.Create(() => (OperationResult<int>)null);
            var notRun = Operation<int>.Create(() => 1);

            var results = Operation<int>.ExecuteAll(true, nullResult, notRun);

            Assert.AreEqual(1, results.Length);
            Assert.IsFalse(results[0].IsSuccess);
        }

        [Test]
        public void ExecuteAll_whenFuncReturnsNull_continuesWithoutExitOnError()
        {
            var nullResult = Operation<int>.Create(() => (OperationResult<int>)null);
            var next = Operation<int>.Create(() => 1);

            var results = Operation<int>.ExecuteAll(false, nullResult, next);

            Assert.AreEqual(2, results.Length);
            Assert.IsFalse(results[0].IsSuccess);
            Assert.IsTrue(results[1].IsSuccess);
            Assert.AreEqual(1, results[1].Value);
        }
    }
}
