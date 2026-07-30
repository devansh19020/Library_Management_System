using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (string.IsNullOrEmpty(model.Name) ||
                string.IsNullOrEmpty(model.Password) ||
                string.IsNullOrEmpty(model.Role))
            {
                ViewBag.Error = "Please fill all fields.";
                return View(model);
            }


            HttpContext.Session.SetString(
                "UserName",
                model.Name
            );

            HttpContext.Session.SetString(
                "Role",
                model.Role
            );


            if (model.Role == "Librarian")
            {
                return RedirectToAction(
                    "Dashboard",
                    "Librarian"
                );
            }


            if (model.Role == "Teacher")
            {
                return RedirectToAction(
                    "Dashboard",
                    "Teacher"
                );
            }


            return RedirectToAction(
                "Dashboard",
                "Home"
            );
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}