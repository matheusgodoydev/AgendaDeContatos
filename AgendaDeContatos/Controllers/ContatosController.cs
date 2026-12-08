using AgendaDeContatos.Core.Interfaces;
using AgendaDeContatos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgendaDeContatos.Controllers
{
    [Authorize]
    public class ContatosController : Controller
    {
        private readonly IContatoBusiness _contatos;

        public ContatosController(IContatoBusiness contatos)
        {
            _contatos = contatos;
        }

        private Guid UsuarioId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> Index(string? busca)
        {
            ViewData["Busca"] = busca;
            var contatos = await _contatos.ListarTodosOsContatosAsync(UsuarioId, busca);
            return View(contatos);
        }

        [HttpGet]
        public IActionResult Cadastro()
        {
            return View(new ContatoViewModel());
        }

        [HttpGet]
        public async Task<IActionResult> Editar(Guid id)
        {
            var contato = await _contatos.ObterContatoAsync(id, UsuarioId);
            if (contato is null)
                return NotFound();

            return View("Cadastro", contato);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Salvar(ContatoViewModel contato)
        {
            if (!ModelState.IsValid)
                return View("Cadastro", contato);

            var sucesso = await _contatos.CriarOuAlterarContatoAsync(contato, UsuarioId);
            if (!sucesso)
                return NotFound();

            TempData["Mensagem"] = "Contato salvo com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(Guid id)
        {
            var sucesso = await _contatos.ExcluirContatoAsync(id, UsuarioId);
            if (!sucesso)
                return NotFound();

            TempData["Mensagem"] = "Contato excluído.";
            return RedirectToAction(nameof(Index));
        }
    }
}