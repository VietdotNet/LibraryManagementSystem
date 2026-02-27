using DataTransferObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace BookLibrary_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffsController : ControllerBase
    {
        private readonly IBorrowRecordService _borrowRecordService;

        public StaffsController(IBorrowRecordService borrowRecordService)
        {
            _borrowRecordService = borrowRecordService;
        }

        [HttpGet("GetListBorrowRequest")]
        public async Task<ActionResult> GetListBorrowRequestAsync()
        {
            var borrowRequests = await _borrowRecordService.GetListRequestBorrowByStaff();

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                Title = br.Book.Title,
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListApprovedBorrowByStaff")]
        public async Task<ActionResult> GetListApprovedBorrowByStaffAsync()
        {
            var borrowRequests = await _borrowRecordService.GetListApprovedByStaffAsync();

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                Title = br.Book.Title,
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                ApprovedDate = br.ApprovedDate,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListRejectedBorrowByStaff")]
        public async Task<ActionResult> GetListRejectedBorrowByStaffAsync()
        {
            var borrowRequests = await _borrowRecordService.GetListRejectedByStaffAsync();

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                FullName = br.User.FullName,
                StudentCode = br.User.StudentCode,
                BorrowDate = br.BorrowDate,
                ApprovedDate = br.ApprovedDate,
                StatusName = br.Status.StatusName,
                Reason = br.Reason,
                BookId = br.BookId,
                Id = br.Id
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListBorrowingByStaff")]
        public async Task<ActionResult> GetListBorrowingByStaffAsync()
        {
            var borrowRequests = await _borrowRecordService.GetListBorrowingByStaffAsync();

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                ApprovedDate = br.ApprovedDate,
                DueDate = br.DueDate,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListReturnedByStaff")]
        public async Task<ActionResult> GetListReturnedByStaffAsync()
        {
            var borrowRequests = await _borrowRecordService.GetListReturnedByStaffAsync();

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                ReturnDate = br.ReturnDate,
                FineAmount = br.FineAmount,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListOverdueByStaff")]
        public async Task<ActionResult> GetListOverdueByStaffAsync()
        {
            var borrowRequests = await _borrowRecordService.GetListOverdueByStaffAsync();

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                DueDate = br.DueDate,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id
            }).ToList();

            return Ok(dtoList);
        }
    }
}
