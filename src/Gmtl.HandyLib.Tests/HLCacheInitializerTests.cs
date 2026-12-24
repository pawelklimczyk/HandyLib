using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gmtl.HandyLib.Cache;
using Gmtl.HandyLib.Models;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    /// <summary>
    /// Cache state is static per closed generic type, so every test here uses its own TData marker type
    /// to get a fresh, not-yet-initialized cache.
    /// </summary>
    public class HLCacheInitializerTests
    {
        private class GetItem { public string Name; }
        private class CountItem { }
        private class HasKeyItem { }
        private class GetAllItem { }
        private class InsertFirstItem { }
        private class ConcurrencyItem { }
        private class PagingItem { public int Id; }

        [Fact]
        public void Get_BeforeFindBy_ShouldRunInitializer()
        {
            var cache = new Cache<int, GetItem>(() => new Dictionary<int, GetItem> { { 1, new GetItem { Name = "a" } } });

            Assert.Equal("a", cache.Get(1).Name);
            Assert.Equal("a", cache[1].Name);
            Assert.Equal("a", cache.GetOrDefault(1).Name);
        }

        [Fact]
        public void CountAndEmpty_BeforeFindBy_ShouldRunInitializer()
        {
            var cache = new Cache<int, CountItem>(() => new Dictionary<int, CountItem> { { 1, new CountItem() }, { 2, new CountItem() } });

            Assert.Equal(2, cache.Count);
            Assert.False(cache.Empty);
        }

        [Fact]
        public void HasKey_BeforeFindBy_ShouldRunInitializer()
        {
            var cache = new Cache<int, HasKeyItem>(() => new Dictionary<int, HasKeyItem> { { 7, new HasKeyItem() } });

            Assert.True(cache.HasKey(7));
        }

        [Fact]
        public void GetAllAndGetList_BeforeFindBy_ShouldRunInitializer()
        {
            var cache = new Cache<int, GetAllItem>(() => new Dictionary<int, GetAllItem> { { 1, new GetAllItem() } }, true);

            Assert.Single(cache.GetAll());
            Assert.Single(cache.GetList());
        }

        [Fact]
        public void InsertOrUpdate_BeforeFirstRead_ShouldNotBeWipedByInitializer()
        {
            var cache = new Cache<int, InsertFirstItem>(() => new Dictionary<int, InsertFirstItem> { { 1, new InsertFirstItem() } });

            cache.InsertOrUpdate(2, new InsertFirstItem());

            Assert.True(cache.HasKey(1));
            Assert.True(cache.HasKey(2));
            Assert.Equal(2, cache.Count);
        }

        [Fact]
        public void ConcurrentInsertAndDelete_ShouldKeepDictionaryConsistent()
        {
            const int n = 50000;
            var cache = new Cache<int, ConcurrencyItem>();
            cache.DeleteAll();
            for (int i = n; i < 2 * n; i++)
            {
                cache.InsertOrUpdate(i, new ConcurrencyItem());
            }

            Parallel.For(0, 2 * n, i =>
            {
                if (i < n)
                    cache.InsertOrUpdate(i, new ConcurrencyItem());
                else
                    cache.Delete(i);
            });

            Assert.Equal(n, cache.Count);
            Assert.True(Enumerable.Range(0, n).All(cache.HasKey));
            Assert.Equal(n, cache.GetAll().Count);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-5)]
        public void FindBy_PageBelowOne_ShouldReturnFirstPage(int page)
        {
            var cache = new Cache<int, PagingItem>();
            cache.DeleteAll();
            for (int i = 1; i <= 30; i++)
            {
                cache.InsertOrUpdate(i, new PagingItem { Id = i });
            }

            var result = cache.FindBy(x => true, x => x.Id, OrderDirection.Ascending, page, 10);

            Assert.Equal(1, result.First().Id);
            Assert.Equal(10, result.Count);
            Assert.Equal(1, result.PageNumber);
        }

        [Fact]
        public void FindBy_PageSizeOne_ShouldReturnOneItemPerPage()
        {
            var cache = new Cache<int, PagingItem>();
            cache.DeleteAll();
            for (int i = 1; i <= 3; i++)
            {
                cache.InsertOrUpdate(i, new PagingItem { Id = i });
            }

            var result = cache.FindBy(x => true, x => x.Id, OrderDirection.Ascending, 2, 1);

            Assert.Equal(1, result.Count);
            Assert.Equal(2, result.First().Id);
            Assert.Equal(1, result.PageSize);
            Assert.Equal(3, result.TotalPages);
        }
    }
}
