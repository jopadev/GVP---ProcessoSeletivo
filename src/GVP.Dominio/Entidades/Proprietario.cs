
using System.ComponentModel.DataAnnotations;

namespace GVP.Dominio.Entidades
{
    public class Proprietario
    {
        public Guid Id { get; set; }

        [MinLength(3)]
        [MaxLength(100)]
        public string Nome { get; set; }
        public string CPF { get; set; }
        public DateTime DataNascimento { get; set; }
        public virtual ICollection<Veiculo> Veiculos { get; set; }
    }

}
