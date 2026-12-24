using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLListPageTests
    {
        [Fact]
        public void HLListPage_ProvidedList_ShouldBePossibleToAccessItViaIEnumerable()
        {
            List<int> items = new List<int>();
            for (int i = 1; i < 10; i++) items.Add(i);

            HLListPage<int> page = new HLListPage<int>(items, 10, 1, 10);

            Assert.True(page.All(i => i > 0));
        }

        [Fact]
        public void HLListPage_ProvidedEmptyList_ShouldPresentEmptyHLListPage()
        {
            List<int> items = new List<int>();

            HLListPage<int> page = new HLListPage<int>(items, items.Count, 1, items.Count);

            Assert.True(page.IsEmpty);
            Assert.True(page.PageSize == HLListPage<int>.DefaultPageSize);
            Assert.True(page.PageNumber == 1);
        }

        [Theory]
        [InlineData(10, 20, 1)]
        [InlineData(19, 20, 1)]
        [InlineData(20, 20, 1)]
        [InlineData(21, 20, 2)]
        [InlineData(10, 2, 5)]
        [InlineData(10, 3, 4)]
        [InlineData(9, 3, 3)]
        [InlineData(8, 3, 3)]
        [InlineData(10, 10, 1)]
        public void HLListPage_ProvidedList_ShouldCalculateNumberOfPages(int items, int pageSize, int expectedPages)
        {
            List<int> itemList = new List<int>();
            for (int i = 1; i <= items; i++) itemList.Add(i);

            HLListPage<int> page = new HLListPage<int>(itemList, items, 1, pageSize);

            Assert.Equal(expectedPages, page.TotalPages);
        }

        [Fact]
        public void HLListPage_Empty_ShouldReturnEmptyPage()
        {
            HLListPage<int> page = HLListPage<int>.Empty;

            Assert.True(page.IsEmpty);
            Assert.Equal(0, page.Count);
            Assert.Equal(0, page.TotalCount);
            Assert.Equal(1, page.PageNumber);
            Assert.Equal(HLListPage<int>.DefaultPageSize, page.PageSize);
        }

        [Fact]
        public void HLListPage_Empty_ShouldReturnNewInstanceEachTime()
        {
            HLListPage<int> page1 = HLListPage<int>.Empty;
            HLListPage<int> page2 = HLListPage<int>.Empty;

            Assert.NotSame(page2, page1);
        }

        [Fact]
        public void HLListPage_NullItems_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new HLListPage<int>(null, 0, 1, 10));
        }

        [Fact]
        public void HLListPage_InvalidPageInputs_ShouldUseDefaults()
        {
            List<int> items = new List<int> { 1, 2, 3 };

            HLListPage<int> page = new HLListPage<int>(items, items.Count, 0, 0);

            Assert.Equal(1, page.PageNumber);
            Assert.Equal(HLListPage<int>.DefaultPageSize, page.PageSize);
            Assert.True(page.IsFirstPage);
            Assert.True(page.IsLastPage);
            Assert.False(page.HasPreviousPage);
            Assert.False(page.HasNextPage);
            Assert.Equal(1, page.FirstItemOnPage);
            Assert.Equal(items.Count, page.LastItemOnPage);
        }

        [Theory]
        [InlineData(1, 10, true, false, false, true, 1, 10)]
        [InlineData(2, 10, false, false, true, true, 11, 20)]
        [InlineData(3, 10, false, true, true, false, 21, 25)]
        public void HLListPage_ProvidedPagedList_ShouldCalculatePageState(
            int pageNumber,
            int pageSize,
            bool isFirstPage,
            bool isLastPage,
            bool hasPreviousPage,
            bool hasNextPage,
            int firstItemOnPage,
            int lastItemOnPage)
        {
            const int totalCount = 25;
            List<int> items = Enumerable.Range(firstItemOnPage, lastItemOnPage - firstItemOnPage + 1).ToList();

            HLListPage<int> page = new HLListPage<int>(items, totalCount, pageNumber, pageSize);

            Assert.Equal(isFirstPage, page.IsFirstPage);
            Assert.Equal(isLastPage, page.IsLastPage);
            Assert.Equal(hasPreviousPage, page.HasPreviousPage);
            Assert.Equal(hasNextPage, page.HasNextPage);
            Assert.Equal(firstItemOnPage, page.FirstItemOnPage);
            Assert.Equal(lastItemOnPage, page.LastItemOnPage);
            Assert.Equal(items.Count, page.Count);
            Assert.Equal(firstItemOnPage, page[0]);
        }

        [Fact]
        public void HLListPage_PageSizeOne_ShouldBeKept()
        {
            var page = new HLListPage<int>(new List<int> { 2 }, 3, 2, 1);

            Assert.Equal(1, page.PageSize);
            Assert.Equal(3, page.TotalPages);
            Assert.Equal(2, page.FirstItemOnPage);
            Assert.Equal(2, page.LastItemOnPage);
            Assert.True(page.HasPreviousPage);
            Assert.True(page.HasNextPage);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void HLListPage_PageSizeBelowOne_ShouldFallBackToDefault(int pageSize)
        {
            var page = new HLListPage<int>(new List<int> { 1 }, 1, 1, pageSize);

            Assert.Equal(HLListPage<int>.DefaultPageSize, page.PageSize);
        }

        [Fact]
        public void HLListPage_NullItems_ShouldThrowNamingItemsParameter()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => new HLListPage<int>(null, 0, 1, 10));

            Assert.Equal("items", ex.ParamName);
        }

        [Fact]
        public void HLListPage_NonGenericEnumerator_ShouldYieldItems()
        {
            System.Collections.IEnumerable page = new HLListPage<int>(new List<int> { 1, 2, 3 });

            var items = new List<int>();
            foreach (object item in page)
            {
                items.Add((int)item);
            }

            Assert.Equal(new[] { 1, 2, 3 }, items);
        }
    }
}