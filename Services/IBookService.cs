using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using X.PagedList;

namespace Services
{
    public interface IBookService
    {
        Task UpdateBookAsync(Book book);

        void DeleteBook(int id);

        Task<Book?> GetBookById(Guid id);

        Task AddBookAsync(AddBookDTO book, IFormFile file);

        IPagedList<Book> GetBooksAsync(int page, int pageSize, string search, int? categoryId, string language);

        IPagedList<Book> GetBooksIsActiveAsync(int page, int pageSize, string search, int? categoryId, string language);

    }
}
