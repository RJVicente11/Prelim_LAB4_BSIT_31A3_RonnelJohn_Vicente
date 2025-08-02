namespace Prelim_LAB4_BSIT_31A3_RonnelJohn_Vicente.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Biography { get; set; } = "";
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string ISBN { get; set; } = "";
        public int AuthorId { get; set; }
        public bool IsBorrowed { get; set; } = false;
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";

        public List<int> BorrowedBookIds { get; set; } = new();
    }

    public class Library
    {
        public string Location { get; set; } = "";
        public List<Book> ListOfBooks { get; set; } = new();
    }
}
