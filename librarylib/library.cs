using System.Collections.Generic;
using System.Linq;

namespace librarylib
{
    public class Library
    {
        public List<Book> Books { get; set; } = new List<Book>();
        public List<Borrower> Borrowers { get; set; } = new List<Borrower>();

        public void AddBook(Book book) => Books.Add(book);

        public void RegisterBorrower(Borrower borrower) => Borrowers.Add(borrower);

        public void BorrowBook(string isbn, string card)
        {
            var book = Books.FirstOrDefault(b => b.ISBN == isbn);
            var user = Borrowers.FirstOrDefault(b => b.LibraryCardNumber == card);

            if (book != null && user != null)
                user.BorrowBook(book);
        }

        public void ReturnBook(string isbn, string card)
        {
            var book = Books.FirstOrDefault(b => b.ISBN == isbn);
            var user = Borrowers.FirstOrDefault(b => b.LibraryCardNumber == card);

            if (book != null && user != null)
                user.ReturnBook(book);
        }
    }
}