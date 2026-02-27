using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace BookLibrary_Client.Controllers
{
    public class BookController : Controller
    {

        private readonly HttpClient client;
        private string BookApiUrl = "";
        private readonly IBookCategoryService _categoryService;
        private readonly IBookService _bookService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BookController(IBookCategoryService categoryService, IBookService bookService, IWebHostEnvironment webHostEnvironment)
        {
            client = new HttpClient();
            BookApiUrl = "https://localhost:7024/api/Books";
            _categoryService = categoryService;
            _bookService = bookService;
            _webHostEnvironment = webHostEnvironment;
        }


        [HttpGet]
        public async Task<IActionResult> DisplayBooks(int page = 1, string search = "", int? categoryId = null, string language = "")
        {
            int pageSize = 12;
            var books =  _bookService.GetBooksIsActiveAsync(page, pageSize, search, categoryId, language);
            ViewBag.RootCategories = _categoryService.GetCategories();
            return View(books);
        }

        [HttpGet]
        public async Task<IActionResult> DisplayBooksOfManager(int page = 1, string search = "", int? categoryId = null, string language = "")
        {
            int pageSize = 12;
            var books =  _bookService.GetBooksAsync(page, pageSize, search, categoryId, language);
            ViewBag.RootCategories = _categoryService.GetCategories();
            return View("DisplayBooks", books);
        }

        [HttpGet]
        public JsonResult GetChildCategories(int parentId)
        {
            var categories = _categoryService.GetChildCategories(parentId);
            return Json(categories);
        }


        [HttpGet("Book/DetailBook/{id}")]
        public async Task<IActionResult> DetailBook(Guid id)
        {
            var response = await client.GetAsync($"{BookApiUrl}/detail/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var book = JsonSerializer.Deserialize<DetailBookDTO>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            ViewBag.RootCategories = _categoryService.GetCategories();
            return View(book);

        }

        [HttpGet]
        public IActionResult Add()
        {
            var model = new AddBookDTO
            {
                CreatedAt = DateTime.Now,
                AddedById = User.FindFirstValue(ClaimTypes.NameIdentifier),
            };
            ViewBag.RootCategories = _categoryService.GetCategories();

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Add(AddBookDTO book, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RootCategories = _categoryService.GetCategories();
                return View(book);
            }

            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("Image", "Vui lòng chọn ảnh.");
                ViewBag.RootCategories = _categoryService.GetCategories();
                return View(book);
            }

            // ✅ Chuẩn bị MultipartFormDataContent
            using var multipartContent = new MultipartFormDataContent();

            // ✅ Thêm dữ liệu AddBookDTO vào từng phần (sử dụng key trùng tên thuộc tính DTO)
            multipartContent.Add(new StringContent(book.Title), "Title");
            multipartContent.Add(new StringContent(book.Author), "Author");
            multipartContent.Add(new StringContent(book.PublishedYear.ToString()), "PublishedYear");
            multipartContent.Add(new StringContent(book.Description), "Description");
            multipartContent.Add(new StringContent(book.CategoryId.ToString()), "CategoryId");
            multipartContent.Add(new StringContent(book.Quantity.ToString()), "Quantity");
            multipartContent.Add(new StringContent(book.Price.ToString()), "Price");
            multipartContent.Add(new StringContent(book.Language), "Language");
            multipartContent.Add(new StringContent(book.CreatedAt?.ToString("o") ?? DateTime.Now.ToString("o")), "CreatedAt");
            multipartContent.Add(new StringContent(book.AddedById ?? ""), "AddedById");

            // ✅ Thêm file ảnh
            var fileContent = new StreamContent(file.OpenReadStream());
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
            multipartContent.Add(fileContent, "file", file.FileName);

            // ✅ Gửi yêu cầu POST tới API
            var response = await client.PostAsync($"{BookApiUrl}/Create", multipartContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync(); // lấy nội dung lỗi
                ModelState.AddModelError(string.Empty, $"Lỗi khi gọi API: {errorMessage}");
                ViewBag.RootCategories = _categoryService.GetCategories();
                return View(book);
            }

            TempData["SuccessMessage"] = "Thêm sách thành công!";
            return RedirectToAction("Add");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatusAsync([FromBody] dynamic request)
        {
            if (request == null || request.id == null)
            {
                return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ!" });
            }

            Guid bookId = request.id;
            Console.WriteLine($"Received ID: {bookId}");

            var book = await _bookService.GetBookById(bookId);
            if (book == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy sách!" });
            }

            book.IsActive = !book.IsActive; // Đảo trạng thái
            await _bookService.UpdateBookAsync(book);

            return Json(new { success = true, status = book.IsActive });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleNewsStatusAsync(Guid id)
        {
            var response = await client.PostAsync($"{BookApiUrl}/ToggleStatus/{id}", null);

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest("Toggle status failed.");
            }

            // 👉 Gọi lại API để lấy dữ liệu sách mới nhất
            var bookResponse = await client.GetAsync($"{BookApiUrl}/detail/{id}");

            if (!bookResponse.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var responseString = await bookResponse.Content.ReadAsStringAsync();
            var book = JsonSerializer.Deserialize<DetailBookDTO>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            ViewBag.RootCategories = _categoryService.GetCategories();

            return View("DetailBook", book);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBookAsync([FromBody] Book updatedBook)
        {
            if (updatedBook == null)
            {
                return BadRequest(new { message = "Dữ liệu sách không hợp lệ", error = "Request body is null" });
            }

            Console.WriteLine($"Received Book Data: {Newtonsoft.Json.JsonConvert.SerializeObject(updatedBook)}");

            var existingBook = await _bookService.GetBookById(updatedBook.Id);
            if (existingBook == null)
            {
                return NotFound(new { message = "Không tìm thấy sách" });
            }

            // Update book properties
            existingBook.Title = updatedBook.Title;
            existingBook.Author = updatedBook.Author;
            existingBook.PublishedYear = updatedBook.PublishedYear;
            existingBook.Description = updatedBook.Description;
            existingBook.CategoryId = updatedBook.CategoryId;
            existingBook.Quantity = updatedBook.Quantity;
            existingBook.Price = updatedBook.Price;
            existingBook.Language = updatedBook.Language;

            await _bookService.UpdateBookAsync(existingBook);

            return Ok(new { message = "Cập nhật sách thành công!" });
        }


    }
}
