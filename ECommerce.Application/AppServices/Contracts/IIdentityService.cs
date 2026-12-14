using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.AppServices.Contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityUserResult>> FindUserByEmailasync(string email, CancellationToken ct = default);
        Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default);
        Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDTO registerDTO, CancellationToken ct = default);
        Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default);


        Task<Result<bool>> EmailexistesAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDTO>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDTO>> UpdateOrInsertAddressByEmailAsync(string email, AddressDTO addressDTO, CancellationToken ct = default);


    }
}
