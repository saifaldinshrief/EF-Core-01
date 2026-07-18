using BookStore.Data;

namespace BookStore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using BookStoreContext db = new BookStoreContext();

            db.Database.EnsureCreated();

            Console.WriteLine("Database Created Successfully.");
        }
    }
}