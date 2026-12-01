using DESKTOP_HGMOAAO.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Active les fichiers statiques même quand l'exe est lancé directement depuis bin\
// (en dehors de `dotnet run`, l'environnement n'est pas Development par défaut).
builder.WebHost.UseStaticWebAssets();

// 1. MVC
builder.Services.AddControllersWithViews();

// 2. EF Core - approche Code First
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// 3. Gestion globale des exceptions
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 4. Applique les migrations en attente puis insère les données de démonstration.
//    Si SQL Server est indisponible, l'application démarre quand même : l'erreur est
//    journalisée et les contrôleurs afficheront un message au lieu d'un crash.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Initialisation de la base de données impossible.");
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
