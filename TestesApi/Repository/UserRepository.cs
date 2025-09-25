using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using TestesApi.Data;
using TestesApi.Models;

namespace TestesApi.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly DataContext _context;

        public UserRepository(DataContext context)
        {
            _context = context;
        }


        public async Task<User> CreateUser(User user)
        {
            var query = @"INSERT INTO [User] (Name,Email,Password)
                         VALUES(@Name, @Email, @Password)";

            using (var connetction = _context.CreateConnection()) 
            {
                user.Id = await connetction.ExecuteScalarAsync<int>(query, user);
                return user;
            }
        }

        public async Task DeleteUser(int id)
        {
            var query = "DELETE FROM User WHERE Id == @Id";

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, new {id});

            }
        }   

        public async Task<IEnumerable<User>> GetAllUser()
        {
            var query = "SELECT * FROM User";

            using (var connection = _context.CreateConnection()) { 
                return await connection.QueryAsync<User>(query);
            }
        }

        public async Task<User> GetUserById(int id)
        {
            var query = "SELECT * FROM User WHERE Id == @Id";

            using (var connection = _context.CreateConnection()) 
            {
                var user = await connection.QueryFirstOrDefaultAsync<User>(query, new {id});
                return user;
            }
        }

        public async Task<User> UpdateUser(User user)
        {
            var query = @"UPDATE User SET Name=@Name, Email=@Email, Password=@Password
                          WHERE Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, user);
                return user;
            }
        }
    }
}
