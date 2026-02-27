using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Security.Claims;

namespace BookLibarary_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IUserService _userService;

        public AccountsController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("GetUser")]
        public ActionResult GetUserFromDatabase([FromQuery] string email)
        {
            var user = _userService.GetUserFromDb(email);
            if(user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [HttpPost("CreateUser")]
        public ActionResult PostCreateUser([FromBody] CreateUserDTO model)
        {
            // Chèn user bằng lệnh SQL để kích hoạt trigger
            _userService.InsertUser(model.Email, model.Name);
            // Truy vấn lại user vừa tạo
            var newUser = _userService.GetUserFromDb(model.Email);

            if (newUser == null)
                return NotFound("Insert user is failed");

            //Uri tới tài nguyên vừa tạo
            return CreatedAtAction(nameof(GetUserFromDatabase), new { email = newUser.Email }, newUser);
        }

    }
}
