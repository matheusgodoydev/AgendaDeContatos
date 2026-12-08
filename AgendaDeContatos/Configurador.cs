using AgendaDeContatos.Database.Base;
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
    }
}
