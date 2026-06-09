using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Student}/{action=Index}/{id?}");

// Ensure database is created and seed sample data when the app starts
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();

        if (!context.Students.Any())
        {
            context.Students.AddRange(
                new StudentManagementSystem.Models.Student { Name = "Alice", Age = 20, Course = "Math" },
                new StudentManagementSystem.Models.Student { Name = "Bob", Age = 22, Course = "Physics" },
                new StudentManagementSystem.Models.Student { Name = "Charlie", Age = 21, Course = "Computer Science" }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        // In a real app you might use a logger here.
        Console.WriteLine($"An error occurred seeding the DB: {ex.Message}");
    }
}

app.Run();
