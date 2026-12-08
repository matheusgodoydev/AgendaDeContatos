using AgendaDeContatos.Core;
using AgendaDeContatos.Core.Interfaces;
using AgendaDeContatos.Database.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgendaDeContatos
{
    public static class Configurador
    {
        public static IServiceCollection RegistrarInterfaces(this IServiceCollection services)
        {
            services.AddScoped<IContatoBusiness, ContatoBusiness>();
            return services;
        }

        public static IServiceCollection ConfigurarBanco(this IServiceCollection services, IWebHostEnvironment env)
        {
            var pasta = Path.Combine(env.ContentRootPath, "Database", "Base");
            Directory.CreateDirectory(pasta);

            var caminho = Path.Combine(pasta, "agenda.db");
            services.AddDbContext<AppDbContext>(o => o.UseSqlite($"Data Source={caminho}"));
            return services;
        }

        public static IServiceCollection ConfigurarIdentity(this IServiceCollection services)
        {
            services.AddIdentity<IdentityUser<Guid>, IdentityRole<Guid>>(o =>
            {
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.User.RequireUniqueEmail = true;
            })
                .AddEntityFrameworkStores<AppDbContext>()
                .AddErrorDescriber<IdentityErrosEmPortugues>();

            services.ConfigureApplicationCookie(o =>
            {
                o.LoginPath = "/Login";
                o.Cookie.HttpOnly = true;
                o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
            return services;
        }

        public static async Task PrepararBancoAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser<Guid>>>();

            var usuariosDeTeste = new[]
            {
                (Email: "primeiro@gmail.com", Senha: "Primeiro@123"),
                (Email: "segundo@gmail.com", Senha: "Segundo@123")
            };

            foreach (var (email, senha) in usuariosDeTeste)
            {
                if (await userManager.FindByEmailAsync(email) is not null)
                    continue;

                var usuario = new IdentityUser<Guid> { Id = Guid.NewGuid(), UserName = email, Email = email };
                var resultado = await userManager.CreateAsync(usuario, senha);

                if (!resultado.Succeeded)
                    throw new InvalidOperationException(
                        $"Falha ao criar usuário de teste {email}: " +
                        string.Join("; ", resultado.Errors.Select(e => e.Description)));
            }
        }
    }
}
