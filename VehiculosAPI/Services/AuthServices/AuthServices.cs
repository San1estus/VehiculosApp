using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using VehiculosAPI.DTOs.AuthDTOs;

namespace VehiculosAPI.Services.AuthServices
{
    public class AuthServices : IAuthServices
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly SignInManager<IdentityUser> signInManager;

        public AuthServices(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        public async Task<bool> CreateUser(NewUserDTO newUser)
        {
            var newIdentityUser = new IdentityUser
            {
                Email = newUser.email,
                UserName = newUser.userName
            };
            var result = await userManager.CreateAsync(newIdentityUser, newUser.password);
            if (result.Succeeded)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> Login(UserDTO userDTO)
        {
            var result = await signInManager.PasswordSignInAsync(userDTO.userName, userDTO.password, false, false);
            if (result.Succeeded)
            {
                return true;
            }
            return false;
        }

        //private TokenDTO BuildToken(string username)
        //{
        //    var claims = new List<Claim>()
        //    {
        //        new Claim("User", username),
        //        new Claim("ColorFavorito", "Azul"),
        //        new Claim("Validado", "true"),
        //        new Claim("NumeroTarjeta", "123456"),

        //    };
        //}

    }
}
