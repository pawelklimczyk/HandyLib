using Gmtl.HandyLib.Operations;
using Xunit;

namespace Gmtl.HandyLib.Tests.Operations
{
    public class OperationCreateFromResultTests
    {
        [Fact]
        public void CreateFromSuccessResult_executeReturnsItAndRunsSuccessCallbacks()
        {
            var given = OperationResult<int>.Success(5, "done");
            bool successCalled = false, errorCalled = false, alwaysCalled = false;

            var operation = Operation<int>.Create(given)
                .IfSuccess(() => successCalled = true)
                .IfError(() => errorCalled = true)
                .Always(() => alwaysCalled = true);
            var result = operation.Execute();

            Assert.Same(given, result);
            Assert.Equal("done", operation.SuccessMsg);
            Assert.Null(operation.ErrorMsg);
            Assert.True(successCalled);
            Assert.False(errorCalled);
            Assert.True(alwaysCalled);
        }

        [Fact]
        public void CreateFromErrorResult_executeReturnsItAndRunsErrorCallbacks()
        {
            var given = OperationResult<int>.Error(0, "failed");
            given.AddError("field", "required");
            bool successCalled = false, errorCalled = false;

            var operation = Operation<int>.Create(given)
                .IfSuccess(() => successCalled = true)
                .IfError(() => errorCalled = true);
            var result = operation.Execute();

            Assert.Same(given, result);
            Assert.Equal(OperationResult.GeneralError + ": failed, field: required", operation.ErrorMsg);
            Assert.Null(operation.SuccessMsg);
            Assert.False(successCalled);
            Assert.True(errorCalled);
        }

        [Fact]
        public void CreateFromNullResult_throwsArgumentNullException()
        {
            var exception = Assert.Throws<System.ArgumentNullException>(() => Operation<int>.Create((OperationResult<int>)null));

            Assert.Equal("result", exception.ParamName);
        }

        [Fact]
        public void Execute_whenFuncReturnsNull_returnsErrorWithErrorMsg()
        {
            var operation = Operation<int>.Create(() => (OperationResult<int>)null, errorMsg: "no result");

            var result = operation.Execute();

            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Equal("no result", result.Message);
            Assert.Equal("no result", result.Errors[OperationResult.GeneralError]);
        }

        [Fact]
        public void Execute_whenFuncReturnsNull_runsErrorAndAlwaysCallbacks()
        {
            bool successCalled = false, errorCalled = false, alwaysCalled = false;

            Operation<int>.Create(() => (OperationResult<int>)null)
                .IfSuccess(() => successCalled = true)
                .IfError(() => errorCalled = true)
                .Always(() => alwaysCalled = true)
                .Execute();

            Assert.False(successCalled);
            Assert.True(errorCalled);
            Assert.True(alwaysCalled);
        }

        [Fact]
        public void ExecuteAll_whenFuncReturnsNull_addsErrorResultAndStopsOnExitOnError()
        {
            var nullResult = Operation<int>.Create(() => (OperationResult<int>)null);
            var notRun = Operation<int>.Create(() => 1);

            var results = Operation<int>.ExecuteAll(true, nullResult, notRun);

            Assert.Single(results);
            Assert.False(results[0].IsSuccess);
        }

        [Fact]
        public void ExecuteAll_whenFuncReturnsNull_continuesWithoutExitOnError()
        {
            var nullResult = Operation<int>.Create(() => (OperationResult<int>)null);
            var next = Operation<int>.Create(() => 1);

            var results = Operation<int>.ExecuteAll(false, nullResult, next);

            Assert.Equal(2, results.Length);
            Assert.False(results[0].IsSuccess);
            Assert.True(results[1].IsSuccess);
            Assert.Equal(1, results[1].Value);
        }
    }
}
