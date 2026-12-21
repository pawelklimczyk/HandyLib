using System;
using System.Collections.Generic;
using Gmtl.HandyLib.Operations;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests.Operations
{
    /// <summary>
    /// Static factory overloads of OperationResult / OperationResult{T} not covered by the other fixtures.
    /// </summary>
    [TestFixture]
    public class OperationResultFactoryTests
    {
        [Test]
        public void Error_fromParentResult_copiesMessageAndErrors()
        {
            var parent = OperationResult.Error("parent failed");
            parent.AddError("field", "required");

            var result = OperationResult.Error(parent);

            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("parent failed", result.Message);
            Assert.AreEqual("parent failed", result.Errors[OperationResult.GeneralError]);
            Assert.AreEqual("required", result.Errors["field"]);
        }

        [Test]
        public void Error_fromNullParentResult_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult.Error((OperationResult)null));
        }

        [Test]
        public void Error_fromDictionary_addsAllErrors()
        {
            var result = OperationResult.Error(new Dictionary<string, string> { { "a", "first" }, { "b", "second" } });

            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("ERROR", result.Message);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual("first", result.Errors["a"]);
            Assert.AreEqual("second", result.Errors["b"]);
        }

        [Test]
        public void Error_fromNullDictionary_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult.Error((Dictionary<string, string>)null));
        }

        [Test]
        public void Error_fromEmptyDictionary_throws()
        {
            Assert.Throws<ArgumentException>(() => OperationResult.Error(new Dictionary<string, string>()));
        }

        [Test]
        public void AddError_onExistingKey_appendsMessage()
        {
            var result = OperationResult.Success();

            result.AddError("key", "first").AddError("key", "second");

            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("first. second", result.Errors["key"]);
        }

        [Test]
        public void ErrorOfT_withPlainType_wrapsInGenericResult()
        {
            var result = OperationResult.Error<int>("failed");

            Assert.IsInstanceOf<OperationResult<int>>(result);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("failed", result.Message);
            Assert.AreEqual("failed", result.Errors[OperationResult.GeneralError]);
        }

        [Test]
        public void ErrorOfT_withPlainObject_wrapsValue()
        {
            var result = OperationResult.Error(7, "failed");

            Assert.IsInstanceOf<OperationResult<int>>(result);
            Assert.AreEqual(7, ((OperationResult<int>)result).Value);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("failed", result.Errors[OperationResult.GeneralError]);
        }

        [Test]
        public void ErrorOfT_withDerivedResultObject_returnsSameInstanceAsError()
        {
            var derived = new DerivedResult { Status = OperationStatus.Success, Extra = "kept" };

            var result = OperationResult.Error(derived, "failed");

            Assert.AreSame(derived, result);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("failed", result.Message);
            Assert.AreEqual("kept", derived.Extra);
            Assert.AreEqual("failed", result.Errors[OperationResult.GeneralError]);
        }

        [Test]
        public void SuccessOfT_withPlainType_wrapsInGenericResult()
        {
            var result = OperationResult.Success<int>("ok");

            Assert.IsInstanceOf<OperationResult<int>>(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual("ok", result.Message);
        }

        [Test]
        public void SuccessOfT_withPlainTypeAndBuilder_wrapsInGenericResult()
        {
            var result = OperationResult.Success<int>("ok", _ => { });

            Assert.IsInstanceOf<OperationResult<int>>(result);
            Assert.IsTrue(result.IsSuccess);
        }

        [Test]
        public void SuccessOfT_withPlainObject_wrapsValue()
        {
            var result = OperationResult.Success(7, "ok");

            Assert.IsInstanceOf<OperationResult<int>>(result);
            Assert.AreEqual(7, ((OperationResult<int>)result).Value);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual("ok", result.Message);
        }

        [Test]
        public void SuccessOfT_withDerivedResultObject_returnsSameInstanceAsSuccess()
        {
            var derived = new DerivedResult { Status = OperationStatus.Error };

            var result = OperationResult.Success(derived, "ok");

            Assert.AreSame(derived, result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual("ok", result.Message);
        }

        [Test]
        public void FromOperationResult_withNullInner_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult.FromOperationResult(1, null));
        }

        [Test]
        public void GenericError_withMessageOnly_hasDefaultValue()
        {
            var result = OperationResult<int>.Error("failed");

            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(0, result.Value);
            Assert.AreEqual("failed", result.Message);
            Assert.AreEqual("failed", result.Errors[OperationResult.GeneralError]);
        }

        [Test]
        public void GenericFromBool_false_returnsErrorKeepingValue()
        {
            var result = OperationResult<string>.FromBool(false, "value", "yes", "no");

            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("value", result.Value);
            Assert.AreEqual("no", result.Message);
            Assert.AreEqual("no", result.Errors[OperationResult.GeneralError]);
        }

        [Test]
        public void GenericFromBool_true_returnsSuccessKeepingValue()
        {
            var result = OperationResult<string>.FromBool(true, "value", "yes", "no");

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual("value", result.Value);
            Assert.AreEqual("yes", result.Message);
            Assert.IsEmpty(result.Errors);
        }

        [Test]
        public void GenericError_fromNullParentResult_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult<int>.Error(1, (OperationResult<string>)null));
        }

        [Test]
        public void GenericError_fromParentResult_keepsValueAndCopiesErrors()
        {
            var parent = OperationResult<string>.Error("ignored", "parent failed");
            parent.AddError("field", "required");

            var result = OperationResult<int>.Error(5, parent);

            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(5, result.Value);
            Assert.AreEqual("ERROR", result.Message);
            Assert.AreEqual("parent failed", result.Errors[OperationResult.GeneralError]);
            Assert.AreEqual("required", result.Errors["field"]);
        }

        [Test]
        public void GenericError_fromDictionary_keepsValueAndAddsErrors()
        {
            var result = OperationResult<int>.Error(5, new Dictionary<string, string> { { "a", "first" } });

            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(5, result.Value);
            Assert.AreEqual("ERROR", result.Message);
            Assert.AreEqual("first", result.Errors["a"]);
        }

        [Test]
        public void GenericError_fromNullDictionary_throws()
        {
            Assert.Throws<ArgumentNullException>(() => OperationResult<int>.Error(5, (Dictionary<string, string>)null));
        }

        [Test]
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
