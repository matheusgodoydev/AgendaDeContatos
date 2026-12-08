using AgendaDeContatos.Database.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgendaDeContatos.Database.Base
{
    public class AppDbContext : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ContatoEntity> Contatos => Set<ContatoEntity>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            ConfigurarContato(builder);
        }

        private static void ConfigurarContato(ModelBuilder builder)
        {
            builder.Entity<ContatoEntity>(e =>
            {
                e.HasIndex(c => c.UsuarioId);
                e.HasOne<IdentityUser<Guid>>()
                 .WithMany()
                 .HasForeignKey(c => c.UsuarioId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
