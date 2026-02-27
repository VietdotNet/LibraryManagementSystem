using BusinessObjects;
using DataTransferObjects;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace BookLibrary_Client.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient client;
        private string AccountApiUrl = "";

        public AccountController()
        {
            client = new HttpClient();
            AccountApiUrl = "https://localhost:7024/api/Accounts";
        }
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult SignIn()
        {
            var redirectUrl = Url.Action("GoogleResponse", "Account");
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!result.Succeeded)
            {
                return RedirectToAction("Login", "Account");
            }

            var claims = result.Principal.Identities.FirstOrDefault()?.Claims;

            // Lấy thông tin từ Google
            var email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var name = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

            if (email == null) return RedirectToAction("Login", "Account");

            var response = await client.GetAsync($"{AccountApiUrl}/GetUser?email={email}");

            User loginResult;

            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                loginResult = JsonSerializer.Deserialize<User>(responseString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            }
            else
            {
                // Create user
                var model = new CreateUserDTO { Email = email, Name = name };

                var content = new StringContent(
                    JsonSerializer.Serialize(model),
                    Encoding.UTF8,
                    "application/json"
                );

                var responseCreateUser = await client.PostAsync($"{AccountApiUrl}/CreateUser", content);
                var responseCreateContent = await responseCreateUser.Content.ReadAsStringAsync();

                loginResult = JsonSerializer.Deserialize<User>(responseCreateContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            // Tạo ClaimsIdentity và đăng nhập
            var claimsIdentity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, loginResult.FullName),
                new Claim(ClaimTypes.Email, loginResult.Email),
                new Claim(ClaimTypes.NameIdentifier, loginResult.Id),
                new Claim(ClaimTypes.Role, "User")
            }, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(30)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public async Task<IActionResult> ShowProfile()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Index", "Home");
            }

            var response = await client.GetAsync($"{AccountApiUrl}/GetUser?email={email}");

            if (!response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Home"); // Hoặc trang lỗi
            }


                var responseString = await response.Content.ReadAsStringAsync();
                var loginResult = JsonSerializer.Deserialize<UserProfileDTO>(responseString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });


            var user = new UserProfileDTO
            {
                Email = email,
                CreatedAt = loginResult.CreatedAt,
                PhoneNumber = loginResult.PhoneNumber,
                FullName = loginResult.FullName,
                StudentCode = ExtractStudentCode(email)
            };
          
            return View("EditProfile", user);

        }

        public static string ExtractStudentCode(string email)
        {
            // Tìm chuỗi bắt đầu bằng "he" + số (không phân biệt hoa thường)
            Match match = Regex.Match(email, @"he\d+", RegexOptions.IgnoreCase);
            return match.Success ? match.Value.ToUpper() : "Không xác định"; // Giá trị mặc định nếu không tìm thấy
        }
    }
}
