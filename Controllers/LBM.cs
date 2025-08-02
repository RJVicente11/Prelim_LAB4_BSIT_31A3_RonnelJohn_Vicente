using Prelim_LAB4_BSIT_31A3_RonnelJohn_Vicente.Models;
using Microsoft.AspNetCore.Mvc;
using Prelim_LAB4_BSIT_31A3_RonnelJohn_Vicente.Models;

namespace Prelim_LAB4_BSIT_31A3_RonnelJohn_Vicente.Controllers
{
    public class LibraryController : Controller
    {
        // In-memory data for demo purposes
        static List<Author> Authors = new()
        {
            new Author { Id = 1, Name = "J.K. Rowling", Biography = "British author" },
            new Author { Id = 2, Name = "George Orwell", Biography = "English novelist" }
        };

        static List<Book> Books = new()
        {
            new Book { Id = 1, Title = "1984", ISBN = "123-A", AuthorId = 2 },
            new Book { Id = 2, Title = "Harry Potter", ISBN = "456-B", AuthorId = 1 }
        };

        static List<User> Users = new()
        {
            new User { Id = 1, Username = "alice", Email = "alice@example.com" }
        };

        static Library Library = new() { Location = "Main Branch", ListOfBooks = Books };

        // View all books
        public IActionResult Index()
        {
            return View(Library.ListOfBooks);
        }

        // Add a new book (for demo: hardcoded)
        public IActionResult AddBook()
        {
            var newBook = new Book { Id = 3, Title = "Animal Farm", ISBN = "789-C", AuthorId = 2 };
            Library.ListOfBooks.Add(newBook);
            return RedirectToAction("Index");
        }

        // Borrow a book
        public IActionResult Borrow(int userId, int bookId)
        {
            var book = Books.FirstOrDefault(b => b.Id == bookId);
            var user = Users.FirstOrDefault(u => u.Id == userId);

            if (book != null && user != null && !book.IsBorrowed)
            {
                book.IsBorrowed = true;
                user.BorrowedBookIds.Add(bookId);
            }

            return RedirectToAction("Index");
        }

        // Return a book
        public IActionResult Return(int userId, int bookId)
        {
            var book = Books.FirstOrDefault(b => b.Id == bookId);
            var user = Users.FirstOrDefault(u => u.Id == userId);

            if (book != null && user != null && book.IsBorrowed)
            {
                book.IsBorrowed = false;
                user.BorrowedBookIds.Remove(bookId);
            }

            return RedirectToAction("Index");
        }
    }
}
