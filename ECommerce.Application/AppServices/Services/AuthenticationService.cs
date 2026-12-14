using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.AppServices.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService, ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExistAsync(string email, CancellationToken ct = default)
        {
            return await _identityService.EmailexistesAsync(email, ct);
        }

        public async Task<Result<UserDTO>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var userResult = await _identityService.FindUserByEmailasync(email, ct);
            var user = userResult.Data;

            var rolesResult = await _identityService.GetUserRolesAsync(user.Email, ct);
            var roles = rolesResult.IsSuccess ? rolesResult.Data : new List<string>();
            var token = _tokenService.CreateToken(user.Id, user.Email, user.DisplayName, roles);

            return new UserDTO()
            {
                Email = email,
                DisplayName = userResult.Data.DisplayName,
                Token = token
            };

        }

        public async Task<Result<AddressDTO>> GetUserAddressAsync(string email, CancellationToken ct = default)
        {
            return await _identityService.GetUserAddressByEmailAsync(email, ct);
        }

        public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO, CancellationToken ct = default)
        {
            var userResult = await _identityService.FindUserByEmailasync(loginDTO.Email, ct);
            if(!userResult.IsSuccess)
                return Result<UserDTO>.Fail(userResult.Errors);
            
            var passwordResult = await _identityService.CheckPasswordAsync(loginDTO.Email, loginDTO.Password, ct);
            if(!passwordResult.IsSuccess)
                return Result<UserDTO>.Fail(passwordResult.Errors);

            if(!passwordResult.Data)
                return Result<UserDTO>.Fail(Error.UnAuthorized("Invalid Email or Password"));

            var user = userResult.Data;
            var rolesResult = await _identityService.GetUserRolesAsync(loginDTO.Email, ct);
            var roles = rolesResult.IsSuccess ? rolesResult.Data : new List<string>();
            var token = _tokenService.CreateToken(user.Id, user.Email, user.DisplayName, roles);

            return new UserDTO()
            {
                Email = loginDTO.Email,
                DisplayName = userResult.Data.DisplayName,
                Token = token
            };
        }

        public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO, CancellationToken ct = default)
        {
            var userResult = await _identityService.CreateUserAsync(registerDTO, ct);
            if (!userResult.IsSuccess)
                return Result<UserDTO>.Fail(userResult.Errors);

            var user = userResult.Data;

            var rolesResult = await _identityService.GetUserRolesAsync(registerDTO.Email, ct);
            var roles = rolesResult.IsSuccess ? rolesResult.Data : new List<string>();
            var token = _tokenService.CreateToken(user.Id, user.Email, user.DisplayName, roles);

            return new UserDTO()
            {
                Email = registerDTO.Email,
                DisplayName = userResult.Data.DisplayName,
                Token = token
            };
        }

        public async Task<Result<AddressDTO>> UpserUseraddressAsync(string email, AddressDTO addressDTO, CancellationToken ct = default)
        {
            return await _identityService.UpdateOrInsertAddressByEmailAsync(email, addressDTO, ct);
        }
    }
}
