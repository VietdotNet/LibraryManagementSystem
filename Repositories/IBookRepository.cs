using BusinessObjects;

namespace Repositories
{
    public interface IBookRepository
    {
        Task AddBookAsync(Book book);

        Task UpdateBookAsync(Book book);

        void DeleteBook(int id);

        Task<Book?> GetBookById(Guid id);

        List<Book> GetAllBooks();

        List<Book> GetBooksIsActive();
    }
}
