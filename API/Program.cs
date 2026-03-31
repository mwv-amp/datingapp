using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// see Udemy ch. 12
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    // Using Configuration lets us set up different values for different environments (dev, prod)
   opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")); 
});

builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipline (middleware). ORDER IS IMPORTANT
app.UseCors(options => options.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200", "https://localhost:4200"));

app.MapControllers();

app.Run();
