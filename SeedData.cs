using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using library.Data;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;

namespace library.Models;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<EventSphereContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Create roles if they don't exist
        string[] roleNames = { "Admin", "Organizer", "Participant" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Create admin user if it doesn't exist
        var adminEmail = "admin@eventsphere.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Administrator",
                Department = "IT",
                Role = UserRole.Admin,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // Create sample organizer
        var organizerEmail = "organizer@eventsphere.com";
        var organizerUser = await userManager.FindByEmailAsync(organizerEmail);
        if (organizerUser == null)
        {
            organizerUser = new ApplicationUser
            {
                UserName = organizerEmail,
                Email = organizerEmail,
                FirstName = "John",
                LastName = "Smith",
                Department = "Computer Science",
                Role = UserRole.Organizer,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(organizerUser, "Organizer123!");
            await userManager.AddToRoleAsync(organizerUser, "Organizer");
        }

        // Create sample participant
        var participantEmail = "student@eventsphere.com";
        var participantUser = await userManager.FindByEmailAsync(participantEmail);
        if (participantUser == null)
        {
            participantUser = new ApplicationUser
            {
                UserName = participantEmail,
                Email = participantEmail,
                FirstName = "Jane",
                LastName = "Doe",
                Department = "Computer Science",
                EnrollmentNumber = "CS2024001",
                Role = UserRole.Participant,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(participantUser, "Student123!");
            await userManager.AddToRoleAsync(participantUser, "Participant");
        }

        // Seed sample events if they don't exist
        if (!context.Events.Any())
        {
            var sampleEvents = new List<Event>
            {
                new Event
                {
                    Title = "TechFest 2024",
                    Description = "Annual technology festival showcasing latest innovations in computer science and engineering.",
                    Category = "Technical",
                    EventType = "Festival",
                    Venue = "Main Auditorium",
                    EventDate = DateTime.Now.AddDays(30),
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(17, 0, 0),
                    OrganizingDepartment = "Computer Science",
                    OrganizerName = "Dr. John Smith",
                    OrganizerEmail = organizerEmail,
                    MaxCapacity = 200,
                    Status = EventStatus.Approved,
                    CertificateFee = 50.00m
                },
                new Event
                {
                    Title = "Cultural Night",
                    Description = "Annual cultural event featuring music, dance, and drama performances.",
                    Category = "Cultural",
                    EventType = "Performance",
                    Venue = "Cultural Center",
                    EventDate = DateTime.Now.AddDays(45),
                    StartTime = new TimeSpan(18, 0, 0),
                    EndTime = new TimeSpan(22, 0, 0),
                    OrganizingDepartment = "Cultural Committee",
                    OrganizerName = "Ms. Sarah Johnson",
                    OrganizerEmail = organizerEmail,
                    MaxCapacity = 150,
                    Status = EventStatus.Approved,
                    CertificateFee = 25.00m
                },
                new Event
                {
                    Title = "AI Workshop",
                    Description = "Hands-on workshop on Artificial Intelligence and Machine Learning.",
                    Category = "Workshop",
                    EventType = "Seminar",
                    Venue = "Lab 101",
                    EventDate = DateTime.Now.AddDays(15),
                    StartTime = new TimeSpan(10, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    OrganizingDepartment = "Computer Science",
                    OrganizerName = "Dr. Michael Brown",
                    OrganizerEmail = organizerEmail,
                    MaxCapacity = 50,
                    Status = EventStatus.Approved,
                    CertificateFee = 100.00m
                },
                new Event
                {
                    Title = "Sports Meet 2024",
                    Description = "Annual sports competition featuring various athletic events.",
                    Category = "Sports",
                    EventType = "Competition",
                    Venue = "Sports Complex",
                    EventDate = DateTime.Now.AddDays(60),
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(18, 0, 0),
                    OrganizingDepartment = "Physical Education",
                    OrganizerName = "Mr. David Wilson",
                    OrganizerEmail = organizerEmail,
                    MaxCapacity = 300,
                    Status = EventStatus.Pending,
                    CertificateFee = 30.00m
                }
            };

            context.Events.AddRange(sampleEvents);
            await context.SaveChangesAsync();
        }

        // Seed legacy books for backward compatibility
        if (!context.Books.Any())
        {
            context.Books.AddRange(
                new book
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    Genre = "Classic",
                    Price = 7.99M,
                    Rating = "R",
                },
                new book
                {
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    Genre = "Fiction",
                    Price = 8.99M,
                    Rating = "R",
                },
                new book
                {
                    Title = "1984",
                    Author = "George Orwell",
                    Genre = "Comedy",
                    Price = 9.99M,
                    Rating = "R",
                },
                new book
                {
                    Title = "Pride and Prejudice",
                    Author = "Jane Austen",
                    Genre = "Romance",
                    Price = 3.99M,
                    Rating = "R",
                }
            );
            await context.SaveChangesAsync();
        }
    }
}