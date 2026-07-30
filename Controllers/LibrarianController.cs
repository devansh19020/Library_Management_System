using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class LibrarianController : Controller
    {
        public IActionResult Dashboard()
        {
            var userName =
                HttpContext.Session.GetString("UserName");

            var role =
                HttpContext.Session.GetString("Role");


            if (userName == null ||
                role != "Librarian")
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }


            ViewBag.UserName = userName;

            ViewBag.TotalBooks = 7;

            ViewBag.TotalMagazines = 5;

            ViewBag.TotalNewspapers = 4;

            ViewBag.IssuedItems = 0;


            return View();
        }
    }
}