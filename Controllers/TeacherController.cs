using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Helpers;

namespace LibraryManagementSystem.Controllers
{
    public class TeacherController : Controller
    {
        public IActionResult Dashboard()
        {
            var userName =
                HttpContext.Session.GetString("UserName");

            var role =
                HttpContext.Session.GetString("Role");


            if (userName == null ||
                role != "Teacher")
            {
                return RedirectToAction(
                    "Login",
                    "Account"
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