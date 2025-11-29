

using ProgressHub.Data;
using Microsoft.EntityFrameworkCore;
using ProgressHub.Factories;
using ProgressHub.Models.Middlewares;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<AppDbContext>(Options =>
    Options.UseSqlServer(builder.Configuration.GetConnectionString("MyConnectionstr")));


builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();



var app = builder.Build();


// must be before routing and middleware that runs MVC
app.MapStaticAssets();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseRouting();

// ✅ Place VisitorMiddleware HERE (after routing, before endpoints)
app.UseMiddleware<VisitorMiddleware>();



app.UseAuthorization();

/*
ASP.NET Core does NOT rearrange the URL segments, no matter how you write the pattern.
The pattern order does NOT define how the browser displays the URL — it only defines how the framework parses it.

pattern: "{action=goalsmain}/{controller=Goals}/{id?}"
ONLY affects how ASP.NET interprets incoming URLs, NOT the outgoing URLs

If you REALLY want the URL to look like this:
/goalsmain/Goals


You must use a named route with attribute routing, like this:

[Route("goalsmain/Goals")]
public IActionResult Index() { ... }

OR override link generation everywhere manually:

Url.RouteUrl("myCustomRoute");

*/

app.MapControllerRoute(
    name: "default",
pattern: "{action=goalsmain}/{controller=Goals}/{id?}");
// pattern: "{controller=Goals}/{action=Index}/{id?}");


app.Run();

