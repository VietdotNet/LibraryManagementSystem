using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObjects
{
    public class BorrowRecordDAO
    {
        public static async Task CreateRequestBorrow(BorrowRecord record)
        {
            using var _context = new BookLibraryManagementProjectContext();
            _context.BorrowRecords.Add(record);
            await _context.SaveChangesAsync();
        }

        public static async Task<BorrowRecord?> GetBorrowRecordById(Guid id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public static async Task<List<BorrowRecord>> GetListApprovedBorrowByStudentAsync(string Id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
              .Include(b => b.Book)
              .Include(b => b.User)
              .Include(b => b.Status)
              .Where(br => br.StatusId == 6) // Lọc các yêu cầu chưa được xử lý bởi nhân viên
              .Where(br => br.UserId == Id)
              .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListApprovedByStaffAsync()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .Include(b => b.Status)
                .Where(b => b.StatusId == 6) //đã xét duyệt
                .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListBorrowingByStaffAsync()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .Include(b => b.Status)
                .Where(b => b.StatusId == 2) //Đang mượn
                .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListBorrowingByStudentAsync(string Id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .Include(b => b.Status)
                .Where(b => b.StatusId == 2) //Đang mượn
                .Where(br => br.UserId == Id)
                .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListCanceledBorrowByStudentAsync(string Id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
              .Include(b => b.Book)
              .Include(b => b.User)
              .Include(b => b.Status)
              .Where(br => br.StatusId == 7) // Lọc các yêu cầu chưa được xử lý bởi nhân viên
              .Where(br => br.UserId == Id)
              .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListOverdueByStaffAsync()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
               .Include(b => b.Book)
               .Include(b => b.User)
               .Include(b => b.Status)
               .Where(b => b.StatusId == 5) // Xác nhận đã trả
               .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListOverdueByStudentAsync(string Id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
             .Include(b => b.Book)
             .Include(b => b.User)
             .Include(b => b.Status)
             .Where(br => br.StatusId == 5)
             .Where(br => br.UserId == Id)
             .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListRejectedByStaffAsync()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .Include(b => b.Status)
                .Where(b => b.StatusId == 4 || b.StatusId == 8)
                .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListRejectedByStaffAsync(string Id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
               .Include(b => b.Book)
               .Include(b => b.User)
               .Include(b => b.Status)
               .Where(b => b.StatusId == 4 || b.StatusId == 8)
               .Where(br => br.UserId == Id)
               .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListRequestBorrowByStaff()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .Include(b => b.Status)
                .Where(br => br.StaffId == null) // Lọc các yêu cầu chưa được xử lý bởi nhân viên
                .Where(br => br.StatusId == 1)
                .OrderBy(br => br.BorrowDate) // Sắp xếp theo BorrowDate giảm dần
                .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListRequestBorrowByStudentAsync(string Id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
               .Include(b => b.Book)
               .Include(b => b.User)
               .Include(b => b.Status)
               .Where(br => br.StaffId == null) // Lọc các yêu cầu chưa được xử lý bởi nhân viên
               .Where(br => br.UserId == Id)
               .Where(br => br.StatusId == 1)
               .OrderBy(br => br.BorrowDate) // Sắp xếp theo BorrowDate giảm dần
               .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListReturnedByStaffAsync()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.User)
                .Include(b => b.Status)
                .Where(b => b.StatusId == 3) // Xác nhận đã trả
                .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListReturnedByStudentAsync(string Id)
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
            .Include(b => b.Book)
            .Include(b => b.User)
            .Include(b => b.Status)
            .Where(br => br.StatusId == 3) //Đã trả
            .Where(br => br.UserId == Id)
            .ToListAsync();
        }

        public static async Task Update(BorrowRecord record)
        {
            using var _context = new BookLibraryManagementProjectContext();
            _context.BorrowRecords.Update(record);
            await _context.SaveChangesAsync();
        }

        public static async Task<List<BorrowRecord>> GetOverdueBorrowsAsync()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.User)
                .Include(b => b.Book)
                .Where(b => b.StatusId == 6 && b.ApprovedDate.HasValue && b.ApprovedDate.Value.AddDays(3) < DateTime.Now)
                .ToListAsync();
        }

        public static async Task<List<BorrowRecord>> GetListOverdueAsync()
        {
            using var _context = new BookLibraryManagementProjectContext();
            return await _context.BorrowRecords
                .Include(b => b.User)
                .Include(b => b.Book)
                .Where(b => b.StatusId == 2 && b.PickupDeadline < DateTime.Now)
                .ToListAsync();
        }
    }
}
