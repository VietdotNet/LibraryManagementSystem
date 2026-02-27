using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Security.Claims;
using System.Text.Json;
using System.Text;

namespace BookLibrary_Client.Controllers
{
    [Authorize]
    public class BorrowBooksController : Controller
    {
        private readonly HttpClient client;
        private string BorrowBooksApiUrl = "";

        public BorrowBooksController(IBorrowRecordService borrowService, IBookService bookService)
        {
            client = new HttpClient();
            BorrowBooksApiUrl = "https://localhost:7024/api/BorrowBooks";
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Borrow([FromBody] CreatRequestBorrowDTO borrowRecord)
        {
            if (borrowRecord == null || borrowRecord.BookId == Guid.Empty)
            {
                return BadRequest(new { message = "Dữ liệu mượn sách không hợp lệ!" });
            }

            try
            {

                // Gán thông tin người dùng đang đăng nhập
                borrowRecord.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                borrowRecord.StatusId = 1; // 1 = Chờ duyệt

                // Xử lý ngày mượn & hạn trả hợp lệ
                DateTime now = DateTime.Now;
                borrowRecord.BorrowDate = now;
                borrowRecord.PickupDeadline = now.AddDays(15).Date; // 15 ngày sau

                var content = new StringContent(
                   JsonSerializer.Serialize(borrowRecord),
                   Encoding.UTF8,
                   "application/json"
                );

                var response = await client.PostAsync($"{BorrowBooksApiUrl}/Borrow", content);
                if (!response.IsSuccessStatusCode)
                {
                    return BadRequest();
                }

                var responseString = await response.Content.ReadAsStringAsync();
                var dto = JsonSerializer.Deserialize<CreatRequestBorrowDTO>(responseString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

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
