using Dapper;
using GVP.Dominio.Entidades;
using GVP.Dominio.Interfaces.Repositories;
using GVP.Dominio.Interfaces.Repositories.Dapper;

namespace GVP.Infraestrutura.Data.Repositories.Dapper
{
    public class VeiculoDapperRepositorio : IVeiculoDapperRepositorio
    {
        private readonly IBaseDapper _baseDapper;

        public VeiculoDapperRepositorio(IBaseDapper baseDapper)
        {
            _baseDapper = baseDapper;
        }

        public async Task<IEnumerable<Veiculo>> ObterTodos()
        {
            using var connection = _baseDapper.Connection;

            var sQuery = @"SELECT V*,P.* FROM Veiculos V WITH (NOLOCK) 
                           INNER JOIN Proprietarios P WITH (NOLOCK) ON V.ProprietarioId = P.Id";

            return await connection.QueryAsync<Veiculo, Proprietario, Veiculo>(sQuery, (veiculo, proprietario) =>
            {
                veiculo.Proprietario = proprietario;
                return veiculo;
            }, splitOn: "Id,Id");
        }

        public async Task<IEnumerable<Veiculo>> BuscarVeiculos(string? placa, string? modelo, string? proprietario)
        {
            using var connection = _baseDapper.Connection;

            var sQuery = @"SELECT V.*,P.* 
                           FROM Veiculos V WITH (NOLOCK) 
                           INNER JOIN Proprietarios P WITH (NOLOCK) ON V.ProprietarioId = P.Id
                           WHERE (V.Placa = @pPlaca OR @pPlaca IS NULL)
                                 AND (V.Modelo = @pModelo OR @pModelo IS NULL)
                                 AND (P.Nome = @pProprietario OR @pProprietario IS NULL)";

            return await connection.QueryAsync<Veiculo, Proprietario, Veiculo>(sQuery, (veiculo, proprietario) =>
            {
                veiculo.Proprietario = proprietario;
                return veiculo;
            }, splitOn: "Id,Id");
        }
    }
}
