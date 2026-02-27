using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class BookDAO
    {
        public static async Task AddBookAsync(Book book)
        {
            using var _context = new BookLibraryManagementProjectContext();
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public static void DeleteBook(int id)
        {
            throw new NotImplementedException();
        }

        public static async Task UpdateBookAsync(Book book)
        {
            using var _context = new BookLibraryManagementProjectContext();
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public static async Task<Book?> GetBookById(Guid id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.Books
                                 .Include(x => x.Category)
                                 .FirstOrDefaultAsync(x => x.Id == id);
        }

        public static List<Book> GetAllBooks()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return _context.Books.Include(b => b.Category).ToList();
        }

        public static List<Book> GetBooksIsActive()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return _context.Books.Include(b => b.Category)
                                      .Where(b => b.IsActive == true)
                                      .ToList();
        }
    }
}
