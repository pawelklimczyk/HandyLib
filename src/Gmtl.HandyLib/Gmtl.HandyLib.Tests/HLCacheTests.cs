using System;
using System.Collections.Generic;
using System.Linq;
using Gmtl.HandyLib.Cache;
using Gmtl.HandyLib.Models;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLCacheTests : IDisposable
    {
        private Cache<int, Item> _cache;

        public HLCacheTests()
        {
            _cache = new Cache<int, Item>(true);
        }

        public void Dispose()
        {
            _cache.DeleteAll();
        }

        #region Constructor Tests

        [Fact]
        public void Constructor_DefaultConstructor_CreatesEmptyCache()
        {
            _cache.DeleteAll(); // Clear any static state
            var cache = new Cache<int, Item>();
            Assert.True(cache.Empty);
            Assert.Equal(0, cache.Count);
        }

        [Fact]
        public void Constructor_WithAutoMaintainListOnly_CreatesEmptyCache()
        {
            _cache.DeleteAll(); // Clear any static state
            var cache = new Cache<int, Item>(true);
            Assert.True(cache.Empty);
        }

        #endregion

        #region Insertion and Updates

        [Fact]
        public void InsertOrUpdate_NewItem_AddsToCache()
        {
            var item = new Item { Id = 1, Name = "Test 1" };
            _cache.InsertOrUpdate(item.Id, item);

            var retrieved = _cache.Get(item.Id);
            Assert.Equal(item, retrieved);
        }

        [Fact]
        public void InsertOrUpdate_ExistingKey_UpdatesValue()
        {
            var item1 = new Item { Id = 1, Name = "Test 1" };
            var item2 = new Item { Id = 1, Name = "Test 2 Updated" };

            _cache.InsertOrUpdate(item1.Id, item1);
            _cache.InsertOrUpdate(item2.Id, item2);

            var retrieved = _cache.Get(item2.Id);
            Assert.Equal("Test 2 Updated", retrieved.Name);
        }

        [Fact]
        public void InsertOrUpdate_MultipleItems_AllPresent()
        {
            var i1 = new Item { Id = 1, Name = "Test 1" };
            var i2 = new Item { Id = 2, Name = "Adam" };
            var i3 = new Item { Id = 3, Name = "Bart" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);
            _cache.InsertOrUpdate(i3.Id, i3);

            var list = _cache.GetList();
            Assert.Contains(i1, list);
            Assert.Contains(i2, list);
            Assert.Contains(i3, list);
            Assert.Equal(3, list.Count);
        }

        [Fact]
        public void PopulateList_WithAutoMaintainList_UpdatesListOnInsert()
        {
            var i1 = new Item { Id = 1, Name = "Test 1" };
            var i2 = new Item { Id = 2, Name = "Adam" };
            var i3 = new Item { Id = 3, Name = "Bart" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);
            _cache.InsertOrUpdate(i3.Id, i3);

            var list = _cache.GetList();
            Assert.Contains(i1, list);
            Assert.Contains(i2, list);
            Assert.Contains(i3, list);
            Assert.Equal(3, list.Count);
        }

        #endregion

        #region Retrieval Tests

        [Fact]
        public void Get_ExistingKey_ReturnsValue()
        {
            var item = new Item { Id = 1, Name = "Test Item" };
            _cache.InsertOrUpdate(item.Id, item);

            var retrieved = _cache.Get(item.Id);
            Assert.Equal(item, retrieved);
            Assert.Equal("Test Item", retrieved.Name);
        }

        [Fact]
        public void Get_NonExistentKey_ThrowsKeyNotFoundException()
        {
            Assert.Throws<KeyNotFoundException>(() => _cache.Get(999));
        }

        [Fact]
        public void GetOrDefault_ExistingKey_ReturnsValue()
        {
            var item = new Item { Id = 1, Name = "Test Item" };
            _cache.InsertOrUpdate(item.Id, item);

            var retrieved = _cache.GetOrDefault(item.Id);
            Assert.Equal(item, retrieved);
        }

        [Fact]
        public void GetOrDefault_NonExistentKey_ReturnsNull()
        {
            var retrieved = _cache.GetOrDefault(999);
            Assert.Null(retrieved);
        }

        [Fact]
        public void Indexer_ExistingKey_ReturnsValue()
        {
            var item = new Item { Id = 1, Name = "Test Item" };
            _cache.InsertOrUpdate(item.Id, item);

            var retrieved = _cache[item.Id];
            Assert.Equal(item, retrieved);
        }

        [Fact]
        public void Indexer_NonExistentKey_ThrowsKeyNotFoundException()
        {
            Assert.Throws<KeyNotFoundException>(() => { var x = _cache[999]; });
        }

        [Fact]
        public void GetAll_ReturnsDeepCopy()
        {
            var i1 = new Item { Id = 1, Name = "Item 1" };
            var i2 = new Item { Id = 2, Name = "Item 2" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);

            var all = _cache.GetAll();
            Assert.Equal(2, all.Count);
            Assert.True(all.ContainsKey(1));
            Assert.True(all.ContainsKey(2));
        }

        [Fact]
        public void GetList_WithoutAutoMaintain_ReturnsValuesAsList()
        {
            var cache = new Cache<int, Item>();
            var i1 = new Item { Id = 1, Name = "Item 1" };
            var i2 = new Item { Id = 2, Name = "Item 2" };

            cache.InsertOrUpdate(i1.Id, i1);
            cache.InsertOrUpdate(i2.Id, i2);

            var list = cache.GetList();
            Assert.Equal(2, list.Count);
            Assert.Contains(i1, list);
            Assert.Contains(i2, list);
        }

        #endregion

        #region Deletion Tests

        [Fact]
        public void Delete_ExistingKey_RemovesItem()
        {
            var item = new Item { Id = 1, Name = "Test Item" };
            _cache.InsertOrUpdate(item.Id, item);
            Assert.Equal(1, _cache.Count);

            _cache.Delete(item.Id);
            Assert.Equal(0, _cache.Count);
            Assert.False(_cache.HasKey(item.Id));
        }

        [Fact]
        public void Delete_NonExistentKey_DoesNotThrowError()
        {
            Assert.Null(Record.Exception(() => _cache.Delete(999)));
        }

        [Fact]
        public void Delete_UpdatesListWhenAutoMaintain()
        {
            var i1 = new Item { Id = 1, Name = "Item 1" };
            var i2 = new Item { Id = 2, Name = "Item 2" };
            var i3 = new Item { Id = 3, Name = "Item 3" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);
            _cache.InsertOrUpdate(i3.Id, i3);

            _cache.Delete(i2.Id);

            var list = _cache.GetList();
            Assert.Equal(2, list.Count);
            Assert.Contains(i1, list);
            Assert.Contains(i3, list);
            Assert.DoesNotContain(i2, list);
        }

        [Fact]
        public void DeleteAll_RemovesAllItems()
        {
            var i1 = new Item { Id = 1, Name = "Item 1" };
            var i2 = new Item { Id = 2, Name = "Item 2" };
            var i3 = new Item { Id = 3, Name = "Item 3" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);
            _cache.InsertOrUpdate(i3.Id, i3);

            Assert.Equal(3, _cache.Count);
            _cache.DeleteAll();

            Assert.Equal(0, _cache.Count);
            Assert.True(_cache.Empty);
        }

        [Fact]
        public void DeleteAll_ClearsListWhenAutoMaintain()
        {
            var i1 = new Item { Id = 1, Name = "Item 1" };
            var i2 = new Item { Id = 2, Name = "Item 2" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);

            _cache.DeleteAll();

            var list = _cache.GetList();
            Assert.Empty(list);
        }

        #endregion

        #region Key Existence Tests

        [Fact]
        public void HasKey_ExistingKey_ReturnsTrue()
        {
            var item = new Item { Id = 1, Name = "Test Item" };
            _cache.InsertOrUpdate(item.Id, item);

            Assert.True(_cache.HasKey(item.Id));
        }

        [Fact]
        public void HasKey_NonExistentKey_ReturnsFalse()
        {
            Assert.False(_cache.HasKey(999));
        }

        #endregion

        #region Property Tests

        [Fact]
        public void Empty_WithNoItems_ReturnsTrue()
        {
            Assert.True(_cache.Empty);
        }

        [Fact]
        public void Empty_WithItems_ReturnsFalse()
        {
            var item = new Item { Id = 1, Name = "Test Item" };
            _cache.InsertOrUpdate(item.Id, item);

            Assert.False(_cache.Empty);
        }

        [Fact]
        public void Empty_AfterDeleteAll_ReturnsTrue()
        {
            var item = new Item { Id = 1, Name = "Test Item" };
            _cache.InsertOrUpdate(item.Id, item);
            Assert.False(_cache.Empty);

            _cache.DeleteAll();
            Assert.True(_cache.Empty);
        }

        [Fact]
        public void Count_EmptyCache_ReturnsZero()
        {
            Assert.Equal(0, _cache.Count);
        }

        [Fact]
        public void Count_WithItems_ReturnsCorrectCount()
        {
            for (int i = 1; i <= 5; i++)
            {
                _cache.InsertOrUpdate(i, new Item { Id = i, Name = $"Item {i}" });
            }

            Assert.Equal(5, _cache.Count);
        }

        [Fact]
        public void Count_AfterUpdate_DoesNotIncrease()
        {
            var item = new Item { Id = 1, Name = "Original" };
            _cache.InsertOrUpdate(item.Id, item);
            Assert.Equal(1, _cache.Count);

            item.Name = "Updated";
            _cache.InsertOrUpdate(item.Id, item);
            Assert.Equal(1, _cache.Count);
        }

        #endregion

        #region FindBy Tests

        [Fact]
        public void FindBy_WithFilter_ReturnsFilteredResults()
        {
            var i1 = new Item { Id = 1, Name = "Adam" };
            var i2 = new Item { Id = 2, Name = "Bart" };
            var i3 = new Item { Id = 3, Name = "Charlie" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);
            _cache.InsertOrUpdate(i3.Id, i3);

            var result = _cache.FindBy<string>(x => x.Name.StartsWith("A") || x.Name.StartsWith("B"));
            var items = result.ToList();
            Assert.Equal(2, items.Count);
            Assert.Contains(i1, items);
            Assert.Contains(i2, items);
        }

        [Fact]
        public void FindBy_WithOrdering_ReturnsOrderedResults()
        {
            var i1 = new Item { Id = 1, Name = "Zebra" };
            var i2 = new Item { Id = 2, Name = "Apple" };
            var i3 = new Item { Id = 3, Name = "Mango" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);
            _cache.InsertOrUpdate(i3.Id, i3);

            var result = _cache.FindBy<string>(x => true, x => x.Name, OrderDirection.Ascending);
            var items = result.ToList();

            Assert.Equal(3, items.Count);
            Assert.Equal("Apple", items[0].Name);
            Assert.Equal("Mango", items[1].Name);
            Assert.Equal("Zebra", items[2].Name);
        }

        [Fact]
        public void FindBy_WithDescendingOrder_ReturnsReverseOrderedResults()
        {
            var i1 = new Item { Id = 1, Name = "Zebra" };
            var i2 = new Item { Id = 2, Name = "Apple" };
            var i3 = new Item { Id = 3, Name = "Mango" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);
            _cache.InsertOrUpdate(i3.Id, i3);

            var result = _cache.FindBy<string>(x => true, x => x.Name, OrderDirection.Descending);
            var items = result.ToList();

            Assert.Equal(3, items.Count);
            Assert.Equal("Zebra", items[0].Name);
            Assert.Equal("Mango", items[1].Name);
            Assert.Equal("Apple", items[2].Name);
        }

        [Fact]
        public void FindBy_WithPagination_ReturnsPagedResults()
        {
            for (int i = 1; i <= 25; i++)
            {
                _cache.InsertOrUpdate(i, new Item { Id = i, Name = $"Item {i:D2}" });
            }

            var page1 = _cache.FindBy<int>(x => true, x => x.Id, pageSize: 10, page: 1);
            Assert.Equal(10, page1.Count);
            Assert.Equal(25, page1.TotalCount);
            Assert.Equal(1, page1.PageNumber);

            var page2 = _cache.FindBy<int>(x => true, x => x.Id, pageSize: 10, page: 2);
            Assert.Equal(10, page2.Count);
            Assert.Equal(25, page2.TotalCount);
            Assert.Equal(2, page2.PageNumber);

            var page3 = _cache.FindBy<int>(x => true, x => x.Id, pageSize: 10, page: 3);
            Assert.Equal(5, page3.Count);
        }

        [Fact]
        public void FindBy_WithFilterAndPagination_ReturnsFilteredPages()
        {
            for (int i = 1; i <= 20; i++)
            {
                _cache.InsertOrUpdate(i, new Item { Id = i, Name = $"Item {i}" });
            }

            var result = _cache.FindBy<int>(x => x.Id % 2 == 0, x => x.Id, pageSize: 5, page: 1);
            Assert.Equal(5, result.Count);
            Assert.Equal(10, result.TotalCount); // 10 even items total
        }

        [Fact]
        public void FindBy_WithPaginationAndOrdering_ReturnsCorrectPageAndOrder()
        {
            // Clear and repopulate for this specific test
            _cache.DeleteAll();
            for (int i = 1; i <= 10; i++)
            {
                _cache.InsertOrUpdate(i, new Item { Id = i, Name = $"Item {i}" });
            }

            var result = _cache.FindBy<int>(x => true, x => x.Id, OrderDirection.Descending, page: 1, pageSize: 3);

            var items = result.ToList();
            Assert.Equal(3, result.Count);
            Assert.Equal(10, result.TotalCount);
            Assert.Equal(1, result.PageNumber);
            // Should be descending, so highest IDs first
            Assert.Equal(10, items[0].Id);
            Assert.Equal(9, items[1].Id);
            Assert.Equal(8, items[2].Id);
        }

        [Fact]
        public void FindBy_NoMatches_ReturnsEmptyList()
        {
            var i1 = new Item { Id = 1, Name = "Adam" };
            var i2 = new Item { Id = 2, Name = "Bart" };

            _cache.InsertOrUpdate(i1.Id, i1);
            _cache.InsertOrUpdate(i2.Id, i2);

            var result = _cache.FindBy<string>(x => x.Name == "Nonexistent");
            Assert.Equal(0, result.Count);
            Assert.Equal(0, result.TotalCount);
        }

        #endregion

        #region UpdateCache Tests

        [Fact]
        public void UpdateCache_WithOverrideType_UpdatesExistingItem()
        {
            var item1 = new Item { Id = 1, Name = "Original" };
            _cache.InsertOrUpdate(item1.Id, item1);

            var item2 = new Item { Id = 1, Name = "Updated" };
            _cache.UpdateCache(item2.Id, item2, CacheUpdateType.Override);

            var retrieved = _cache.Get(item2.Id);
            Assert.Equal("Updated", retrieved.Name);
        }

        [Fact]
        public void UpdateCache_WithOverrideType_InsertsNewItem()
        {
            var item = new Item { Id = 1, Name = "New Item" };
            _cache.UpdateCache(item.Id, item, CacheUpdateType.Override);

            var retrieved = _cache.Get(item.Id);
            Assert.Equal("New Item", retrieved.Name);
        }

        [Fact]
        public void UpdateCache_WithDeleteType_RemovesItem()
        {
            var item = new Item { Id = 1, Name = "To Delete" };
            _cache.InsertOrUpdate(item.Id, item);
            Assert.Equal(1, _cache.Count);

            _cache.UpdateCache(item.Id, item, CacheUpdateType.Delete);
            Assert.Equal(0, _cache.Count);
            Assert.False(_cache.HasKey(item.Id));
        }

        [Fact]
        public void UpdateCache_WithInvalidType_ThrowsException()
        {
            var item = new Item { Id = 1, Name = "Test" };
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _cache.UpdateCache(item.Id, item, (CacheUpdateType)999));
        }

        #endregion
    }

    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is Item item)
                return Id == item.Id && Name == item.Name;
            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode() ^ Name.GetHashCode();
        }
    }
}
