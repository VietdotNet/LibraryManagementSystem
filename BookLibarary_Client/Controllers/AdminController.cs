using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace BookLibrary_Client.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient client;
        private string AdminApiUrl = "";
        public AdminController()
        {
            client = new HttpClient();
            AdminApiUrl = "https://localhost:7024/api/Admins";
        }

        public async Task<IActionResult> IndexAsync()
        {

            var response = await client.GetAsync($"{AdminApiUrl}/ListStaffAndManager");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<ManageUserDTO>>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> StatisticsAsync()
        {
            var response = await client.GetAsync($"{AdminApiUrl}/Statistics");
            if (!response.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var dto = JsonSerializer.Deserialize<StatisticsDTO>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUserAsync(CreateUserByAdminDTO user)
        {
            var content = new StringContent(
               JsonSerializer.Serialize(user),
               Encoding.UTF8,
               "application/json"
           );
            var response = await client.PostAsync($"{AdminApiUrl}/CreateUser", content);
            if (!response.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var dto = JsonSerializer.Deserialize<CreateUserByAdminDTO>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            TempData["SuccessMessage"] = "Tạo người dùng thành công!";
            return RedirectToAction(nameof(Create)); // Quay lại trang tạo
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAsync(string Id)
        {
            var response = await client.DeleteAsync($"{AdminApiUrl}/DeleteUser/{Id}");
            if (!response.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            TempData["SuccessMessage"] = "Xóa người dùng thành công!";
            return RedirectToAction("Index");
        }


    }
}
