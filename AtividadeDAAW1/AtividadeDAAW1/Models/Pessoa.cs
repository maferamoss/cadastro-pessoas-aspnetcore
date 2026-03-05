using System.ComponentModel.DataAnnotations;

namespace AtividadeDAAW1.Models
{
    public class Pessoa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string CPF { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data de Nascimento")]
        public DateTime DtNascimento { get; set; }
        public string Endereco { get; set; }
    }
}
