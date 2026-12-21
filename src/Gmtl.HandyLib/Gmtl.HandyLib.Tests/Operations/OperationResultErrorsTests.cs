using Gmtl.HandyLib.Operations;
using Xunit;
using System;

namespace Gmtl.HandyLib.Tests.Operations
{
    public class OperationResultErrorsTests
    {
        [Fact]
        public void ErrorsAsString_NoErrors_ReturnsEmptyString()
        {
            var result = OperationResult.Success();

            var errors = result.ErrorsAsString();

            Assert.Empty(errors);
        }

        [Fact]
        public void ErrorsAsString_OneError_ReturnsFormattedError()
        {
            var result = OperationResult.Error("Test error message");

            var errors = result.ErrorsAsString();

            Assert.Equal($"{OperationResult.GeneralError}: Test error message", errors);
        }

        [Fact]
        public void ErrorsAsString_MultipleErrors_ReturnsAllErrorsFormatted()
        {
            var result = new OperationResult();
            result.AddError("Error1", "First error message");
            result.AddError("Error2", "Second error message");

            var errors = result.ErrorsAsString();

            var expectedErrors =
                "Error1: First error message" + Environment.NewLine +
                "Error2: Second error message";

            Assert.Equal(expectedErrors, errors);
        }
    }
}
