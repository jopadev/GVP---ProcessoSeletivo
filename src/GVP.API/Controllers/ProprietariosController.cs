using GVP.Aplicacao.AppServices.Interfaces;
using GVP.Aplicacao.Dtos.Proprietario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GVP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProprietariosController : ControllerBase
    {
        private readonly IProprietarioAppService _proprietarioAppService;

        public ProprietariosController(IProprietarioAppService proprietarioAppService)
        {
            _proprietarioAppService = proprietarioAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var oAppResultado = await _proprietarioAppService.ObterPorTodos();

            return oAppResultado.Sucesso ? Ok(oAppResultado.Dados) : BadRequest(oAppResultado.Mensagem);
        }

        [HttpGet ("{id:Guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var oAppResultado = await _proprietarioAppService.ObterPorId(id);

            return oAppResultado.Sucesso ? Ok(oAppResultado.Dados) : BadRequest(oAppResultado.Mensagem);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateProprietarioDto proprietarioDto)
        {
            var oAppResultado = await _proprietarioAppService.Adicionar(proprietarioDto);

            return oAppResultado.Sucesso ? Created() : BadRequest(oAppResultado);
        }

        [HttpPut]
        public async Task<IActionResult> Put(Guid id, ProprietarioDto proprietarioDto)
        {
            var oAppResultado = await _proprietarioAppService.Atualizar(proprietarioDto);

            return oAppResultado.Sucesso ? NoContent() : BadRequest(oAppResultado.Mensagem);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            var oAppResultado = await _proprietarioAppService.Remover(id);

            return oAppResultado.Sucesso ? NoContent() : BadRequest(oAppResultado.Mensagem);
        }


    }
}
