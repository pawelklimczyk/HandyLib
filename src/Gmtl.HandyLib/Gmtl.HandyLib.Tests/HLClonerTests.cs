using Xunit;
using System;

namespace Gmtl.HandyLib.Tests
{
    public class HLClonerTests
    {
        [Fact]
        public void ShouldCloneObject()
        {
            Item originalItem = new Item() { Id = 12, Name = "test" };
            Item clone = HLCloner.CloneViaSerialization(originalItem);

            Assert.NotEqual(originalItem, clone);

            Assert.Equal(originalItem.Id, clone.Id);
            Assert.Equal(originalItem.Name, clone.Name, ignoreCase: true);
        }

        public class Item
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}
