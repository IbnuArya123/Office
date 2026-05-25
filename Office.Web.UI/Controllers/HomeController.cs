using Microsoft.AspNetCore.Mvc;
using Office.Web.UI.Models;
using System.Diagnostics;

namespace Office.Web.UI.Controllers
{
    public class HomeController : Controller {
        public IActionResult Index() {
            return View();
        }
    }
}
