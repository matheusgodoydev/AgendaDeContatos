using AgendaDeContatos.Database.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgendaDeContatos
{
    public static class Configurador
    {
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
                .AddEntityFrameworkStores<AppDbContext>();

            services.ConfigureApplicationCookie(o =>
            {
                o.LoginPath = "/Conta/Login";
                o.Cookie.HttpOnly = true;
                o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
            return services;
        }
    }
}
