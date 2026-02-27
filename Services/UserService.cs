using BusinessObjects;
using Repositories;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public User? GetUserFromDb(string email) => _repo.GetUserFromDb(email);


        public void InsertUser(string email, string name) => _repo.InsertUser(email, name);

        public async Task<List<User>> GetUserIsStaffOrManager() => await _repo.GetUserIsStaffOrManager();

        public void CreateUser(string name, string email, int roldId) => _repo.CreateUser(name, email, roldId);

        public void DeleteUser(User user) => _repo.DeleteUser(user);

        public User? GetUserById(string Id) => _repo.GetUserById(Id);
   
    }
}
