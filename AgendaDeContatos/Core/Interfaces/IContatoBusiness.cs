using AgendaDeContatos.Models;

namespace AgendaDeContatos.Core.Interfaces
{
    public interface IContatoBusiness
    {
        Task<List<ContatoViewModel>> ListarTodosOsContatosAsync(Guid usuarioId, string? busca);
        Task<ContatoViewModel?> ObterContatoAsync(Guid contatoId, Guid usuarioId);
        Task<bool> CriarOuAlterarContatoAsync(ContatoViewModel contato, Guid usuarioId);
        Task<bool> ExcluirContatoAsync(Guid contatoId, Guid usuarioId);
    }
}
