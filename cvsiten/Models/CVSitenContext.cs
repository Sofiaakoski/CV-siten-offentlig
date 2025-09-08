using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using cvsiten.Models;

namespace cvsiten.Models
{
    public class CVSitenContext : IdentityDbContext<User>
    {
        public CVSitenContext(DbContextOptions<CVSitenContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<CV> CVs { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }
        public DbSet<Message> Messages { get; set; }

        public DbSet<UserProjects> UserProjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Message>()
                .HasOne<User>(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne<User>(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CV>().HasData(
                new CV
                {
                    Id = 1,
                    UserId = "1",
                    Description = "Lysande rosa advokat!"
                },
                 new CV
                 {
                     Id = 3,
                     UserId = "3",
                     Description = "The choosen one!"

                 },
                       new CV
                       {
                           Id = 4,
                           UserId = "4",
                           Description = "Iron Man - Mitt CV"
                       
                 });

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = "1",
                    FirstName = "Elle",
                    LastName = "Woods",
                    Address = "Hemvägen 1",
                    PostalCode = "12345",
                    City = "LA",
                    PhoneNumber = "1234567890",
                    Email = "test@test.com",
                    StatusPrivate = false,
                    ProfileViews = 0,
                    IsActive = true
                },
                new User
                {
                    Id = "3",
                    FirstName = "Harry",
                    LastName = "Potter",
                    Address = "Privet Drive 4",
                    PostalCode = "12345",
                    City = "Surrey",
                    PhoneNumber = "1234567890",
                    Email = "Harry@test.com",
                    StatusPrivate = true,
                    ProfileViews = 0,
                    IsActive = true
                },
                new User
                {
                    Id = "2",
                    FirstName = "Tes2",
                    LastName = "Test2",
                    Address = "Hemvägen 1",
                    PostalCode = "12345",
                    City = "Stad",
                    PhoneNumber = "1234567890",
                    Email = "test@test1.com",
                    StatusPrivate = false,
                    ProfileViews = 0,
                    IsActive = true
                },
                       new User
                       {
                           Id = "4",
                           FirstName = "Tony",
                           LastName = "Stark",
                           Address = "Hemvägen 1",
                           PostalCode = "12345",
                           City = "New York",
                           PhoneNumber = "1234567890",
                           Email = "test@test.com",
                           StatusPrivate = false,
                           ProfileViews = 0,
                           IsActive = true
                       
                });


            modelBuilder.Entity<Education>()
                .HasOne(e => e.CV) 
                .WithMany(cv => cv.Educations) 
                .HasForeignKey(e => e.CVID) 
                .OnDelete(DeleteBehavior.Cascade); 


            modelBuilder.Entity<Education>().HasData(
               new Education
               {
                   Id = 1,
                   Name = "Harvards",
                   CVID = 1
               },
                new Education
                {
                    Id = 3,
                    Name = "Hogwarts",
                    CVID = 3
                },
                    new Education
                    {
                        Id = 4,
                        Name = "MIT",
                        CVID = 4
                    });

            modelBuilder.Entity<Experience>()
               .HasOne(e => e.CV)
               .WithMany(cv => cv.Experiences)
               .HasForeignKey(e => e.CVID)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Experience>().HasData(
                new Experience
                {
                    Id = 1,
                    Name = "Fallet Brooke Taylor-Windham",
                    CVID = 1
                },
                    new Experience
                    {
                        Id = 3,
                        Name = "Minister of magic",
                        CVID = 3
                    },
                          new Experience
                           {
                               Id = 4,
                               Name = "Avengers",
                               CVID = 4
                           

                    });

            modelBuilder.Entity<Project>().HasData(
                new Project
                {
                    Id = 1,
                    Name = "Djurrätt",
                    Description = "Projekt för att få genom fler djurrättslagar",
                    Author = "1",
                    CreatedDate = new DateTime(2025, 1, 1)
                },
                    new Project
                    {
                        Id = 3,
                        Name = "Liquid Luck",
                        Description = "Skolprojekt om att ta fram Liquid Luck",
                        Author = "3",
                        CreatedDate = new DateTime(2025, 1, 1)
                    },
                          new Project
                          {
                              Id = 4,
                              Name = "Battle of New York",
                              Description = "Skyddade New York och jorden från Loki",
                              Author = "4",
                              CreatedDate = new DateTime(2025, 1, 1)
                          
                    });


            

                // M:N kopplingstabell
                modelBuilder.Entity<UserProjects>()
                .HasKey(up => new { up.UserID, up.ProjectID });

                modelBuilder.Entity<UserProjects>()
                    .HasOne(up => up.User)
                    .WithMany(u => u.UserProjects)
                    .HasForeignKey(up => up.UserID)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<UserProjects>()
                    .HasOne(up => up.Project)
                    .WithMany(q => q.UserProjects)
                    .HasForeignKey(up => up.ProjectID)
                    .OnDelete(DeleteBehavior.Cascade); ;

            modelBuilder.Entity<UserProjects>().HasData(
             new UserProjects
             {
                 UserID = "1",
                 ProjectID = 1
             },
              new UserProjects
              {
                  UserID = "3",
                  ProjectID = 3
              },
              new UserProjects
              {
                  UserID = "4",
                  ProjectID = 4
              });


            modelBuilder.Entity<Qualification>().HasData(
              new Qualification
              {
                  Id = 1,
                  Name = "Alltid snyggt hår",
                   CVID = 1
              },
               new Qualification
               {
                   Id = 3,
                   Name = "Flyga kvast",
                   CVID = 3
               },
                new Qualification
                {
                    Id = 2,
                    Name = "C#",
                    CVID = 1
                },
                new Qualification
                {
                    Id = 4,
                    Name = "Artificiell inteligens",
                    CVID = 4
                });

            modelBuilder.Entity<Qualification>()
               .HasOne(e => e.CV)
               .WithMany(cv => cv.Qualifications)
               .HasForeignKey(e => e.CVID)
               .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Message>().HasData(
                new Message
                {
                    Id = 1,
                    SenderId = "1",
                    ReceiverId = "2",
                    Content = "testmeddelande",
                    IsRead = false,
                    SendDate = DateTime.Now
                });
        }
    }
}
