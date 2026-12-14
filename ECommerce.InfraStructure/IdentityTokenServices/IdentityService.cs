using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Identity;
using ECommerce.InfraStructure.Idintity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Net;
using System.Text;

namespace ECommerce.InfraStructure.Services
{
    internal class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<bool>.Fail(Error.NotFound("User not found", $"User with this email {email} not found"));
            else
                return await _userManager.CheckPasswordAsync(user, password);
        }

        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDTO registerDTO, CancellationToken ct = default)
        {
            var user = new ApplicationUser()
            {
                Email = registerDTO.Email,
                UserName = registerDTO.UserName,
                DisplayName = registerDTO.DisplayName,
                PhoneNumber = registerDTO.PhoneNumber,
                FirstName = registerDTO.DisplayName.Split(' ')[0],
                LastName = registerDTO.DisplayName.Split(' ')[1]

            };
            var result = await _userManager.CreateAsync(user, registerDTO.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => new Error(e.Code, e.Description)).ToList();
                return Result<IdentityUserResult>.Fail(errors);
            }
             return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email, user.UserName));
            
        }

        public async Task<Result<bool>> EmailexistesAsync(string email, CancellationToken ct = default)
        {
            return await _userManager.FindByEmailAsync(email) is not null;
        }

        public async Task<Result<IdentityUserResult>> FindUserByEmailasync(string email, CancellationToken ct = default)
        {
           var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<IdentityUserResult>.Fail(Error.NotFound("User not found", $"User with this email {email} not found"));
            else
                return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, email, user.UserName));



        }

        public async Task<Result<AddressDTO>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(u => u.UserAddress)
                                               .FirstOrDefaultAsync(u => u.Email == email);

            if (user?.UserAddress == null)
                return Result<AddressDTO>.Fail(Error.NotFound("Address NotFound"));

            var address = user.UserAddress;
            return new AddressDTO()
            {
                FirstName = address.FirstName,
                LastName = address.LastName,
                City = address.City,
                Street = address.Street,
                Country = address.Country

            };
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound("User not found", $"User with this email {email} not found"));
            var roles = await _userManager.GetRolesAsync(user);
            return roles.ToList();
        }

        public async Task<Result<AddressDTO>> UpdateOrInsertAddressByEmailAsync(string email, AddressDTO addressDTO, CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(u => u.UserAddress)
                                              .FirstOrDefaultAsync(u => u.Email == email);

            if (user?.UserAddress == null)
            {//create
                user.UserAddress = new Address()
                {
                    FirstName = addressDTO.FirstName,
                    LastName = addressDTO.LastName,
                    City = addressDTO.City,
                    Street = addressDTO.Street,
                    Country = addressDTO.Country

                };
            }
            else
            {//Update

                user.UserAddress.FirstName = addressDTO.FirstName;
                user.UserAddress.LastName = addressDTO.LastName;
                user.UserAddress.City = addressDTO.City;
                user.UserAddress.Street = addressDTO.Street;
                user.UserAddress.Country = addressDTO.Country;
            }
            var res = await _userManager.UpdateAsync(user);
            if (res.Succeeded)
                return addressDTO;
            else
                return Error.Failure("Failed To Update Address", string.Join(';', res.Errors.Select(e => e.Description)));

                
        }
    }
}
