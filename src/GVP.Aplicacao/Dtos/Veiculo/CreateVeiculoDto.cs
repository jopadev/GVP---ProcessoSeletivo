namespace GVP.Aplicacao.Dtos.Veiculo
{
    public record CreateVeiculoDto(string placa, string modelo, int ano, Guid proprietarioId);
}
