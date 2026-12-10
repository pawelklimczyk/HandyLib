using System;
using System.Collections.Generic;
using System.Linq;
using Gmtl.HandyLib.Models;

namespace Gmtl.HandyLib.Cache
{
    /// <summary>
    /// Cache can be initialized via initializeFunc method or by Insert method. The initializer runs lazily on first access of any member.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TData"></typeparam>
    public class Cache<TKey, TData> : ICache<TKey, TData>
    {
        private readonly Func<Dictionary<TKey, TData>> _initializerFunction;
        private readonly bool _autoMaintainList;
        private static Dictionary<TKey, TData> _data = new Dictionary<TKey, TData>();
        private static List<TData> _inCacheList = new List<TData>();

        private static volatile bool _isInitialized = false;
        // One lock guards every read and write of _data/_inCacheList: Dictionary is not safe for
        // concurrent writers, nor for a reader running alongside a writer.
        private static readonly object _lock = new object();

        public bool Empty => Count == 0;

        public long Count
        {
            get
            {
                EnsureInitialized();
                lock (_lock) return _data.Count;
            }
        }

        public Cache() { }

        public Cache(Func<Dictionary<TKey, TData>> initializerFunction)
        {
            _initializerFunction = initializerFunction;
        }

        public Cache(Func<Dictionary<TKey, TData>> initializerFunction, bool autoMaintainList)
        {
            _initializerFunction = initializerFunction;
            _autoMaintainList = autoMaintainList;
        }

        public Cache(bool autoMaintainList)
        {
            _autoMaintainList = autoMaintainList;
        }

        /// <summary>
        /// Return a copy of the whole data in cache
        /// </summary>
        /// <returns></returns>
        public Dictionary<TKey, TData> GetAll()
        {
            EnsureInitialized();
            lock (_lock) return new Dictionary<TKey, TData>(_data);
        }

        public List<TData> GetList()
        {
            EnsureInitialized();
            lock (_lock)
            {
                if (_autoMaintainList)
                    return _inCacheList;

                return _data.Values.ToList();
            }
        }

        /// <summary>
        /// Return a page of data in cache
        /// </summary>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="filterFunc"></param>
        /// <param name="orderFunc"></param>
        /// <param name="orderDirection"></param>
        /// <param name="page">1-based page number; values below 1 are treated as 1</param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public HLListPage<TData> FindBy<TOrder>(Func<TData, bool> filterFunc, Func<TData, TOrder> orderFunc = null, OrderDirection orderDirection = OrderDirection.Ascending, int page = 1, int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = HLListPage<TData>.DefaultPageSize;
            int itemsToSkip = (page - 1) * pageSize;

            EnsureInitialized();

            List<TData> snapshot;
            lock (_lock) snapshot = _data.Values.ToList();

            var filtered = snapshot.Where(filterFunc).ToList();
            IEnumerable<TData> query = filtered;
            if (orderFunc != null)
            {
                query = orderDirection == OrderDirection.Ascending ? query.OrderBy(orderFunc) : query.OrderByDescending(orderFunc);
            }

            var list = query.Skip(itemsToSkip).Take(pageSize).ToList();

            return new HLListPage<TData>(list, filtered.Count, page, pageSize);
        }

        private void EnsureInitialized()
        {
            if (_isInitialized) return;

            lock (_lock)
            {
                if (_isInitialized) return;

                if (_initializerFunction != null)
                {
                    _data = _initializerFunction() ?? new Dictionary<TKey, TData>();
                    if (_autoMaintainList)
                    {
                        BuildListFromDict();
                    }
                }

                _isInitialized = true;
            }
        }

        private void BuildListFromDict()
        {
            _inCacheList = _data.Values.ToList();
        }

        public TData this[TKey key] => Get(key);

        public TData Get(TKey key)
        {
            EnsureInitialized();
            lock (_lock) return _data[key];
        }

        public TData GetOrDefault(TKey key)
        {
            EnsureInitialized();
            lock (_lock) return _data.TryGetValue(key, out var value) ? value : default(TData);
        }

        public bool HasKey(TKey key)
        {
            EnsureInitialized();
            lock (_lock) return _data.ContainsKey(key);
        }

        public void Delete(TKey key)
        {
            EnsureInitialized();
            lock (_lock)
            {
                _data.Remove(key);
                if (_autoMaintainList)
                    BuildListFromDict();
            }
        }

        public void DeleteAll()
        {
            EnsureInitialized();
            lock (_lock)
            {
                _data.Clear();
                if (_autoMaintainList)
                    BuildListFromDict();
            }
        }

        public void InsertOrUpdate(TKey key, TData newItemData)
        {
            EnsureInitialized();
            lock (_lock)
            {
                _data[key] = newItemData;

                if (_autoMaintainList)
                    BuildListFromDict();
            }
        }

        public void UpdateCache(TKey key, TData newItemData, CacheUpdateType updatedType)
        {
            switch (updatedType)
            {
                case CacheUpdateType.Override:
                    {
                        InsertOrUpdate(key, newItemData);
                        break;
                    }
                case CacheUpdateType.Delete:
                    {
                        Delete(key);
                        break;
                    }
                default:
                    throw new ArgumentOutOfRangeException(nameof(updatedType), updatedType, null);
            }
        }
    }
}
