using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class BorrowRecordRepository : IBorrowRecordRepository
    {
        public Task CreateRequestBorrow(BorrowRecord record) => BorrowRecordDAO.CreateRequestBorrow(record);

        public Task<BorrowRecord?> GetBorrowRecordById(Guid id) => BorrowRecordDAO.GetBorrowRecordById(id);

        public Task<List<BorrowRecord>> GetListApprovedBorrowByStudentAsync(string Id) => BorrowRecordDAO.GetListApprovedBorrowByStudentAsync(Id);

        public Task<List<BorrowRecord>> GetListApprovedByStaffAsync() => BorrowRecordDAO.GetListApprovedByStaffAsync();

        public Task<List<BorrowRecord>> GetListBorrowingByStaffAsync() => BorrowRecordDAO.GetListBorrowingByStaffAsync();

        public Task<List<BorrowRecord>> GetListBorrowingByStudentAsync(string Id) => BorrowRecordDAO.GetListBorrowingByStudentAsync(Id);

        public Task<List<BorrowRecord>> GetListCanceledBorrowByStudentAsync(string Id) => BorrowRecordDAO.GetListCanceledBorrowByStudentAsync(Id);

        public Task<List<BorrowRecord>> GetListOverdueAsync() => BorrowRecordDAO.GetListOverdueAsync();

        public Task<List<BorrowRecord>> GetListOverdueByStaffAsync() => BorrowRecordDAO.GetListOverdueByStaffAsync();

        public Task<List<BorrowRecord>> GetListOverdueByStudentAsync(string Id) => BorrowRecordDAO.GetListOverdueByStudentAsync(Id);

        public Task<List<BorrowRecord>> GetListRejectedByStaffAsync() => BorrowRecordDAO.GetListRejectedByStaffAsync();

        public Task<List<BorrowRecord>> GetListRejectedByStaffAsync(string Id) => BorrowRecordDAO.GetListRejectedByStaffAsync(Id);

        public Task<List<BorrowRecord>> GetListRequestBorrowByStaff() => BorrowRecordDAO.GetListRequestBorrowByStaff();

        public Task<List<BorrowRecord>> GetListRequestBorrowByStudentAsync(string Id) => BorrowRecordDAO.GetListRequestBorrowByStudentAsync(Id);

        public Task<List<BorrowRecord>> GetListReturnedByStaffAsync() => BorrowRecordDAO.GetListReturnedByStaffAsync();

        public Task<List<BorrowRecord>> GetListReturnedByStudentAsync(string Id) => BorrowRecordDAO.GetListReturnedByStudentAsync(Id);

        public Task<List<BorrowRecord>> GetOverdueBorrowsAsync() => BorrowRecordDAO.GetOverdueBorrowsAsync();

        public Task Update(BorrowRecord record) => BorrowRecordDAO.Update(record);
    }
}
