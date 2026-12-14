using ECommerce.Application.DTOs.Identity;
using ECommerce.Application.AppServices.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO, CancellationToken ct = default)
          => ToActionResult(await _authenticationService.LoginAsync(loginDTO, ct));

        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO, CancellationToken ct = default)
            => ToActionResult(await _authenticationService.RegisterAsync(registerDTO, ct));

        [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery] string email, CancellationToken ct = default)
             => ToActionResult(await _authenticationService.CheckEmailExistAsync(email, ct));


        [HttpGet("currentUser")]
        [Authorize]
        public async Task<ActionResult<UserDTO>> GetCurrentUser(CancellationToken ct = default)
                => ToActionResult(await _authenticationService.GetCurrentUserAsync(GetEmailFromToken(), ct));
        

        [HttpGet("address")]
        [Authorize]
        public async Task<ActionResult<AddressDTO>> GetCurrentUserAddress(CancellationToken ct = default) 
              =>  ToActionResult(await _authenticationService.GetUserAddressAsync(GetEmailFromToken(), ct));


        [HttpPut("address")]
        [Authorize]
        public async Task<ActionResult<AddressDTO>> UpdateUserAddress(AddressDTO addressDTO, CancellationToken ct = default)
            => ToActionResult(await _authenticationService.UpserUseraddressAsync(GetEmailFromToken(), addressDTO, ct));



  



    }
}
