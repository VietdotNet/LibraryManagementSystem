using BusinessObjects;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class UserDAO
    {
        public static User? GetUserFromDb(string email)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public static async Task<List<User>> GetUserIsStaffOrManager()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.Users
                .Where(u => u.Id.StartsWith("QL") || u.Id.StartsWith("NV"))
                .Include(x => x.Role)
                .ToListAsync();
        }

        public static void InsertUser(string email, string name)
        {
            using var _context = new BookLibraryManagementProjectContext();
            _context.Database.ExecuteSqlRaw("INSERT INTO Users (FullName, Email, RoleId) VALUES ({0}, {1}, {2})", name, email, 2);
        }

        public static void CreateUser(string name, string email, int roldId)
        {
            using var _context = new BookLibraryManagementProjectContext();
            _context.Database.ExecuteSqlRaw("INSERT INTO Users (FullName, Email, RoleId) VALUES ({0}, {1}, {2})", name, email, roldId);
        }

        public static void DeleteUser(User user)
        {
            using var _context = new BookLibraryManagementProjectContext();
            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        public static User? GetUserById(string Id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return _context.Users.FirstOrDefault(u => u.Id == Id);
        }
    }
}
