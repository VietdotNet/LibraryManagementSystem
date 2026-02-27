using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IBookCategoryService
    {
        List<BookCategory> GetCategories();

        List<BookCategory> GetChildCategories(int parentId);
    }
}
