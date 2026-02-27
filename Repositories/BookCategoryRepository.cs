using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class BookCategoryRepository : IBookCategoryRepository
    {
        public List<BookCategory> GetCategories() => BookCategoryDAO.GetCategories();

        public List<BookCategory> GetChildCategories(int parentId) => BookCategoryDAO.GetChildCategories(parentId);
    }
}
