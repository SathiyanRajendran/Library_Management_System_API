using Library_Management_System.Models;
using Library_Management_System.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.DataContext
{
    public class LibraryDbContext:DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options):base(options) 
        {

        }
        // DbSets (Tables)
        public DbSet<Book> Books { get; set; }
        public DbSet<Copy> Copies { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<Permission> Permissions { get; set; } = null!; //It is not null at runtime we tell to compiler
        public DbSet<RolePermission> RolePermissions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var passwordHasher = new PasswordHasher();

            //Seeding User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    UserName = "admin",
                    Email = "admin@library.com",
                    PasswordHash = passwordHasher.Hash("Admin@123"),
                    Role = "Admin",
                    IsActive = true
                }
            );

            // Book -> Copy (One-to-Many)
            modelBuilder.Entity<Copy>()
                .HasOne(c => c.Book)
                .WithMany(b => b.Copies)
                .HasForeignKey(c => c.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // Copy -> Loan (One-to-Many)
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Copy)
                .WithMany(c => c.Loans)
                .HasForeignKey(l => l.CopyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Member -> Loan (One-to-Many)
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Loan_DueDate_After_BorrowDate",
                    "[DueDate] > [BorrowDate]"
                ));

            modelBuilder.Entity<Loan>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Loan_ReturnDate_After_BorrowDate",
                    "[ReturnDate] IS NULL OR [ReturnDate] >= [BorrowDate]"
                ));
            modelBuilder.Entity<Book>().HasData(
                           new Book
                           {
                               Id = 1,
                               ISBN = "9780132350884",
                               Title = "Clean Code",
                               Author = "Robert C. Martin",
                               Category = "Programming",
                               PublishedDate = new DateTime(2008, 8, 1)
                           },
                           new Book
                           {
                               Id = 2,
                               ISBN = "9780201633610",
                               Title = "Design Patterns",
                               Author = "Erich Gamma",
                               Category = "Programming",
                               PublishedDate = new DateTime(1994, 10, 21)
                           });
            modelBuilder.Entity<Member>().HasData(
                            new Member
                            {
                                Id = 1,
                                FullName = "John Doe",
                                Email = "john@example.com",
                                Phone = "9876543210",
                                IsActive = true
                            });
            modelBuilder.Entity<Copy>().HasData(
                            new Copy
                            {
                                Id = 1,
                                BookId = 1,
                                Barcode = "BC1001",
                                Status = 0 // Available
                            });

            modelBuilder.Entity<RolePermission>()
        .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);

            //Seeding Roles and Permissions

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "Member" }
            );

            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, Name = "Book.Read" },
                new Permission { Id = 2, Name = "Book.Manage" }
            );

            modelBuilder.Entity<RolePermission>().HasData(
                new RolePermission { RoleId = 1, PermissionId = 1 }, // Admin → Read
                new RolePermission { RoleId = 1, PermissionId = 2 }, // Admin → Manage
                new RolePermission { RoleId = 2, PermissionId = 1 }  // Member → Read
            );

        }
    }
}
