using TestesApi.Dtos.User;
using TestesApi.Models;

namespace TestesApi.Service
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUser();
        Task<UserDto> GetUserById(int id);
        Task DeleteUser(int id);
        Task<User> UpdateUser(UserDto user);
        Task<User> CreateUser(CreateUserDto user);
    }
}
