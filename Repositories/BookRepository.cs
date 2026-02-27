using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class BookRepository : IBookRepository
    {
        public Task AddBookAsync(Book book) => BookDAO.AddBookAsync(book);

        public void DeleteBook(int id) => BookDAO.DeleteBook(id);

        public List<Book> GetAllBooks() => BookDAO.GetAllBooks();

        public Task<Book?> GetBookById(Guid id) => BookDAO.GetBookById(id);

        public List<Book> GetBooksIsActive() => BookDAO.GetBooksIsActive();

        public Task UpdateBookAsync(Book book) => BookDAO.UpdateBookAsync(book);
    }
}
