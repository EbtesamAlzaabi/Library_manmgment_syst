using Library_manmgment_system.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Library_manmgment_system
{
    public class LibraryContext : DbContext
    {
        public LibraryContext()
        {
        }

        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Library> Libraries { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<IssueReceive> IssueReceives { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=EBTESAM;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One-to-One (Library - Admin)
            modelBuilder.Entity<Library>()
                .HasOne(l => l.Admin)
                .WithOne(a => a.Library)
                .HasForeignKey<Admin>(a => a.LibraryId);

            // منع Cascade Delete بين Employee و IssueReceive
            modelBuilder.Entity<IssueReceive>()
                .HasOne(i => i.Employee)
                .WithMany(e => e.IssueReceives)
                .HasForeignKey(i => i.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            // منع Cascade Delete بين Book و IssueReceive
            modelBuilder.Entity<IssueReceive>()
                .HasOne(i => i.Book)
                .WithMany(b => b.IssueReceives)
                .HasForeignKey(i => i.BookId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
