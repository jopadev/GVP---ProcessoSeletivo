using GVP.Dominio.Interfaces.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace GVP.Infraestrutura.Data.Repositories.Dapper
{
    public class BaseDapper : IBaseDapper
    {
        private readonly IDbConnection _connection;
        private readonly IConfiguration _configuration;
        public BaseDapper(IDbConnection connection, IConfiguration configuration)
        {
            _connection = connection;
            _configuration = configuration;
        }

        public IDbConnection Connection => new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
    }
}
