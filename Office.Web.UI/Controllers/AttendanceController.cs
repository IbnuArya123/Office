using Microsoft.AspNetCore.Mvc;
using Office.DTO.Attendance;
using Office.Provider;
using System.Security.Claims;

namespace Office.Web.UI.Controllers {
    public class AttendanceController : BaseController {
        [HttpGet]
        public IActionResult Index() {
            return View();
        }

        [HttpGet]
        public IActionResult isSignedIn() {
            var provider = AttendanceProvider.GetSingleton();
            var accProvider = AccountProvider.GetSingleton();
            var currentUser = accProvider.GetAccountEmployeeId(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
            var model = provider.IsSignIn(currentUser);
            return Json(new { isException = false, data = model });
        }

        [HttpPost]
        public IActionResult SignIn([FromBody] SignInSignOutDTO dto) {            
            var accProvider = AccountProvider.GetSingleton();
            dto.EmployeeId = accProvider.GetAccountEmployeeId(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
            var provider = AttendanceProvider.GetSingleton();
            provider.SignIn(dto);
            return Json(new { isException = false, data = "Success" });
        }

        [HttpPost]
        public IActionResult SignOut([FromBody] SignInSignOutDTO dto) {            
            var accProvider = AccountProvider.GetSingleton();
            dto.EmployeeId = accProvider.GetAccountEmployeeId(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
            ModelState.Clear();
            if (TryValidateModel(dto)) {
                var provider = AttendanceProvider.GetSingleton();
                provider.SignOut(dto);
                return Json(new { isException = false, data = "Success" });
            }
            var errors = GetValidationMessages(ModelState);
            return Json(new { isException = false, isValidation = true, validations = errors });
        }

        [HttpPost]
        public IActionResult GetAttendance([FromBody] AttendanceMonthAndYearDTO dto, int page = 1) {
            try {
                var provider = AttendanceProvider.GetSingleton();
                var accProvider = AccountProvider.GetSingleton();
                dto.EmployeeId = accProvider.GetAccountEmployeeId(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
                var model = provider.GetEmployeeAttendance(dto, page);
                return Json(new { isException = false, data = model });
            }
            catch (Exception ex) {
                return Json(new { isException = true, message = $"Terjadi kesalahan dalam fetching data\nError: {ex.Message}" });
            }
        }

        [HttpGet]
        public IActionResult GetYearDropdown() {
            var provider = AttendanceProvider.GetSingleton();
            var model = provider.GetYearDropdown();
            return Json(new { isException = false, data = model });
        }

        [HttpGet]
        public IActionResult GetMonthDropdown() {
            var provider = AttendanceProvider.GetSingleton();
            var model = provider.GetMonthDropdown();
            return Json(new { isException = false, data = model });
        }
    }
}
