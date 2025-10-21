using Domain.Contracts;
using Domain.Entities.Basket;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance.BasketRepositry
{
    public class InMemoryBasketRepository : IBasketRepositry
    {
        private readonly IMemoryCache _cache;
        private const string CacheKeyPrefix = "Basket_";
        private readonly MemoryCacheEntryOptions _cacheOptions;

        public InMemoryBasketRepository(IMemoryCache cache)
        {
            _cache = cache;
            _cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromDays(30));
        }

        public async Task<bool> DeleteBasketAsync(string id)
        {
            var key = $"{CacheKeyPrefix}{id}";
            _cache.Remove(key);
            return await Task.FromResult(true);
        }

        public async Task<CustomerBasket> GetBasketAsync(string id)
        {
            var key = $"{CacheKeyPrefix}{id}";
            if (_cache.TryGetValue<string>(key, out var cachedBasket))
            {
                return JsonSerializer.Deserialize<CustomerBasket>(cachedBasket);
            }
            return null;
        }

        public async Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket, TimeSpan? timeSpan = null)
        {
            var key = $"{CacheKeyPrefix}{basket.Id}";
            var jsonBasket = JsonSerializer.Serialize(basket);
            
            var options = timeSpan.HasValue 
                ? new MemoryCacheEntryOptions().SetSlidingExpiration(timeSpan.Value)
                : _cacheOptions;
                
            _cache.Set(key, jsonBasket, options);
            return basket;
        }
    }
}
