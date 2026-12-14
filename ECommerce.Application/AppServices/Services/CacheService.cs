using ECommerce.Application.AppServices.Contracts;
using ECommerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ECommerce.Application.AppServices.Services
{
    internal class CacheService : ICacheService
    {
        private readonly ICacheRepository _cacheRepository;
        public CacheService(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }
        public Task<string?> GetDataAsync(string cacheKey, CancellationToken ct = default)
         => _cacheRepository.GetAsync(cacheKey, ct);

        public Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? ttl = null, CancellationToken ct = default)
        {
           var jsonVal = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions()
           {
               PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
           });
            return _cacheRepository.SetAsync(cacheKey, jsonVal, ttl, ct);
        }
    }
}
