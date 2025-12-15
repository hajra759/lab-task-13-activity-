using lab_task_13.Models.Database;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// get connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// register dbcontext
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// usual middleware...
app.UseStaticFiles();
app.UseRouting();
app.MapDefaultControllerRoute();
app.Run();
