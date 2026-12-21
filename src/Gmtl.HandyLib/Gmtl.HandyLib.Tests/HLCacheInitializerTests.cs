using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gmtl.HandyLib.Cache;
using Gmtl.HandyLib.Models;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests
{
    /// <summary>
    /// Cache state is static per closed generic type, so every test here uses its own TData marker type
    /// to get a fresh, not-yet-initialized cache.
    /// </summary>
    [TestFixture]
    public class HLCacheInitializerTests
    {
        private class GetItem { public string Name; }
        private class CountItem { }
        private class HasKeyItem { }
        private class GetAllItem { }
        private class InsertFirstItem { }
        private class ConcurrencyItem { }
        private class PagingItem { public int Id; }

        [Test]
        public void Get_BeforeFindBy_ShouldRunInitializer()
        {
            var cache = new Cache<int, GetItem>(() => new Dictionary<int, GetItem> { { 1, new GetItem { Name = "a" } } });

            Assert.AreEqual("a", cache.Get(1).Name);
            Assert.AreEqual("a", cache[1].Name);
            Assert.AreEqual("a", cache.GetOrDefault(1).Name);
        }

        [Test]
        public void CountAndEmpty_BeforeFindBy_ShouldRunInitializer()
        {
            var cache = new Cache<int, CountItem>(() => new Dictionary<int, CountItem> { { 1, new CountItem() }, { 2, new CountItem() } });

            Assert.AreEqual(2, cache.Count);
            Assert.IsFalse(cache.Empty);
        }

        [Test]
        public void HasKey_BeforeFindBy_ShouldRunInitializer()
        {
            var cache = new Cache<int, HasKeyItem>(() => new Dictionary<int, HasKeyItem> { { 7, new HasKeyItem() } });

            Assert.IsTrue(cache.HasKey(7));
        }

        [Test]
        public void GetAllAndGetList_BeforeFindBy_ShouldRunInitializer()
        {
            var cache = new Cache<int, GetAllItem>(() => new Dictionary<int, GetAllItem> { { 1, new GetAllItem() } }, true);

            Assert.AreEqual(1, cache.GetAll().Count);
            Assert.AreEqual(1, cache.GetList().Count);
        }

        [Test]
        public void InsertOrUpdate_BeforeFirstRead_ShouldNotBeWipedByInitializer()
        {
            var cache = new Cache<int, InsertFirstItem>(() => new Dictionary<int, InsertFirstItem> { { 1, new InsertFirstItem() } });

            cache.InsertOrUpdate(2, new InsertFirstItem());

            Assert.IsTrue(cache.HasKey(1));
            Assert.IsTrue(cache.HasKey(2));
            Assert.AreEqual(2, cache.Count);
        }

        [Test]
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

            Assert.AreEqual(n, cache.Count);
            Assert.IsTrue(Enumerable.Range(0, n).All(cache.HasKey));
            Assert.AreEqual(n, cache.GetAll().Count);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-5)]
        public void FindBy_PageBelowOne_ShouldReturnFirstPage(int page)
        {
            var cache = new Cache<int, PagingItem>();
            cache.DeleteAll();
            for (int i = 1; i <= 30; i++)
            {
                cache.InsertOrUpdate(i, new PagingItem { Id = i });
            }

            var result = cache.FindBy(x => true, x => x.Id, OrderDirection.Ascending, page, 10);

            Assert.AreEqual(1, result.First().Id);
            Assert.AreEqual(10, result.Count);
            Assert.AreEqual(1, result.PageNumber);
        }

        [Test]
        public void FindBy_PageSizeOne_ShouldReturnOneItemPerPage()
        {
            var cache = new Cache<int, PagingItem>();
            cache.DeleteAll();
            for (int i = 1; i <= 3; i++)
            {
                cache.InsertOrUpdate(i, new PagingItem { Id = i });
            }

            var result = cache.FindBy(x => true, x => x.Id, OrderDirection.Ascending, 2, 1);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(2, result.First().Id);
            Assert.AreEqual(1, result.PageSize);
            Assert.AreEqual(3, result.TotalPages);
        }
    }
}
