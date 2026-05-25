using Microsoft.AspNetCore.Mvc;
using Office.DTO.Employee;
using Office.Provider;
using System.Security.Claims;

namespace Office.Web.UI.Controllers {
    public class EmployeeController : BaseController {
        [HttpGet]
        public IActionResult Index(int page = 1) {
            var provider = EmployeeProvider.GetSingleton();
            var currentRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            var model = provider.GetEmployeeTable(page, currentRole, currentUser);
            ViewBag.CurrentPage = page;
            return View(model);
        }

        [HttpGet]
        public IActionResult Details(string employeeId) {
            employeeId = (employeeId == null) ? "" : employeeId;
            var provider = EmployeeProvider.GetSingleton();
            var accProvider = AccountProvider.GetSingleton();
            var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            var currentRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            if (employeeId == "") {
                employeeId = accProvider.GetAccountEmployeeId(currentUser);
            }
            var model = provider.GetEmployeeDetail(employeeId, currentRole);
            return View(model);
        }

        [HttpPost]
        public IActionResult Resign(string employeeId) {
            try {
                var provider = EmployeeProvider.GetSingleton();
                provider.Resign(employeeId);
                return Ok(new { success = true});
            } catch (Exception ex) {
                return Json(new { isException = true, message = $"Terjadi kesalahan dalam fetching data.\nError: {ex.Message}" });
            }
        }

        [HttpGet]
        public IActionResult Insert() {            
            var provider = EmployeeProvider.GetSingleton();
            var accProvider = AccountProvider.GetSingleton();
            var dto = new InsertEmployeeDTO();
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            dto.EmployeeLevelDropdown = provider.GetEmployeeLevelDropdown(role);
            return View("Insert", dto);
        }

        [HttpPost]
        public IActionResult Insert(InsertEmployeeDTO dto) {
            var provider = EmployeeProvider.GetSingleton();
            var accProvider = AccountProvider.GetSingleton();
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            try {                
                if (ModelState.IsValid) {
                    provider.RegisterStaff(dto);
                    return RedirectToAction("Index");
                }                
                dto.EmployeeLevelDropdown = provider.GetEmployeeLevelDropdown(role);
                return View("Insert", dto);
            } catch (Exception ex) {
                dto.EmployeeLevelDropdown = provider.GetEmployeeLevelDropdown(role);
                ModelState.AddModelError("", ex.Message);
                return View("Insert", dto);
            }
        }

        [HttpGet]
        public IActionResult Update(string employeeId) {
            var provider = EmployeeProvider.GetSingleton();
            var accProvider = AccountProvider.GetSingleton();
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            var dto = provider.GetSingleEmployee(employeeId, role);
            dto.EmployeeLevelDropdown = provider.GetEmployeeLevelDropdown(role);
            return View("Update", dto);
        }

        [HttpPost]
        public IActionResult Update(UpdateEmployeeDTO dto) {
            var provider = EmployeeProvider.GetSingleton();
            var accProvider = AccountProvider.GetSingleton();
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            try {
                if (ModelState.IsValid) {
                    provider.UpdateEmployee(dto);
                    return RedirectToAction("Index");
                }
                dto.EmployeeLevelDropdown = provider.GetEmployeeLevelDropdown(role);
                return View("Update", dto);
            }
            catch (Exception ex) {
                dto.EmployeeLevelDropdown = provider.GetEmployeeLevelDropdown(role);
                ModelState.AddModelError("", ex.Message);
                return View("Update", dto);
            }
        }  
    }
}