using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IUserService
    {
        User? GetUserFromDb(string email);

        User? GetUserById(string Id);

        void InsertUser(string email, string name);

        Task<List<User>> GetUserIsStaffOrManager();

        void CreateUser(string name, string email, int roldId);

        void DeleteUser(User user);
    }
}
