using Microsoft.AspNetCore.Mvc;
using Office.DTO.Task;
using Office.Provider;
using System.Security.Claims;

namespace Office.Web.UI.Controllers {
    public class TaskController : BaseController {
        [HttpGet]
        public IActionResult Index(int page = 1) {
            var provider = TaskProvider.GetSingleton();
            var model = provider.GetTask("", page);
            ViewBag.CurrentPage = page;
            return View(model);
        }

        [HttpGet]
        public IActionResult MyTask(int page = 1) {
            var provider = TaskProvider.GetSingleton();
            string currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            var model = provider.GetTask(currentUser, page);
            ViewBag.CurrentPage = page;
            return View(model);
        }

        [HttpGet]
        public IActionResult Detail(string TaskId) {
            var provider = TaskProvider.GetSingleton();
            var model = provider.GetTaskDetail(TaskId);
            return View(model);
        }

        [HttpPost]
        public IActionResult Insert([FromBody] InsertTaskDTO dto) {
            try {
                if (ModelState.IsValid) {
                    var provider = TaskProvider.GetSingleton();
                    var accountProvider = AccountProvider.GetSingleton();                    
                    dto.TaskGiver = accountProvider.GetAccountEmployeeId(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
                    var model = provider.AssignNewTask(dto);
                    return Json(new { isException = false, data = model });
                }
            }
            catch (Exception ex) {
                return Json(new { isException = true, message = $"Terjadi kesalahan fetching data.\nError: {ex.Message}" });
            }
            var errors = GetValidationMessages(ModelState);
            return Json(new { isException = false, isValidation = true, validations = errors });
        }

        [HttpGet]
        public IActionResult GetStaffDropdown() {
            var provider = EmployeeProvider.GetSingleton();
            var model = provider.GetStaffOrPartTimerDropdown();
            return Json(new { isException = false, data = model });
        }
    }
}
