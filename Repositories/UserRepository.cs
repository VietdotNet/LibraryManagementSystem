using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        public void CreateUser(string name, string email, int roldId) => UserDAO.CreateUser(name, email, roldId);

        public void DeleteUser(User user) => UserDAO.DeleteUser(user);

        public User? GetUserById(string Id) => UserDAO.GetUserById(Id);

        public User? GetUserFromDb(string email) => UserDAO.GetUserFromDb(email);

        public Task<List<User>> GetUserIsStaffOrManager() => UserDAO.GetUserIsStaffOrManager();

        public void InsertUser(string email, string name) => UserDAO.InsertUser(email, name);
    }
}
