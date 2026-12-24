using System;
using System.Collections.Generic;
using Gmtl.HandyLib.Operations;
using Xunit;

namespace Gmtl.HandyLib.Tests.Operations
{
    /// <summary>
    /// Static factory overloads of OperationResult / OperationResult{T} not covered by the other fixtures.
    /// </summary>
    public class OperationResultFactoryTests
    {
        [Fact]
        public void Error_fromParentResult_copiesMessageAndErrors()
        {
            var parent = OperationResult.Error("parent failed");
            parent.AddError("field", "required");

            var result = OperationResult.Error(parent);

            Assert.False(result.IsSuccess);
            Assert.Equal("parent failed", result.Message);
            Assert.Equal("parent failed", result.Errors[OperationResult.GeneralError]);
            Assert.Equal("required", result.Errors["field"]);
        }

        [Fact]
        public void Error_fromNullParentResult_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult.Error((OperationResult)null));
        }

        [Fact]
        public void Error_fromDictionary_addsAllErrors()
        {
            var result = OperationResult.Error(new Dictionary<string, string> { { "a", "first" }, { "b", "second" } });

            Assert.False(result.IsSuccess);
            Assert.Equal("ERROR", result.Message);
            Assert.Equal(2, result.Errors.Count);
            Assert.Equal("first", result.Errors["a"]);
            Assert.Equal("second", result.Errors["b"]);
        }

        [Fact]
        public void Error_fromNullDictionary_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult.Error((Dictionary<string, string>)null));
        }

        [Fact]
        public void Error_fromEmptyDictionary_throws()
        {
            Assert.Throws<ArgumentException>(() => OperationResult.Error(new Dictionary<string, string>()));
        }

        [Fact]
        public void AddError_onExistingKey_appendsMessage()
        {
            var result = OperationResult.Success();

            result.AddError("key", "first").AddError("key", "second");

            Assert.False(result.IsSuccess);
            Assert.Equal("first. second", result.Errors["key"]);
        }

        [Fact]
        public void ErrorOfT_withPlainType_wrapsInGenericResult()
        {
            var result = OperationResult.Error<int>("failed");

            Assert.IsAssignableFrom<OperationResult<int>>(result);
            Assert.False(result.IsSuccess);
            Assert.Equal("failed", result.Message);
            Assert.Equal("failed", result.Errors[OperationResult.GeneralError]);
        }

        [Fact]
        public void ErrorOfT_withPlainObject_wrapsValue()
        {
            var result = OperationResult.Error(7, "failed");

            Assert.IsAssignableFrom<OperationResult<int>>(result);
            Assert.Equal(7, ((OperationResult<int>)result).Value);
            Assert.False(result.IsSuccess);
            Assert.Equal("failed", result.Errors[OperationResult.GeneralError]);
        }

        [Fact]
        public void ErrorOfT_withDerivedResultObject_returnsSameInstanceAsError()
        {
            var derived = new DerivedResult { Status = OperationStatus.Success, Extra = "kept" };

            var result = OperationResult.Error(derived, "failed");

            Assert.Same(derived, result);
            Assert.False(result.IsSuccess);
            Assert.Equal("failed", result.Message);
            Assert.Equal("kept", derived.Extra);
            Assert.Equal("failed", result.Errors[OperationResult.GeneralError]);
        }

        [Fact]
        public void SuccessOfT_withPlainType_wrapsInGenericResult()
        {
            var result = OperationResult.Success<int>("ok");

            Assert.IsAssignableFrom<OperationResult<int>>(result);
            Assert.True(result.IsSuccess);
            Assert.Equal("ok", result.Message);
        }

        [Fact]
        public void SuccessOfT_withPlainTypeAndBuilder_wrapsInGenericResult()
        {
            var result = OperationResult.Success<int>("ok", _ => { });

            Assert.IsAssignableFrom<OperationResult<int>>(result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public void SuccessOfT_withPlainObject_wrapsValue()
        {
            var result = OperationResult.Success(7, "ok");

            Assert.IsAssignableFrom<OperationResult<int>>(result);
            Assert.Equal(7, ((OperationResult<int>)result).Value);
            Assert.True(result.IsSuccess);
            Assert.Equal("ok", result.Message);
        }

        [Fact]
        public void SuccessOfT_withDerivedResultObject_returnsSameInstanceAsSuccess()
        {
            var derived = new DerivedResult { Status = OperationStatus.Error };

            var result = OperationResult.Success(derived, "ok");

            Assert.Same(derived, result);
            Assert.True(result.IsSuccess);
            Assert.Equal("ok", result.Message);
        }

        [Fact]
        public void FromOperationResult_withNullInner_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult.FromOperationResult(1, null));
        }

        [Fact]
        public void GenericError_withMessageOnly_hasDefaultValue()
        {
            var result = OperationResult<int>.Error("failed");

            Assert.False(result.IsSuccess);
            Assert.Equal(0, result.Value);
            Assert.Equal("failed", result.Message);
            Assert.Equal("failed", result.Errors[OperationResult.GeneralError]);
        }

        [Fact]
        public void GenericFromBool_false_returnsErrorKeepingValue()
        {
            var result = OperationResult<string>.FromBool(false, "value", "yes", "no");

            Assert.False(result.IsSuccess);
            Assert.Equal("value", result.Value);
            Assert.Equal("no", result.Message);
            Assert.Equal("no", result.Errors[OperationResult.GeneralError]);
        }

        [Fact]
        public void GenericFromBool_true_returnsSuccessKeepingValue()
        {
            var result = OperationResult<string>.FromBool(true, "value", "yes", "no");

            Assert.True(result.IsSuccess);
            Assert.Equal("value", result.Value);
            Assert.Equal("yes", result.Message);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void GenericError_fromNullParentResult_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult<int>.Error(1, (OperationResult<string>)null));
        }

        [Fact]
        public void GenericError_fromParentResult_keepsValueAndCopiesErrors()
        {
            var parent = OperationResult<string>.Error("ignored", "parent failed");
            parent.AddError("field", "required");

            var result = OperationResult<int>.Error(5, parent);

            Assert.False(result.IsSuccess);
            Assert.Equal(5, result.Value);
            Assert.Equal("ERROR", result.Message);
            Assert.Equal("parent failed", result.Errors[OperationResult.GeneralError]);
            Assert.Equal("required", result.Errors["field"]);
        }

        [Fact]
        public void GenericError_fromDictionary_keepsValueAndAddsErrors()
        {
            var result = OperationResult<int>.Error(5, new Dictionary<string, string> { { "a", "first" } });

            Assert.False(result.IsSuccess);
            Assert.Equal(5, result.Value);
            Assert.Equal("ERROR", result.Message);
            Assert.Equal("first", result.Errors["a"]);
        }

        [Fact]
        public void GenericError_fromNullDictionary_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult<int>.Error(5, (Dictionary<string, string>)null));
        }

        [Fact]
        public void GenericError_fromEmptyDictionary_throws()
        {
            Assert.Throws<ArgumentException>(() => OperationResult<int>.Error(5, new Dictionary<string, string>()));
        }

        public class DerivedResult : OperationResult
        {
            public string Extra { get; set; }
        }
    }
}
