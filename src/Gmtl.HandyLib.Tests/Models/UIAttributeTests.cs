using System;
using System.Reflection;
using Gmtl.HandyLib.Models.Annotation;
using Xunit;

namespace Gmtl.HandyLib.Tests.Models
{
    public class UIAttributeTests
    {
        private class Settings
        {
            [UIVisible]
            [UIEditable]
            public string Name { get; set; }
        }

        [Theory]
        [InlineData(typeof(UIVisibleAttribute))]
        [InlineData(typeof(UIEditableAttribute))]
        public void Attribute_CanBeReadFromAnnotatedProperty(Type attributeType)
        {
            var property = typeof(Settings).GetProperty(nameof(Settings.Name));

            Assert.NotNull(property.GetCustomAttribute(attributeType));
        }
    }
}
