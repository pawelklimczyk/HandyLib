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
        public void ExecuteAll_whenExecuteThrows_addsErrorResultAndStopsOnExitOnError()
        {
            // A Func<OperationResult<T>> returning null makes Execute() itself throw (it reads null.Status),
            // which is the only way into ExecuteAll's catch block.
            var throwing = Operation<int>.Create(() => (OperationResult<int>)null);
            var notRun = Operation<int>.Create(() => 1);

            var results = Operation<int>.ExecuteAll(true, throwing, notRun);

            Assert.AreEqual(1, results.Length);
            Assert.IsFalse(results[0].IsSuccess);
        }

        [Test]
        public void ExecuteAll_whenExecuteThrows_continuesWithoutExitOnError()
        {
            var throwing = Operation<int>.Create(() => (OperationResult<int>)null);
            var next = Operation<int>.Create(() => 1);

            var results = Operation<int>.ExecuteAll(false, throwing, next);

            Assert.AreEqual(2, results.Length);
            Assert.IsFalse(results[0].IsSuccess);
            Assert.IsTrue(results[1].IsSuccess);
            Assert.AreEqual(1, results[1].Value);
        }
    }
}
