using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Helpers;

namespace LibraryManagementSystem.Controllers
{
    public class MagazinesController : Controller
    {
        private static List<Magazine> magazines = new()
        {
            new Magazine
            {
                Id = 1,
                Title = "National Geographic",
                Author = "National Geographic Society",
                Category = "Science",
                Date = "July 2026"
            },

            new Magazine
            {
                Id = 2,
                Title = "TIME",
                Author = "TIME Editorial",
                Category = "News",
                Date = "July 2026"
            },

            new Magazine
            {
                Id = 3,
                Title = "Forbes",
                Author = "Forbes Media",
                Category = "Business",
                Date = "June 2026"
            },

            new Magazine
            {
                Id = 4,
                Title = "Wired",
                Author = "Wired Editorial",
                Category = "Technology",
                Date = "July 2026"
            },

            new Magazine
            {
                Id = 5,
                Title = "Vogue",
                Author = "Condé Nast",
                Category = "Lifestyle",
                Date = "July 2026"
            }
        };


        public IActionResult Index()
        {
            return View(magazines);
        }


        [HttpPost]
        public IActionResult Borrow(int id)
        {
            var magazine =
                magazines.FirstOrDefault(m => m.Id == id);

            if (magazine == null)
            {
                return RedirectToAction("Index");
            }

            magazine.IsBorrowed = true;


            var analytics =
                HttpContext.Session
                    .GetObject<UserAnalytics>("Analytics")
                ?? new UserAnalytics();


            analytics.TotalMagazinesBorrowed++;


            if (
                analytics.MagazinePreferences
                    .ContainsKey(magazine.Category)
            )
            {
                analytics.MagazinePreferences[
                    magazine.Category
                ]++;
            }
            else
            {
                analytics.MagazinePreferences[
                    magazine.Category
                ] = 1;
            }


            HttpContext.Session.SetObject(
                "Analytics",
                analytics
            );


            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Return(int id)
        {
            var magazine =
                magazines.FirstOrDefault(m => m.Id == id);

            if (magazine != null)
            {
                magazine.IsBorrowed = false;
            }

            return RedirectToAction("Index");
        }
    }
}