using Microsoft.VisualStudio.TestTools.UnitTesting;
using librarylib;

namespace TestProject1
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void AddBook_Test()
        {
            var lib = new Library();
            lib.AddBook(new Book { Title = "C#", ISBN = "1" });

            Assert.AreEqual(1, lib.Books.Count);
        }

        [TestMethod]
        public void RegisterBorrower_Test()
        {
            var lib = new Library();
            lib.RegisterBorrower(new Borrower { Name = "Sushma", LibraryCardNumber = "101" });

            Assert.AreEqual(1, lib.Borrowers.Count);
        }

        [TestMethod]
        public void BorrowBook_Test()
        {
            var lib = new Library();
            var book = new Book { ISBN = "1" };
            var user = new Borrower { LibraryCardNumber = "101" };

            lib.AddBook(book);
            lib.RegisterBorrower(user);
            lib.BorrowBook("1", "101");

            Assert.IsTrue(book.IsBorrowed);
        }

        [TestMethod]
        public void ReturnBook_Test()
        {
            var lib = new Library();
            var book = new Book { ISBN = "1" };
            var user = new Borrower { LibraryCardNumber = "101" };

            lib.AddBook(book);
            lib.RegisterBorrower(user);
            lib.BorrowBook("1", "101");
            lib.ReturnBook("1", "101");

            Assert.IsFalse(book.IsBorrowed);
        }
    }
}
