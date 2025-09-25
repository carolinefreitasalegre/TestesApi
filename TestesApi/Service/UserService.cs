using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using TestesApi.Dtos.User;
using TestesApi.Models;
using TestesApi.Repository;

namespace TestesApi.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService( IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> CreateUser(CreateUserDto user)
        {
            var newUser = new User
            {
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
            };

            return await _userRepository.CreateUser(newUser);
        }

        public Task DeleteUser(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<UserDto>> GetAllUser()
        {
            throw new NotImplementedException();
        }

        public Task<UserDto> GetUserById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<User> UpdateUser(UserDto user)
        {
            throw new NotImplementedException();
        }
    }
}
