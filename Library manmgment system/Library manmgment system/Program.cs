using Microsoft.EntityFrameworkCore;

namespace Library_manmgment_system
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new LibraryContext();
            db.Database.Migrate();
            Console.WriteLine("Done");
        }
    }
}
