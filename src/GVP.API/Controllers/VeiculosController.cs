using GVP.Aplicacao.AppServices.Interfaces;
using GVP.Aplicacao.Dtos.Veiculo;
using GVP.Dominio.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GVP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VeiculosController : ControllerBase
    {
        private readonly IVeiculoAppService _veiculoAppService;

        public VeiculosController(IVeiculoAppService veiculoAppService)
        {
            _veiculoAppService = veiculoAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var oAppResultado = await _veiculoAppService.ObterTodos();

            return oAppResultado.Sucesso ? Ok(oAppResultado.Dados) : BadRequest(oAppResultado.Mensagem);
        }

        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var oAppResultado = await _veiculoAppService.ObterPorId(id);

            return oAppResultado.Sucesso ? Ok(oAppResultado.Dados) : BadRequest(oAppResultado.Mensagem);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateVeiculoDto veiculoDto)
        {
            var oAppResultado = await _veiculoAppService.Adicionar(veiculoDto);

            return oAppResultado.Sucesso ? Created() : BadRequest(oAppResultado.Mensagem);
        }

        [HttpPut]
        public async Task<IActionResult> Put(Guid id, VeiculoDto veiculoDto)
        {
            var oAppResultado = await _veiculoAppService.Atualizar(veiculoDto);

            return oAppResultado.Sucesso ? NoContent() : BadRequest(oAppResultado.Mensagem);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            var oAppResultado = await _veiculoAppService.Remover(id);

            return oAppResultado.Sucesso ? NoContent() : BadRequest(oAppResultado.Mensagem);
        }

    }
}
