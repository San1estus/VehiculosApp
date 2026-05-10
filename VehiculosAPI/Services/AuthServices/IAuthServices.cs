using VehiculosAPI.DTOs.AuthDTOs;

namespace VehiculosAPI.Services.AuthServices
{
    public interface IAuthServices
    {
        public Task<bool> CreateUser(NewUserDTO newUser);
        public Task<bool> Login(UserDTO user);
    }
}
