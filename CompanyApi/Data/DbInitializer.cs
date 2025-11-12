using CompanyApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyApi.Data
{
    public static class DbInitializer
    {
        public static void Seed(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            try
            {
                db.Database.EnsureCreated();

                if (!db.Departments.Any())
                {
                    var hr = new Department
                    {
                        Name = "HR",
                        CreatedAt = DateTime.UtcNow,
                        LastUpdatedAt = DateTime.UtcNow
                    };

                    var it = new Department
                    {
                        Name = "IT",
                        CreatedAt = DateTime.UtcNow,
                        LastUpdatedAt = DateTime.UtcNow
                    };

                    db.Departments.AddRange(hr, it);
                    db.SaveChanges();

                    db.Employees.AddRange(
                        new Employee
                        {
                            Name = "Alice Admin",
                            DateOfJoin = DateTime.UtcNow.AddYears(-3),
                            Salary = 90000,
                            YearsOfExperience = 4,
                            DepartmentId = it.Id,
                            CreatedAt = DateTime.UtcNow,
                            LastUpdatedAt = DateTime.UtcNow,
                            IsDeleted = false
                        },
                        new Employee
                        {
                            Name = "Bob User",
                            DateOfJoin = DateTime.UtcNow.AddYears(-1).AddMonths(-2),
                            Salary = 45000,
                            YearsOfExperience = 2,
                            DepartmentId = hr.Id,
                            CreatedAt = DateTime.UtcNow,
                            LastUpdatedAt = DateTime.UtcNow,
                            IsDeleted = false
                        }
                    );

                    db.SaveChanges();
                    Console.WriteLine("Seeded initial demo Departments and Employees.");
                }
                else
                {
                    Console.WriteLine("Database already contains data, skipping seeding.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while seeding database: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}
