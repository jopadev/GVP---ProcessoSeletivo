using GVP.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GVP.Infraestrutura.Data
{
    public class GVPContexto : DbContext
    {
        public GVPContexto(DbContextOptions<GVPContexto> dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<Proprietario> Proprietarios { get; set; }
        public DbSet<Veiculo> Veiculos { get; set; }
       
    }
}
