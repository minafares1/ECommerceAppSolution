using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.AppServices.Contracts
{
    public interface IAuthenticationService
    {
        Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO, CancellationToken ct = default);
        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO, CancellationToken ct = default);
        Task<Result<bool>> CheckEmailExistAsync(string email, CancellationToken ct = default);
        Task<Result<UserDTO>> GetCurrentUserAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDTO>> GetUserAddressAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDTO>> UpserUseraddressAsync(string email, AddressDTO addressDTO, CancellationToken ct = default);



    }
}
