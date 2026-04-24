
using System.Data;

namespace GVP.Dominio.Interfaces.Repositories
{
    public interface IBaseDapper
    {
        IDbConnection Connection { get; }
    }
}
