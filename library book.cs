using System;
using System.Collections.Generic;
using System.Linq;

namespace libraryp
{
    class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int CopiesAvailable { get; set; }
    }

    class Library
    {
        private List<Book> books;

        public Library()
        {
            // Dummy book data
            books = new List<Book>
            {
                new Book { Id = 1, Title = "C# Programming", Author = "John Smith", Genre = "Programming", CopiesAvailable = 3 },
                new Book { Id = 2, Title = "Harry Potter", Author = "J.K. Rowling", Genre = "Fantasy", CopiesAvailable = 2 },
                new Book { Id = 3, Title = "The Silent Patient", Author = "Alex Michaelides", Genre = "Thriller", CopiesAvailable = 1 }
            };
        }

        // Search books by title, author, or genre
        public void SearchBooks(string keyword)
        {
            keyword = keyword.Trim('"').Trim(); // remove extra spaces or quotes

            var results = books.Where(b =>
                b.Title.ToLower().Contains(keyword.ToLower())
 ||
                b.Author.ToLower().Contains(keyword.ToLower())
 ||
                b.Genre.ToLower().Contains(keyword.ToLower()));

            if (results.Any())
            {
                Console.WriteLine("\nSearch Results:");
                foreach (var book in results)
                {
                    Console.WriteLine($"ID: {book.Id} | Title: {book.Title} | Author: {book.Author} | Genre: {book.Genre} | Copies: {book.CopiesAvailable}");
                }
            }
            else
            {
                Console.WriteLine("No books found with that keyword.");
            }
        }

        // Borrow a book (decrease available copies)
        public void BorrowBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book != null && book.CopiesAvailable > 0)
            {
                book.CopiesAvailable--;
                Console.WriteLine($"You borrowed '{book.Title}'. Copies left: {book.CopiesAvailable}");
            }
            else
            {
                Console.WriteLine("Book not available or invalid ID.");
            }
        }

        // Return a book (increase available copies)
        public void ReturnBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                book.CopiesAvailable++;
                Console.WriteLine($"You returned '{book.Title}'. Copies now: {book.CopiesAvailable}");
            }
            else
            {
                Console.WriteLine("Invalid Book ID.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            int choice;

            do
            {
                Console.WriteLine("\n=== Library Menu ===");
                Console.WriteLine("1. Search Books");
                Console.WriteLine("2. Borrow Book");
                Console.WriteLine("3. Return Book");
                Console.WriteLine("4. Exit");
                Console.Write("Enter choice: ");
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter title/author/genre to search: ");
                        string keyword = Console.ReadLine();
                        library.SearchBooks(keyword);
                        break;

                    case 2:
                        Console.Write("Enter Book ID to borrow: ");
                        if (int.TryParse(Console.ReadLine(), out int borrowId))
                            library.BorrowBook(borrowId);
                        else
                            Console.WriteLine("Invalid ID format.");
                        break;

                    case 3:
                        Console.Write("Enter Book ID to return: ");
                        if (int.TryParse(Console.ReadLine(), out int returnId))
                            library.ReturnBook(returnId);
                        else
                            Console.WriteLine("Invalid ID format.");
                        break;

                    case 4:
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            } while (choice != 4);
        }
    }
}