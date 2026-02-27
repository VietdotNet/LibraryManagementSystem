using BusinessObjects;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class BookCategoryService : IBookCategoryService
    {
        private readonly IBookCategoryRepository _repo;

        public BookCategoryService(IBookCategoryRepository repo)
        {
            _repo = repo;
        }

        public List<BookCategory> GetCategories() => _repo.GetCategories();

        public List<BookCategory> GetChildCategories(int parentId) => _repo.GetChildCategories(parentId);
    }
}
