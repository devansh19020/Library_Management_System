using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Helpers;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private static List<Book> books = new()
        {
            new Book
            {
                Id = 1,
                Title = "The Alchemist",
                Author = "Paulo Coelho",
                ISBN = "978-0062315007",
                PublishedDate = new DateTime(1988, 5, 1),
                Category = "Fiction",
                IsBorrowed = false
            },

            new Book
            {
                Id = 2,
                Title = "Sapiens: A Brief History of Humankind",
                Author = "Yuval Noah Harari",
                ISBN = "978-0062316097",
                PublishedDate = new DateTime(2011, 2, 4),
                Category = "History",
                IsBorrowed = false
            },

            new Book
            {
                Id = 3,
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                ISBN = "978-0547928227",
                PublishedDate = new DateTime(1937, 9, 21),
                Category = "Fiction",
                IsBorrowed = true
            },

            new Book
            {
                Id = 4,
                Title = "Thinking, Fast and Slow",
                Author = "Daniel Kahneman",
                ISBN = "978-0374533557",
                PublishedDate = new DateTime(2011, 10, 25),
                Category = "Psychology",
                IsBorrowed = false
            },

            new Book
            {
                Id = 5,
                Title = "Atomic Habits",
                Author = "James Clear",
                ISBN = "978-0735211292",
                PublishedDate = new DateTime(2018, 10, 16),
                Category = "Self Development",
                IsBorrowed = false
            },

            new Book
            {
                Id = 6,
                Title = "Introduction to Algorithms",
                Author = "Thomas H. Cormen",
                ISBN = "978-0262033848",
                PublishedDate = new DateTime(2009, 7, 31),
                Category = "Computer Science",
                IsBorrowed = false
            },

            new Book
            {
                Id = 7,
                Title = "The Power of Habit",
                Author = "Charles Duhigg",
                ISBN = "978-0812981605",
                PublishedDate = new DateTime(2012, 2, 28),
                Category = "Self Development",
                IsBorrowed = false
            }
        };


        // =====================================
        // BOOK LIST
        // =====================================

        public IActionResult Index()
        {
            var userName =
                HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            return View(books);
        }


        // =====================================
        // CREATE BOOK PAGE
        // LIBRARIAN ONLY
        // =====================================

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


        // =====================================
        // CREATE BOOK
        // =====================================

        [HttpPost]
        public IActionResult Create(Book book)
        {
            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Librarian")
            {
                return RedirectToAction("Index");
            }


            if (string.IsNullOrWhiteSpace(book.Title) ||
                string.IsNullOrWhiteSpace(book.Author))
            {
                ViewBag.Error =
                    "Please enter the book title and author.";

                return View(book);
            }


            book.Id =
                books.Count == 0
                    ? 1
                    : books.Max(b => b.Id) + 1;


            book.IsBorrowed = false;


            if (book.PublishedDate == default)
            {
                book.PublishedDate = DateTime.Today;
            }


            books.Add(book);


            TempData["Success"] =
                "Book added successfully.";


            return RedirectToAction("Index");
        }


        // =====================================
        // BORROW BOOK
        // =====================================

        [HttpPost]
        public IActionResult Borrow(int id)
        {
            var role =
                HttpContext.Session.GetString("Role");


            if (role == "Librarian")
            {
                return RedirectToAction("Index");
            }


            var book =
                books.FirstOrDefault(
                    b => b.Id == id
                );


            if (book == null)
            {
                return RedirectToAction("Index");
            }


            if (!book.IsBorrowed)
            {
                book.IsBorrowed = true;


                var analytics =
                    HttpContext.Session
                        .GetObject<UserAnalytics>("Analytics")
                    ?? new UserAnalytics();


                analytics.TotalBooksBorrowed++;


                if (!string.IsNullOrWhiteSpace(book.Category))
                {
                    if (analytics.BookGenres.ContainsKey(book.Category))
                    {
                        analytics.BookGenres[book.Category]++;
                    }
                    else
                    {
                        analytics.BookGenres[book.Category] = 1;
                    }
                }


                HttpContext.Session.SetObject(
                    "Analytics",
                    analytics
                );


                TempData["Success"] =
                    $"{book.Title} borrowed successfully.";
            }


            return RedirectToAction("Index");
        }


        // =====================================
        // RETURN BOOK
        // =====================================

        [HttpPost]
        public IActionResult Return(int id)
        {
            var role =
                HttpContext.Session.GetString("Role");


            if (role == "Librarian")
            {
                return RedirectToAction("Index");
            }


            var book =
                books.FirstOrDefault(
                    b => b.Id == id
                );


            if (book != null)
            {
                book.IsBorrowed = false;

                TempData["Success"] =
                    $"{book.Title} returned successfully.";
            }


            return RedirectToAction("Index");
        }
    }
}