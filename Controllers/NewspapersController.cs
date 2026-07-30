using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Helpers;

namespace LibraryManagementSystem.Controllers
{
    public class NewspapersController : Controller
    {
        // Temporary newspaper data
        // Later this can be moved to a database
        private static List<Newspaper> newspapers = new()
        {
            new Newspaper
            {
                Id = 1,
                Name = "The Times of India",
                Language = "English",
                Date = "27 July 2026"
            },

            new Newspaper
            {
                Id = 2,
                Name = "The Hindu",
                Language = "English",
                Date = "27 July 2026"
            },

            new Newspaper
            {
                Id = 3,
                Name = "Dainik Bhaskar",
                Language = "Hindi",
                Date = "27 July 2026"
            },

            new Newspaper
            {
                Id = 4,
                Name = "Hindustan Times",
                Language = "English",
                Date = "27 July 2026"
            },

            new Newspaper
            {
                Id = 5,
                Name = "Dainik Jagran",
                Language = "Hindi",
                Date = "27 July 2026"
            }
        };


        // ==========================================
        // NEWSPAPER LIST
        // ==========================================

        public IActionResult Index()
        {
            var userName =
                HttpContext.Session.GetString("UserName");

            if (userName == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            return View(newspapers);
        }


        // ==========================================
        // CREATE NEWSPAPER PAGE
        // LIBRARIAN ONLY
        // ==========================================

        [HttpGet]
        public IActionResult Create()
        {
            var role =
                HttpContext.Session.GetString("Role");


            if (role != "Librarian")
            {
                return RedirectToAction("Index");
            }


            return View();
        }


        // ==========================================
        // ADD NEWSPAPER
        // LIBRARIAN ONLY
        // ==========================================

        [HttpPost]
        public IActionResult Create(Newspaper newspaper)
        {
            var role =
                HttpContext.Session.GetString("Role");


            if (role != "Librarian")
            {
                return RedirectToAction("Index");
            }


            if (string.IsNullOrWhiteSpace(newspaper.Name) ||
                string.IsNullOrWhiteSpace(newspaper.Language) ||
                string.IsNullOrWhiteSpace(newspaper.Date))
            {
                ViewBag.Error =
                    "Please fill all fields.";

                return View(newspaper);
            }


            // Generate ID
            newspaper.Id =
                newspapers.Count == 0
                    ? 1
                    : newspapers.Max(n => n.Id) + 1;


            // Add newspaper
            newspapers.Add(newspaper);


            TempData["Success"] =
                "Newspaper added successfully.";


            return RedirectToAction("Index");
        }


        // ==========================================
        // READ NEWSPAPER
        // STUDENT / TEACHER ONLY
        // ==========================================

        [HttpPost]
        public IActionResult Read(int id)
        {
            var role =
                HttpContext.Session.GetString("Role");


            // Librarian does not use reader action
            if (role == "Librarian")
            {
                return RedirectToAction("Index");
            }


            var newspaper =
                newspapers.FirstOrDefault(
                    n => n.Id == id
                );


            if (newspaper == null)
            {
                return RedirectToAction("Index");
            }


            // Get existing analytics
            var analytics =
                HttpContext.Session
                    .GetObject<UserAnalytics>(
                        "Analytics"
                    )
                ?? new UserAnalytics();


            // Increase newspaper read count
            analytics.TotalNewspapersRead++;


            // Save analytics
            HttpContext.Session.SetObject(
                "Analytics",
                analytics
            );


            TempData["Success"] =
                $"{newspaper.Name} opened successfully.";


            return RedirectToAction("Index");
        }
    }
}