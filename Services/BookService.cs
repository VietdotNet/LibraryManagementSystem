using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using X.PagedList;
using X.PagedList.Extensions;

namespace Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;

        public BookService(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task AddBookAsync(AddBookDTO book, IFormFile file)
        {
            var newBook = new Book
            {
                Title = book.Title,
                Author = book.Author,
                CreatedAt = book.CreatedAt,
                PublishedYear = book.PublishedYear,
                Description = book.Description,
                CategoryId = book.CategoryId,
                Quantity = book.Quantity,
                Price = book.Price,
                AddedById = book.AddedById,
                Image = book.Image, // ✅ Sử dụng ảnh đã lưu từ Controller
                Language = book.Language
            };

            await _repo.AddBookAsync(newBook);
        }

        public void DeleteBook(int id) => _repo.DeleteBook(id);

        public async Task<Book?> GetBookById(Guid id) => await _repo.GetBookById(id);

        public Task UpdateBookAsync(Book book) => _repo.UpdateBookAsync(book);

        public IPagedList<Book> GetBooksAsync(int page, int pageSize, string search, int? categoryId, string language)
        {
            var query = _repo.GetAllBooks().AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.Category.Id == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(language))
            {
                query = query.Where(b => b.Language == language);
            }

            return query.OrderBy(b => b.Title).ToPagedList(page, pageSize);

        }

        public IPagedList<Book> GetBooksIsActiveAsync(int page, int pageSize, string search, int? categoryId, string language)
        {
            var query = _repo.GetBooksIsActive().AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.Category.Id == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(language))
            {
                query = query.Where(b => b.Language == language);
            }

            return query.OrderBy(b => b.Title).ToPagedList(page, pageSize);

        }
    }
}
