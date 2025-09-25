using TestesApi.Models;

namespace TestesApi.Repository
{
    public interface IUserRepository
    {
       Task<IEnumerable<User>> GetAllUser();
       Task<User> GetUserById(int id);
       Task DeleteUser(int id);
       Task<User>UpdateUser(User user);
       Task<User>CreateUser(User user);

    }
}
