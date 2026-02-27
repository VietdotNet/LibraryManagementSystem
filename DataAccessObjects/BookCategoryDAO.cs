using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class BookCategoryDAO
    {
        public static List<BookCategory> GetCategories()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return _context.BookCategories
                           .Where(c => c.ParentId == null) // Lấy danh mục không có Parent
                           .OrderBy(c => c.Name)
                           .ToList();
        }

        public static List<BookCategory> GetChildCategories(int parentId)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return _context.BookCategories
                           .Where(c => c.ParentId == parentId)
                           .OrderBy(c => c.Name)
                           .ToList();

        }
    }
}
