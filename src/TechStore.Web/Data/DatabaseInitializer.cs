using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechStore.Web.Models;

namespace TechStore.Web.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { Roles.Customer, Roles.Admin })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await SeedCatalogAsync(db);
        await SeedAdministratorAsync(services, configuration, environment);
    }

    private static async Task SeedCatalogAsync(ApplicationDbContext db)
    {
        if (!await db.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Notebooks", Description = "Notebooks para trabalho, estudo e entretenimento." },
                new() { Name = "Componentes", Description = "Peças e componentes para computadores." },
                new() { Name = "Periféricos", Description = "Teclados, mouses e acessórios." },
                new() { Name = "Áudio", Description = "Fones, caixas de som e equipamentos de áudio." }
            };
            db.Categories.AddRange(categories);
            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product { Name = "Notebook TechBook 14", Description = "Notebook leve para estudos e produtividade, com SSD e tela de 14 polegadas.", Price = 3299.90m, StockQuantity = 12, CategoryId = categories[0].Id, ImageUrl = "/images/products/notebook.svg" },
                new Product { Name = "SSD NVMe 1 TB", Description = "Armazenamento NVMe de 1 TB para ampliar o espaço e a velocidade do computador.", Price = 549.90m, StockQuantity = 24, CategoryId = categories[1].Id, ImageUrl = "/images/products/ssd.svg" },
                new Product { Name = "Teclado mecânico compacto", Description = "Teclado compacto com conexão USB e teclas mecânicas.", Price = 289.90m, StockQuantity = 18, CategoryId = categories[2].Id, ImageUrl = "/images/products/keyboard.svg" },
                new Product { Name = "Headset estéreo", Description = "Headset com microfone integrado para chamadas, aulas e jogos.", Price = 179.90m, StockQuantity = 30, CategoryId = categories[3].Id, ImageUrl = "/images/products/headset.svg" }
            );
            await db.SaveChangesAsync();
        }

        var imageByProductName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Notebook TechBook 14"] = "/images/products/notebook.svg",
            ["SSD NVMe 1 TB"] = "/images/products/ssd.svg",
            ["Teclado mecânico compacto"] = "/images/products/keyboard.svg",
            ["Headset estéreo"] = "/images/products/headset.svg"
        };
        var productsWithoutImages = await db.Products
            .Where(product => product.ImageUrl == null || product.ImageUrl == ""
                || product.ImageUrl == "/images/products/notebook.png"
                || product.ImageUrl == "/images/products/ssd.png"
                || product.ImageUrl == "/images/products/keyboard.png"
                || product.ImageUrl == "/images/products/headset.png")
            .ToListAsync();
        foreach (var product in productsWithoutImages)
        {
            if (imageByProductName.TryGetValue(product.Name, out var imageUrl))
                product.ImageUrl = imageUrl;
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedAdministratorAsync(
        IServiceProvider services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var email = configuration["AdminSeed:Email"] ?? Environment.GetEnvironmentVariable("TechStore_Admin__Email");
        var password = configuration["AdminSeed:Password"] ?? Environment.GetEnvironmentVariable("TechStore_Admin__Password");
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = "Administração TechStore",
                CPF = "00000000000",
                TermsAcceptedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var details = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Não foi possível criar o administrador inicial: {details}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, Roles.Admin))
            await userManager.AddToRoleAsync(user, Roles.Admin);
    }
}
