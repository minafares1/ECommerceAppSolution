using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Baskets;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.AppServices.Contracts
{
    public interface IBasketService
    {
        Task<Result<BasketDTO>> GetBasketAsync(string basketId, CancellationToken ct = default);
        Task<Result<BasketDTO>> CreateOrUpdateBasketAsync(BasketDTO basketDTO, TimeSpan? timeToLive = default , CancellationToken ct = default);

        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default);
    }
}
