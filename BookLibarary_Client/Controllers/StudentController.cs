using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Security.Claims;
using System.Text.Json;

namespace BookLibrary_Client.Controllers
{
    public class StudentController : Controller
    {
        private readonly IBorrowRecordService _borrowRecordService;
        private readonly HttpClient client;
        private string StudentApiUrl = "";
        public StudentController(IBorrowRecordService borrowRecordService)
        {
            client = new HttpClient();
            StudentApiUrl = "https://localhost:7024/api/Students";
            _borrowRecordService = borrowRecordService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListBorrowRequestAsync()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await client.GetAsync($"{StudentApiUrl}/GetListRequestBorrowByStudent/{Id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var borrowRequests = JsonSerializer.Deserialize<List<ListRequestBorrowByStudentDTO>>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return PartialView("_BorrowRequestList", borrowRequests);
        }

        [HttpPost]
        public async Task<IActionResult> CancelRequestBorrowByStudentAsync([FromBody] BorrowRecord record)
        {
            var borrowRecord = await _borrowRecordService.GetBorrowRecordById(record.Id);

            if (borrowRecord == null)
            {
                return Json(new { success = false, message = "Yêu cầu mượn không tồn tại!" });
            }

            borrowRecord.StatusId = 7; // 'Đã hủy yêu cầu'
            borrowRecord.Reason = record.Reason;

            await _borrowRecordService.Update(borrowRecord);

            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> ListCanceledBorrowByStudentAsync()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var response = await client.GetAsync($"{StudentApiUrl}/GetListCanceledBorrowByStudent/{Id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var canceledBorrows = JsonSerializer.Deserialize<List<ListRequestBorrowByStudentDTO>>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return PartialView("_CanceledBorrowList", canceledBorrows);
        }

        [HttpGet]
        public async Task<IActionResult> ListApprovedBorrowByStudentAsync()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var response = await client.GetAsync($"{StudentApiUrl}/GetListApprovedBorrowByStudent/{Id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var approvedBorrows = JsonSerializer.Deserialize<List<ListRequestBorrowByStudentDTO>>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return PartialView("_ApprovedBorrowList", approvedBorrows);
        }

        [HttpGet]
        public async Task<IActionResult> ListBorrowingByStudentAsync()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var response = await client.GetAsync($"{StudentApiUrl}/GetListBorrowingByStudent/{Id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var borrowingList = JsonSerializer.Deserialize<List<ListRequestBorrowByStudentDTO>>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return PartialView("_BorrowingList", borrowingList);
        }

        [HttpGet]
        public async Task<IActionResult> ListOverdueByStudentAsync()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var response = await client.GetAsync($"{StudentApiUrl}/GetListOverdueByStudent/{Id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var overdueList = JsonSerializer.Deserialize<List<ListRequestBorrowByStudentDTO>>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return PartialView("_OverdueList", overdueList);
        }

        [HttpGet]
        public async Task<IActionResult> ListReturnedByStudentAsync()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var response = await client.GetAsync($"{StudentApiUrl}/GetListReturnedByStudent/{Id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var returnedList = JsonSerializer.Deserialize<List<ListRequestBorrowByStudentDTO>>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return PartialView("_ReturnedList", returnedList);
        }

        [HttpGet]
        public async Task<IActionResult> ListRejectedByStaffAsync()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var response = await client.GetAsync($"{StudentApiUrl}/GetListRejectedByStudent/{Id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var rejectedList = JsonSerializer.Deserialize<List<ListRequestBorrowByStudentDTO>>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return PartialView("_RejectedBorrowList", rejectedList);
        }
    }
}
