using Gmtl.HandyLib.Operations;
using Xunit;

namespace Gmtl.HandyLib.Tests.Operations
{
    public class OperationFlowExtensionsTests
    {
        [Fact]
        public void IfSuccessShouldInvokeActionForSuccessfulOperationResult()
        {
            var result = OperationResult.Success("ok");
            var called = false;

            var returned = result.IfSuccess(current =>
            {
                called = true;
                Assert.Same(result, current);
                Assert.True(current.IsSuccess);
            });

            Assert.True(called);
            Assert.Same(result, returned);
        }

        [Fact]
        public void IfSuccessShouldSkipActionForFailedOperationResult()
        {
            var result = OperationResult.Error("error");
            var called = false;

            var returned = result.IfSuccess(_ => called = true);

            Assert.False(called);
            Assert.Same(result, returned);
        }

        [Fact]
        public void IfErrorShouldInvokeActionForFailedOperationResult()
        {
            var result = OperationResult.Error("error");
            var called = false;

            var returned = result.IfError(current =>
            {
                called = true;
                Assert.Same(result, current);
                Assert.False(current.IsSuccess);
            });

            Assert.True(called);
            Assert.Same(result, returned);
        }

        [Fact]
        public void IfErrorShouldSkipActionForSuccessfulOperationResult()
        {
            var result = OperationResult.Success("ok");
            var called = false;

            var returned = result.IfError(_ => called = true);

            Assert.False(called);
            Assert.Same(result, returned);
        }

        [Fact]
        public void GenericIfSuccessShouldInvokeActionForSuccessfulOperationResult()
        {
            var result = OperationResult<int>.Success(42, "ok");
            var called = false;

            var returned = result.IfSuccess(current =>
            {
                called = true;
                Assert.Same(result, current);
                Assert.True(current.IsSuccess);
                Assert.Equal(42, current.Value);
            });

            Assert.True(called);
            Assert.Same(result, returned);
        }

        [Fact]
        public void GenericIfSuccessShouldSkipActionForFailedOperationResult()
        {
            var result = OperationResult<int>.Error(42, "error");
            var called = false;

            var returned = result.IfSuccess(_ => called = true);

            Assert.False(called);
            Assert.Same(result, returned);
        }

        [Fact]
        public void GenericIfErrorShouldInvokeActionForFailedOperationResult()
        {
            var result = OperationResult<int>.Error(42, "error");
            var called = false;

            var returned = result.IfError(current =>
            {
                called = true;
                Assert.Same(result, current);
                Assert.False(current.IsSuccess);
                Assert.Equal(42, current.Value);
            });

            Assert.True(called);
            Assert.Same(result, returned);
        }

        [Fact]
        public void GenericIfErrorShouldSkipActionForSuccessfulOperationResult()
        {
            var result = OperationResult<int>.Success(42, "ok");
            var called = false;

            var returned = result.IfError(_ => called = true);

            Assert.False(called);
            Assert.Same(result, returned);
        }

        [Fact]
        public void IfSuccessShouldThrowWhenActionIsNullAndResultIsSuccessful()
        {
            var result = OperationResult.Success("ok");

            Assert.Throws<System.NullReferenceException>(() => result.IfSuccess((System.Action<OperationResult>)null));
        }

        [Fact]
        public void IfSuccessShouldNotThrowWhenActionIsNullAndResultIsError()
        {
            var result = OperationResult.Error("error");

            Assert.Null(Record.Exception(() => result.IfSuccess((System.Action<OperationResult>)null)));
        }

        [Fact]
        public void IfErrorShouldThrowWhenActionIsNullAndResultIsError()
        {
            var result = OperationResult.Error("error");

            Assert.Throws<System.NullReferenceException>(() => result.IfError((System.Action<OperationResult>)null));
        }

        [Fact]
        public void IfErrorShouldNotThrowWhenActionIsNullAndResultIsSuccessful()
        {
            var result = OperationResult.Success("ok");

            Assert.Null(Record.Exception(() => result.IfError((System.Action<OperationResult>)null)));
        }

        [Fact]
        public void GenericIfSuccessShouldThrowWhenActionIsNullAndResultIsSuccessful()
        {
            var result = OperationResult<int>.Success(1, "ok");

            Assert.Throws<System.NullReferenceException>(() => result.IfSuccess((System.Action<OperationResult<int>>)null));
        }

        [Fact]
        public void GenericIfErrorShouldThrowWhenActionIsNullAndResultIsError()
        {
            var result = OperationResult<int>.Error(1, "error");

            Assert.Throws<System.NullReferenceException>(() => result.IfError((System.Action<OperationResult<int>>)null));
        }

        [Fact]
        public void IfSuccessAndIfErrorShouldSupportChaining()
        {
            var result = OperationResult.Success("ok");
            var successCalled = false;
            var errorCalled = false;

            var returned = result
                .IfSuccess(_ => successCalled = true)
                .IfError(_ => errorCalled = true);

            Assert.True(successCalled);
            Assert.False(errorCalled);
            Assert.Same(result, returned);
        }

        [Fact]
        public void GenericIfSuccessAndIfErrorShouldSupportChaining()
        {
            var result = OperationResult<int>.Error(42, "error");
            var successCalled = false;
            var errorCalled = false;

            var returned = result
                .IfSuccess(_ => successCalled = true)
                .IfError(_ => errorCalled = true);

            Assert.False(successCalled);
            Assert.True(errorCalled);
            Assert.Same(result, returned);
        }
    }
}