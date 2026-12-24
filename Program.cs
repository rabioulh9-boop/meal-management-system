using Microsoft.AspNetCore.Identity;
using meal_management.Models;
using QuestPDF.Infrastructure;

if (args.Length > 0 && args[0] == "--hash-admin-password")
{
    string username = args.Length > 1 ? args[1] : "admin";
    string? password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");

    if (string.IsNullOrEmpty(password))
    {
        Console.Error.WriteLine("Set ADMIN_PASSWORD before running this command.");
        return;
    }

    Admin admin = new Admin { Username = username };
    PasswordHasher<Admin> passwordHasher = new PasswordHasher<Admin>();
    Console.WriteLine(passwordHasher.HashPassword(admin, password));
    return;
}

QuestPDF.Settings.License = LicenseType.Evaluation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
