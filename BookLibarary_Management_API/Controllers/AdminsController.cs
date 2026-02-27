using BusinessObjects;
using DataAccessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services;

namespace BookLibrary_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminsController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly BookLibraryManagementProjectContext _context;

        public AdminsController(IUserService userService, BookLibraryManagementProjectContext context)
        {
            _userService = userService;
            _context = context;
        }

        [HttpGet("ListStaffAndManager")]
        public async Task<ActionResult<IEnumerable<ManageUserDTO>>> GetUserIsStaffOrManager()
        {
            var users = await _userService.GetUserIsStaffOrManager();

            if (users == null || !users.Any())
            {
                return NotFound(new { message = "Không tìm thấy nhân viên hoặc quản lý." });
            }

            var userDtos = users.Select(user => new ManageUserDTO
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Dob = user.Dob,
                RoleName = user.Role?.Name ?? "Chưa gán vai trò",
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            }).ToList();

            return Ok(userDtos);
        }

        [HttpGet("Statistics")]
        public ActionResult Statistics()
        {
            var totalUsers = _context.Users.Count(x => x.RoleId == 2);
            var totalBooks = _context.Books.Sum(b => b.Quantity ?? 0);
            var totalFineAmount = _context.BorrowRecords.Sum(br => br.FineAmount ?? 0);
            var totalBookCategories = _context.Books.Select(b => b.CategoryId).Distinct().Count();

            // Lấy chi tiết mượn sách
            var borrowDetails = _context.BorrowRecords
     .Include(br => br.User)
     .Include(br => br.Status)
     .Where(br =>  br.Status.Id == 5) // bỏ qua những giá trị không hợp lệ
     .Select(br => new BorrowRecordDTO
     {
         Email = br.User.Email,
         ReturnDate = br.ReturnDate.HasValue ? br.ReturnDate.Value.ToString("yyyy-MM-dd") : "N/A",
         StatusName = br.Status.StatusName
     })

     .ToList();


            var model = new StatisticsDTO
            {
                TotalUsers = totalUsers,
                TotalBooks = totalBooks,
                TotalFineAmount = totalFineAmount,
                TotalBookCategories = totalBookCategories,
                BorrowDetails = borrowDetails
            };

            return Ok(model);
        }


        [HttpPost("CreateUser")]
        public ActionResult CreateUser([FromBody] CreateUserByAdminDTO dto)
        {
            _userService.CreateUser(dto.FullName, dto.Email, dto.RoleId);

            return Ok(dto);
        }

        [HttpDelete("DeleteUser/{Id}")]
        public ActionResult Delete(string Id)
        {
            var user = _userService.GetUserById(Id);
            if (user == null)
            {
                return NotFound();
            }

            _userService.DeleteUser(user);
            
            return NoContent();
        }



    }
}
