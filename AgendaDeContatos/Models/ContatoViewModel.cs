using System.ComponentModel.DataAnnotations;

namespace AgendaDeContatos.Models
{
    public class ContatoViewModel : IValidatableObject
    {
        public Guid ContatoId { get; set; }

        [Required(ErrorMessage = "Informe o nome")]
        [StringLength(100, ErrorMessage = "Máximo de 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Telefone inválido")]
        [StringLength(20, ErrorMessage = "Máximo de 20 caracteres")]
        public string? Telefone { get; set; }

        [EmailAddress(ErrorMessage = "E-mail inválido")]
        [StringLength(150, ErrorMessage = "Máximo de 150 caracteres")]
        public string? Email { get; set; }

        // Regra que envolve dois campos: pelo menos um dos dois precisa estar preenchido
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Telefone) && string.IsNullOrWhiteSpace(Email))
                yield return new ValidationResult("Informe pelo menos telefone ou e-mail.");
        }
    }
}