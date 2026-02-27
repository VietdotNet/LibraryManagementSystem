using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public interface IBorrowRecordRepository
    {
        Task CreateRequestBorrow(BorrowRecord record);

        Task<List<BorrowRecord>> GetListRequestBorrowByStaff();

        Task<BorrowRecord?> GetBorrowRecordById(Guid id);

        Task Update(BorrowRecord record);

        Task<List<BorrowRecord>> GetListApprovedByStaffAsync();

        Task<List<BorrowRecord>> GetListRejectedByStaffAsync();

        Task<List<BorrowRecord>> GetListBorrowingByStaffAsync();

        Task<List<BorrowRecord>> GetListReturnedByStaffAsync();

        Task<List<BorrowRecord>> GetListOverdueByStaffAsync();

        Task<List<BorrowRecord>> GetListRequestBorrowByStudentAsync(string Id);

        Task<List<BorrowRecord>> GetListCanceledBorrowByStudentAsync(string Id);

        Task<List<BorrowRecord>> GetListApprovedBorrowByStudentAsync(string Id);

        Task<List<BorrowRecord>> GetListBorrowingByStudentAsync(string Id);

        Task<List<BorrowRecord>> GetListOverdueByStudentAsync(string Id);

        Task<List<BorrowRecord>> GetListReturnedByStudentAsync(string Id);

        Task<List<BorrowRecord>> GetListRejectedByStaffAsync(string Id);

        Task<List<BorrowRecord>> GetOverdueBorrowsAsync();

        Task<List<BorrowRecord>> GetListOverdueAsync();
    }
}
