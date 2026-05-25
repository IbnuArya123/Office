using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Office.DTO.Account;
using Office.Provider;
using System.Security.Claims;

namespace Office.Web.UI.Controllers {
    public class AccountController : BaseController {
        [HttpGet]
        public ActionResult Login() {
            var dto = new LoginDTO();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO dto) {
            try {
                if(ModelState.IsValid) {
                    var provider = AccountProvider.GetSingleton();
                    bool isAuthenticated = provider.IsAuthenticated(dto);
                    if (isAuthenticated) {
                        var claimPrincipal = GetClaims(dto);
                        await HttpContext.SignInAsync(claimPrincipal);

                        return RedirectToAction("Index", "Home");
                    }
                }
            }
            catch (Exception ex) {
                return Json(new { isException = true, message = $"Terjadi kesalahan dalam fetching data. {ex.Message}" });
            }
            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> Logout() {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        private ClaimsPrincipal GetClaims(LoginDTO dto) {
            var provider = AccountProvider.GetSingleton();
            var role = provider.GetAccountRole(dto.Username);
            var name = provider.GetUserFullName(dto.Username);
            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, dto.Username),
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.Name, name)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            return principal;
        }

        [HttpPost]
        public IActionResult ChangePassword([FromBody] ChangePasswordDTO dto) {
            try {
                var provider = AccountProvider.GetSingleton();
                dto.Username = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
                ModelState.Clear();
                if (TryValidateModel(dto)) {
                    provider.ChangePassword(dto);
                    return Json(new { isException = false, isValidation = false, data = dto });
                }
            } catch (Exception ex) {
                return Json(new { isException = true, message = $"Terjadi kesalahan dalam fetching data.\nError: {ex.Message}" });
            }
            var errors = GetValidationMessages(ModelState);
            return Json(new { isException = false, isValidation = true, validations = errors });
        }
    }
}
