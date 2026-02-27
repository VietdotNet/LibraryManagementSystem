using BusinessObjects;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class BorrowRecordService : IBorrowRecordService
    {
        private readonly IBorrowRecordRepository _repo;

        public BorrowRecordService(IBorrowRecordRepository repo)
        {
            _repo = repo;
        }

        public Task CreateRequestBorrow(BorrowRecord record) => _repo.CreateRequestBorrow(record);

        public async Task<BorrowRecord?> GetBorrowRecordById(Guid id) => await _repo.GetBorrowRecordById(id);

        public async Task<List<BorrowRecord>> GetListApprovedBorrowByStudentAsync(string Id) => await _repo.GetListApprovedBorrowByStudentAsync(Id);

        public async Task<List<BorrowRecord>> GetListApprovedByStaffAsync() => await _repo.GetListApprovedByStaffAsync();

        public async Task<List<BorrowRecord>> GetListBorrowingByStaffAsync() => await _repo.GetListBorrowingByStaffAsync();

        public async Task<List<BorrowRecord>> GetListBorrowingByStudentAsync(string Id) => await _repo.GetListBorrowingByStudentAsync(Id);

        public async Task<List<BorrowRecord>> GetListCanceledBorrowByStudentAsync(string Id) => await _repo.GetListCanceledBorrowByStudentAsync(Id);

        public async Task<List<BorrowRecord>> GetListOverdueAsync() => await _repo.GetListOverdueAsync();

        public async Task<List<BorrowRecord>> GetListOverdueByStaffAsync() => await _repo.GetListOverdueByStaffAsync();

        public async Task<List<BorrowRecord>> GetListOverdueByStudentAsync(string Id) => await _repo.GetListOverdueByStudentAsync(Id);

        public async Task<List<BorrowRecord>> GetListRejectedByStaffAsync() => await _repo.GetListRejectedByStaffAsync();

        public async Task<List<BorrowRecord>> GetListRejectedByStaffAsync(string Id) => await _repo.GetListRejectedByStaffAsync(Id);

        public async Task<List<BorrowRecord>> GetListRequestBorrowByStaff() => await _repo.GetListRequestBorrowByStaff();

        public async Task<List<BorrowRecord>> GetListRequestBorrowByStudentAsync(string Id) => await _repo.GetListRequestBorrowByStudentAsync(Id);

        public async Task<List<BorrowRecord>> GetListReturnedByStaffAsync() => await _repo.GetListReturnedByStaffAsync();

        public async Task<List<BorrowRecord>> GetListReturnedByStudentAsync(string Id) => await _repo.GetListReturnedByStudentAsync(Id);

        public async Task<List<BorrowRecord>> GetOverdueBorrowsAsync() => await _repo.GetOverdueBorrowsAsync();

        public async Task Update(BorrowRecord record) => await _repo.Update(record);
    }
}
