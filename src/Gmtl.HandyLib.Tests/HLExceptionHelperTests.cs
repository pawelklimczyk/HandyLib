// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLExceptionHelperTests.cs" project="Gmtl.HandyLib.Tests" date="2015-11-02 07:30">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLExceptionHelperTests
    {
        private string serializedException;

        [Fact]
        public void ExceptionHelper_providedException_shouldSerializeIt()
        {
            //Arrange
            string exceptionMessage = "TestMessage";
            Exception exc = new Exception(exceptionMessage);
            //Act
            serializedException = exc.ToXmlString(true);

            //Assert
            var xml = deserializeException(serializedException);

            Assert.Equal("System.Exception", xml.Name.LocalName);
            Assert.Single(xml.Nodes());

            XElement messageNode = xml.FirstNode as XElement;
            Assert.NotNull(messageNode);
            Assert.Equal(exceptionMessage, messageNode.Value);
        }

        [Fact]
        public void ExceptionHelper_providedExceptionWith1StackTrace_shouldSerializeIt()
        {
            //Arrange
            string exceptionMessage = "TestMessage";
            Exception exc = CreateExceptionWithStackTrace(exceptionMessage);

            //Act
            serializedException = exc.ToXmlString(true);

            //Assert
            var xml = deserializeException(serializedException);

            List<XElement> xElements = xml.Nodes().OfType<XElement>().ToList();
            Assert.Equal("System.Exception", xml.Name.LocalName);
            Assert.Equal(2, xElements.Count);

            Assert.Single(xElements, n => n.Name.LocalName == "StackTrace");
            Assert.Single(xElements.Where(n => n.Name.LocalName == "StackTrace").FirstOrDefault().Nodes());

            XElement messageNode = xElements[0];
            Assert.NotNull(messageNode);
            Assert.Equal(exceptionMessage, messageNode.Value);
        }

        [Fact]
        public void ExceptionHelper_providedExceptionWith5StackTrace_shouldSerializeIt()
        {
            //Arrange
            string exceptionMessage = "TestMessage";
            Exception exc = CreateExceptionWithStackTrace(exceptionMessage, 4 /* starting with 0 :) */);

            //Act
            serializedException = exc.ToXmlString(true);

            //Assert
            var xml = deserializeException(serializedException);

            List<XElement> xElements = xml.Nodes().OfType<XElement>().ToList();
            Assert.Equal("System.Exception", xml.Name.LocalName);
            Assert.Equal(2, xElements.Count);

            Assert.Single(xElements, n => n.Name.LocalName == "StackTrace");
            Assert.Equal(5, xElements.Where(n => n.Name.LocalName == "StackTrace").FirstOrDefault().Nodes().Count());

            XElement messageNode = xElements[0];
            Assert.NotNull(messageNode);
            Assert.Equal(exceptionMessage, messageNode.Value);
        }

        [Fact]
        public void ExceptionHelper_providedExceptionAndInnerException_shouldSerializeIt()
        {
            //Arrange
            string exceptionMessage = "TestMessage";
            string innerExceptionMessage = "TestInnerMessage";
            Exception exc = new Exception(exceptionMessage, new Exception(innerExceptionMessage));

            //Act
            serializedException = exc.ToXmlString(true);

            //Assert
            var xml = deserializeException(serializedException);
            
            List<XElement> xElements = xml.Nodes().OfType<XElement>().ToList();
            Assert.Equal("System.Exception", xml.Name.LocalName);
            Assert.Equal(2, xElements.Count);

            Assert.Equal(1, xElements.Count(n => n.Name.LocalName == "System.Exception"));
            Assert.Equal(exceptionMessage, xElements[0].Value);
            Assert.Equal(innerExceptionMessage, xElements[1].Value);
        }
        
        // One stack frame per level. NoInlining plus work after the recursive call keeps the JIT
        // from inlining or tail-calling it away in Release builds, which would drop frames.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int DrillDownStackTrace(string exceptionMessage, int step)
        {
            if (step == 0)
            {
                throw new Exception(exceptionMessage);
            }

            return DrillDownStackTrace(exceptionMessage, step - 1) + 1;
        }

        private Exception CreateExceptionWithStackTrace(string exceptionMessage, int depth = 0)
        {
            try
            {
                if (depth == 0)
                {
                    throw new Exception(exceptionMessage);
                }

                DrillDownStackTrace(exceptionMessage, depth - 1);

                return new Exception("Never reaches this point");
            }
            catch (Exception exc)
            {
                return exc;
            }
        }

        private static XElement deserializeException(string exception)
        {
            return XElement.Parse(exception);

        }
    }
}