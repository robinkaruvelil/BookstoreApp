using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BookstoreApp.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using BookstoreApp.Services;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Add DbContext (SQLite)
builder.Services.AddDbContext<BookstoreContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2️⃣ Add Identity with roles
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddEntityFrameworkStores<BookstoreContext>()
    .AddDefaultTokenProviders();

// 3️⃣ Configure login path
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
});

// 4️⃣ Fake email sender
builder.Services.AddTransient<IEmailSender, EmailSender>();

// 5️⃣ Add MVC + Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// 6️⃣ Seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbInitializer.Seed(services);
}

// 7️⃣ Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// 8️⃣ Map routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
