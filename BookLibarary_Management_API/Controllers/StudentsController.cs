using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace BookLibrary_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IBorrowRecordService _borrowRecordService;

        public StudentsController(IBorrowRecordService borrowRecordService)
        {
            _borrowRecordService = borrowRecordService;
        }

        [HttpGet("GetListRequestBorrowByStudent/{Id}")]
        public async Task<ActionResult> GetListRequestBorrowByStudentAsync(string Id)
        {
            var borrowRequests = await _borrowRecordService.GetListRequestBorrowByStudentAsync(Id);

            if (borrowRequests == null)
            {
                return NotFound();
            }
            
            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                Title = br.Book.Title,
                Email = br.User.Email,
                StudentCode = br.User.StudentCode,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListCanceledBorrowByStudent/{Id}")]
        public async Task<ActionResult> GetListCanceledBorrowByStudentAsync(string Id)
        {
            var borrowRequests = await _borrowRecordService.GetListCanceledBorrowByStudentAsync(Id);

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                Title = br.Book.Title,
                StudentCode = br.User.StudentCode,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id,
                Reason = br.Reason,
                FullName = br.User.FullName

            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListApprovedBorrowByStudent/{Id}")]
        public async Task<ActionResult> GetListApprovedBorrowByStudentAsync(string Id)
        {
            var borrowRequests = await _borrowRecordService.GetListApprovedBorrowByStudentAsync(Id);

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
                Id = br.Id,
                ApprovedDate = br.ApprovedDate

            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListBorrowingByStudent/{Id}")]
        public async Task<ActionResult> GetListBorrowingByStudentAsync(string Id)
        {
            var borrowRequests = await _borrowRecordService.GetListBorrowingByStudentAsync(Id);

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                StudentCode = br.User.StudentCode,
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id,
                ApprovedDate = br.ApprovedDate,
                DueDate = br.DueDate

            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListOverdueByStudent/{Id}")]
        public async Task<ActionResult> GetListOverdueByStudentAsync(string Id)
        {
            var borrowRequests = await _borrowRecordService.GetListOverdueByStudentAsync(Id);

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                Title = br.Book.Title,
                StudentCode = br.User.StudentCode,
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id,
                DueDate = br.DueDate

            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListReturnedByStudent/{Id}")]
        public async Task<ActionResult> GetListReturnedByStudentAsync(string Id)
        {
            var borrowRequests = await _borrowRecordService.GetListReturnedByStudentAsync(Id);

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                StudentCode = br.User.StudentCode,
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                PickupDeadline = br.PickupDeadline,
                ReturnDate = br.ReturnDate,
                FineAmount = br.FineAmount,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id,

            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("GetListRejectedByStudent/{Id}")]
        public async Task<ActionResult> GetListRejectedByStudentAsync(string Id)
        {
            var borrowRequests = await _borrowRecordService.GetListRejectedByStaffAsync(Id);

            if (borrowRequests == null)
            {
                return NotFound();
            }

            var dtoList = borrowRequests.Select(br => new ListRequestBorrowByStudentDTO
            {
                StudentCode = br.User.StudentCode,
                Email = br.User.Email,
                BorrowDate = br.BorrowDate,
                ApprovedDate = br.ApprovedDate,
                Reason = br.Reason,
                StatusName = br.Status.StatusName,
                BookId = br.BookId,
                Id = br.Id,

            }).ToList();

            return Ok(dtoList);
        }
    }
}
