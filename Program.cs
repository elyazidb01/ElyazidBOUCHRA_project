using ElyazidBOUCHRA_MVC.data;              // AJOUT
using ElyazidBOUCHRA_MVC.entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;        // AJOUT

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<User, IdentityRole>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 8;
})
.AddEntityFrameworkStores<MyDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddHttpClient("dummyjson", c =>
    c.BaseAddress = new Uri("https://dummyjson.com/"));

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    try
    {
        await ProductSeeder.SeedAsync(db);
        Console.WriteLine("=== SEED OK ===");
    }
    catch (Exception ex)
    {
        Console.WriteLine("=== ERREUR ===");
        Console.WriteLine(ex.GetBaseException().Message);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    foreach (var role in new[] { "Admin", "Client" })
        if (!await roles.RoleExistsAsync(role))
            await roles.CreateAsync(new IdentityRole(role));

    var email = "admin@ecommerce.local";
    var motDePasse = app.Configuration["Admin:Password"];

    if (motDePasse is not null && await users.FindByEmailAsync(email) is null)
    {
        var admin = new User { UserName = email, Email = email, NomComplet = "Admin" };
        var res = await users.CreateAsync(admin, motDePasse);
        if (res.Succeeded) await users.AddToRoleAsync(admin, "Admin");
    }
}
app.MapGet("/seed", async (MyDbContext db) =>
{
    try
    {
        var avant = await db.Products.IgnoreQueryFilters().CountAsync();
        await ProductSeeder.SeedAsync(db);
        var apres = await db.Products.IgnoreQueryFilters().CountAsync();
        return Results.Text($"OK. Produits avant : {avant}, après : {apres}");
    }
    catch (Exception ex)
    {
        return Results.Text("ERREUR : " + ex.GetBaseException().Message);
    }
});

app.Run();