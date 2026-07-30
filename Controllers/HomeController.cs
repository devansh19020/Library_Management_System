using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Helpers;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Dashboard()
        {
            var userName =
                HttpContext.Session.GetString("UserName");

            var role =
                HttpContext.Session.GetString("Role");


            if (userName == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }


            if (role == "Teacher")
            {
                return RedirectToAction(
                    "Dashboard",
                    "Teacher"
                );
            }


            if (role == "Librarian")
            {
                return RedirectToAction(
                    "Dashboard",
                    "Librarian"
                );
            }


            var analytics =
                HttpContext.Session
                    .GetObject<UserAnalytics>("Analytics")
                ?? new UserAnalytics();


            ViewBag.UserName = userName;

            ViewBag.BooksBorrowed =
                analytics.TotalBooksBorrowed;

            ViewBag.MagazinesBorrowed =
                analytics.TotalMagazinesBorrowed;

            ViewBag.NewspapersRead =
                analytics.TotalNewspapersRead;

            ViewBag.FavouriteGenre =
                analytics.BookGenres.Any()
                ? analytics.BookGenres
                    .OrderByDescending(x => x.Value)
                    .First().Key
                : "Start exploring";


            return View();
        }
    }
}