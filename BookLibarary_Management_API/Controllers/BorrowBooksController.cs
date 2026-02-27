using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Security.Claims;

namespace BookLibrary_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowBooksController : ControllerBase
    {
        private readonly IBorrowRecordService _borrowService;
        private readonly IBookService _bookService; // Thêm BookService để kiểm tra số lượng sách

        public BorrowBooksController(IBorrowRecordService borrowService, IBookService bookService)
        {
            _borrowService = borrowService;
            _bookService = bookService;
        }

        [HttpPost("Borrow")]
        public async Task<ActionResult> Borrow([FromBody] CreatRequestBorrowDTO borrowRecord)
        {
            if (borrowRecord == null || borrowRecord.BookId == Guid.Empty)
            {
                return BadRequest(new { message = "Dữ liệu mượn sách không hợp lệ!" });
            }

            try
            {
                // Log kiểm tra
                Console.WriteLine($"Mượn sách: {borrowRecord.BookId}, Người dùng: {borrowRecord.UserId}, Hạn trả: {borrowRecord.PickupDeadline}");

                var requestBorrow = new BorrowRecord
                {
                    UserId = borrowRecord.UserId,
                    StatusId = borrowRecord.StatusId,
                    BorrowDate = borrowRecord.BorrowDate,
                    PickupDeadline = borrowRecord.PickupDeadline,
                    Id = borrowRecord.Id,
                    BookId = borrowRecord.BookId
                };

                // Ghi nhận yêu cầu mượn sách vào DB
                await _borrowService.CreateRequestBorrow(requestBorrow);

                return Ok(new { message = "Mượn sách thành công!", borrowRecord });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xử lý yêu cầu mượn sách: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi hệ thống khi mượn sách!", details = ex.Message });
            }
        }
    }
}
