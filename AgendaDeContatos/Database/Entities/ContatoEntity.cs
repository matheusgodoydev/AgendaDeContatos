using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgendaDeContatos.Database.Entities
{
    [Table("Contatos")]
    public class ContatoEntity
    {
        [Key]
        public Guid ContatoId { get; set; }

        public Guid UsuarioId { get; set; }

        [Required, MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefone { get; set; }

        [MaxLength(150)]
        public string? Email { get; set; }

        public bool Ativo { get; set; }

        public DateTime DataHoraRegistro { get; set; }
    }
}
