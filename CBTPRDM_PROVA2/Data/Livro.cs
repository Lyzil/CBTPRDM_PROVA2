/*
Nome: Kaik Persike Maiorquino
Prontuário: CB3029689

Nome: Luiz Gustavo Verissimo Monteiro
Prontuário: CB3030326
*/

using System.ComponentModel.DataAnnotations;
using SQLite;

namespace CBTPRDM_PROVA2.Data
{
    public class Livro
    {
        [Required, PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome do livro é obrigatório.")]
        [StringLength(40, ErrorMessage = "O nome deve ter no máximo 40 caracteres.")]
        public string Nome { get; set; } = string.Empty;
        [StringLength(40, ErrorMessage = "O nome do autor deve ter no máximo 40 caracteres.")]
        public string Autor { get; set; } = string.Empty;
        [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "O ISBN é obrigatório.")]
        [StringLength(13, MinimumLength = 10, ErrorMessage = "O ISBN deve ter entre 10 e 13 caracteres.")]
        [RegularExpression(@"^(?:\d{9}[\dX]|\d{13})$", ErrorMessage = "O formato do ISBN-10 ou ISBN-13 é inválido.")]
        public string ISBN { get; set; } = string.Empty;
    }
}
