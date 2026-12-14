using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetDataAsync(string cacheKey, CancellationToken ct = default);
        Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? ttl = null, CancellationToken ct = default);
    }
}
