using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Helpers;

namespace LibraryManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            var analytics =
                HttpContext.Session
                    .GetObject<UserAnalytics>("Analytics")
                ?? new UserAnalytics();


            ViewBag.FavouriteGenre =
                analytics.BookGenres.Any()
                    ? analytics.BookGenres
                        .OrderByDescending(x => x.Value)
                        .First().Key
                    : "No data yet";


            ViewBag.FavouriteMagazine =
                analytics.MagazinePreferences.Any()
                    ? analytics.MagazinePreferences
                        .OrderByDescending(x => x.Value)
                        .First().Key
                    : "No data yet";


            return View(analytics);
        }
    }
}