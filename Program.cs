using Microsoft.EntityFrameworkCore;
using MovieDirectoryAsync.Data;
using MovieDirectoryAsync.Repositories;
using MovieDirectoryAsync.Services;

var builder = WebApplication.CreateBuilder(args);

// Register Razor Pages
builder.Services.AddRazorPages();

// Register database context
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// Register repository
builder.Services.AddScoped<IMovieRepository, MovieRepository>();

// Register service
builder.Services.AddScoped<IMovieService, MovieService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();