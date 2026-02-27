using BusinessObjects;
using DataAccessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Services;

namespace BookLibrary_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookCategoryService _categoryService;
        private readonly IBookService _bookService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BooksController(IBookCategoryService categoryService, IBookService bookService, IWebHostEnvironment webHostEnvironment)
        {
            _categoryService = categoryService;
            _bookService = bookService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("detail/{id}")]
        public async Task<ActionResult> GetBookById(Guid id)
        {
            var book = await _bookService.GetBookById(id);
            if(book == null)
            {
                return NotFound();
            }

            var result = new DetailBookDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Image = book.Image,
                Language = book.Language,
                PublishedYear = book.PublishedYear,
                Description = book.Description,
                Quantity = book.Quantity,
                BorrowedQuantity = book.BorrowedQuantity,
                AvailableQuantity = book.AvailableQuantity,
                IsActive = book.IsActive,
                Price = book.Price,
                CategoryName = book.Category.Name,
                AddedById = book.AddedById,
                CategoryId = book.CategoryId,
            };

            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<ActionResult> AddAsync([FromForm] AddBookDTO book, [FromForm] IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var fileName = Path.GetFileName(file.FileName);
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder); // ✅ Tạo thư mục nếu chưa có
                }

                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                book.Image = "/images/" + fileName;
            }

             await _bookService.AddBookAsync(book,file);

             return Ok(book);
        }

        [HttpPost("ToggleStatus")]
        public async Task<ActionResult> ToggleStatusAsync([FromBody] dynamic request)
        {
            if (request == null || request.id == null)
            {
                return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ!" });
            }

            Guid bookId = request.id;

            var book = await _bookService.GetBookById(bookId);
            if (book == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy sách!" });
            }

            book.IsActive = !book.IsActive; // Đảo trạng thái
            await _bookService.UpdateBookAsync(book);

            return Ok(new { success = true, status = book.IsActive });
        }

        [HttpPost("ToggleStatus/{id}")]
        public async Task<ActionResult> ToggleNewsStatusAsync(Guid id)
        {
            var book = await _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound();
            }

            // Đảo ngược trạng thái NewsStatus
            book.IsActive = !book.IsActive;

            await _bookService.UpdateBookAsync(book);

            return Ok(new { success = true, status = book.IsActive });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateBookAsync([FromBody] Book updatedBook)
        {
            if (updatedBook == null)
            {
                return BadRequest(new { message = "Dữ liệu sách không hợp lệ", error = "Request body is null" });
            }

            Console.WriteLine($"Received Book Data: {JsonConvert.SerializeObject(updatedBook)}"); 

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
