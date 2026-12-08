using AgendaDeContatos.Core.Interfaces;
using AgendaDeContatos.Database.Base;
using AgendaDeContatos.Database.Entities;
using AgendaDeContatos.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendaDeContatos.Core
{
    public class ContatoBusiness : IContatoBusiness
    {
        private readonly AppDbContext _db;

        public ContatoBusiness(AppDbContext db)
        {
            _db = db;
        }

        private IQueryable<ContatoEntity> ContatosDoUsuario(Guid usuarioId) => _db.Contatos.Where(c => c.UsuarioId == usuarioId && c.Ativo);

        public async Task<List<ContatoViewModel>> ListarTodosOsContatosAsync(Guid usuarioId, string? busca)
        {
            var consulta = ContatosDoUsuario(usuarioId);

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var termo = $"%{busca.Trim()}%";
                consulta = consulta.Where(c =>
                    EF.Functions.Like(c.Nome, termo) ||
                    (c.Email != null && EF.Functions.Like(c.Email, termo)) ||
                    (c.Telefone != null && EF.Functions.Like(c.Telefone, termo)));
            }

            return await consulta
                .OrderBy(c => c.Nome)
                .Select(c => new ContatoViewModel
                {
                    ContatoId = c.ContatoId,
                    Nome = c.Nome,
                    Telefone = c.Telefone,
                    Email = c.Email
                })
                .ToListAsync();
        }

        public async Task<ContatoViewModel?> ObterContatoAsync(Guid contatoId, Guid usuarioId)
        {
            return await ContatosDoUsuario(usuarioId)
                .Where(c => c.ContatoId == contatoId)
                .Select(c => new ContatoViewModel
                {
                    ContatoId = c.ContatoId,
                    Nome = c.Nome,
                    Telefone = c.Telefone,
                    Email = c.Email
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CriarOuAlterarContatoAsync(ContatoViewModel contato, Guid usuarioId)
        {
            ContatoEntity? entidade;

            if (contato.ContatoId == Guid.Empty)
            {
                entidade = new ContatoEntity
                {
                    ContatoId = Guid.NewGuid(),
                    UsuarioId = usuarioId,
                    Ativo = true,
                    DataHoraRegistro = DateTime.UtcNow
                };
                _db.Contatos.Add(entidade);
            }
            else
            {
                entidade = await ContatosDoUsuario(usuarioId)
                    .FirstOrDefaultAsync(c => c.ContatoId == contato.ContatoId);

                if (entidade is null)
                    return false;
            }

            entidade.Nome = contato.Nome.Trim();
            entidade.Telefone = Limpar(contato.Telefone);
            entidade.Email = Limpar(contato.Email);

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExcluirContatoAsync(Guid contatoId, Guid usuarioId)
        {
            var entidade = await ContatosDoUsuario(usuarioId)
                .FirstOrDefaultAsync(c => c.ContatoId == contatoId);

            if (entidade is null)
                return false;

            entidade.Ativo = false;
            await _db.SaveChangesAsync();
            return true;
        }

        private string? Limpar(string? valor) =>
            string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}