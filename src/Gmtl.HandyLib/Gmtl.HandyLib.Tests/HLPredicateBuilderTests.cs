using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLPredicateBuilderTests
    {
        private List<Item> items;

        public HLPredicateBuilderTests()
        {
            items = new List<Item>
            {
                new Item { Id = 1, Name = "Alpha" },
                new Item { Id = 2, Name = "Beta" },
                new Item { Id = 3, Name = "Gamma" },
            };
        }

        [Fact]
        public void True_ShouldMatchAllItems()
        {
            Expression<Func<Item, bool>> predicate = HLPredicateBuilder.True<Item>();

            var result = items.AsQueryable().Where(predicate).ToList();

            Assert.Equal(3, result.Count);
        }

        [Fact]
        public void False_ShouldMatchNoItems()
        {
            Expression<Func<Item, bool>> predicate = HLPredicateBuilder.False<Item>();

            var result = items.AsQueryable().Where(predicate).ToList();

            Assert.Empty(result);
        }

        [Fact]
        public void And_ShouldCombinePredicatesWithLogicalAnd()
        {
            Expression<Func<Item, bool>> idFilter = i => i.Id > 1;
            Expression<Func<Item, bool>> nameFilter = i => i.Name.StartsWith("B");

            var combined = idFilter.And(nameFilter);
            var result = items.AsQueryable().Where(combined).ToList();

            Assert.Single(result);
            Assert.Equal("Beta", result[0].Name);
        }

        [Fact]
        public void Or_ShouldCombinePredicatesWithLogicalOr()
        {
            Expression<Func<Item, bool>> idFilter = i => i.Id == 1;
            Expression<Func<Item, bool>> nameFilter = i => i.Name == "Gamma";

            var combined = idFilter.Or(nameFilter);
            var result = items.AsQueryable().Where(combined).OrderBy(i => i.Id).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("Alpha", result[0].Name);
            Assert.Equal("Gamma", result[1].Name);
        }

        public class Item
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}
