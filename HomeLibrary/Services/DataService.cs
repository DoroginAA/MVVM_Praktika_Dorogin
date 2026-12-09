using HomeLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Services
{
    public class DataService : IDataService
    {
        public IReadOnlyList<Book> GetBooks()
        {
            using var db = new AppDbContext();
            return db.Books.AsNoTracking().ToList();
        }

        public Book? GetBookById(int id)
        {
            using var db = new AppDbContext();
            return db.Books.AsNoTracking().FirstOrDefault(b => b.Id == id);
        }

        public void AddBook(Book book)
        {
            using var db = new AppDbContext();
            db.Books.Add(book);
            db.SaveChanges();
        }

        public void UpdateBook(Book book)
        {
            using var db = new AppDbContext();
            db.Books.Update(book);
            db.SaveChanges();
        }

        public void DeleteBook(int id)
        {
            using var db = new AppDbContext();
            var book = db.Books.Find(id);
            if (book is not null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
            }
        }
    }
}
