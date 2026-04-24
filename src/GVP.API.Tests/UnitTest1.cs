using GVP.API.Controllers;
using GVP.Aplicacao.AppServices.Interfaces;
using GVP.Aplicacao.Dtos;
using GVP.Aplicacao.Dtos.Proprietario;
using GVP.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GVP.API.Tests
{
    public class ProprietariosControllerTests
    {
        private readonly Mock<IProprietarioAppService> _mockService;
        private readonly ProprietariosController _controller;

        public ProprietariosControllerTests()
        {
            _mockService = new Mock<IProprietarioAppService>();
            _controller = new ProprietariosController(_mockService.Object);
        }

        [Fact]
        public async Task Get_DeveRetornarOkComLista()
        {
            // Arrange
            var oProprietarioList = new List<ProprietarioDto>
            {
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "João Silva", CPF = "111.444.777-35", DataNascimento = new DateTime(1985, 3, 15) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Maria Oliveira", CPF = "529.982.247-25", DataNascimento = new DateTime(1990, 7, 22) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Carlos Souza", CPF = "123.456.789-09", DataNascimento = new DateTime(1978, 11, 5) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Ana Costa", CPF = "987.654.321-00", DataNascimento = new DateTime(1995, 1, 30) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Pedro Santos", CPF = "935.411.347-80", DataNascimento = new DateTime(1982, 9, 12) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Juliana Pereira", CPF = "714.602.380-01", DataNascimento = new DateTime(1988, 6, 18) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Fernando Lima", CPF = "390.533.447-05", DataNascimento = new DateTime(1975, 4, 9) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Camila Rocha", CPF = "231.002.999-00", DataNascimento = new DateTime(1992, 12, 3) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Ricardo Alves", CPF = "762.623.904-00", DataNascimento = new DateTime(1980, 8, 25) },
                new ProprietarioDto { Id = Guid.NewGuid(), Nome = "Patrícia Gomes", CPF = "153.509.460-56", DataNascimento = new DateTime(1998, 2, 14) }
            };

            _mockService.Setup(s => s.ObterPorTodos()).ReturnsAsync(AppResultado<IEnumerable<ProprietarioDto>>.Ok(oProprietarioList));

            // Act
            var result = await _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var data = Assert.IsAssignableFrom<IEnumerable<ProprietarioDto>>(okResult.Value);

            Assert.True(data.Count() == oProprietarioList.Count());

            //Assert.Single(data);
        }


        [Fact]
        public async Task Create_DeveRetornarCreated()
        {
            // Arrange
            var oCreateProprietarioDto = new CreateProprietarioDto("Bento Mota de Carvalho", "74333115566", new DateTime(1970, 4, 23));

            //var oProprietarioDtoCriado = new ProprietarioDto
            //{
            //    Nome = "Bento Mota de Carvalho",
            //    CPF = "74333115566",
            //    DataNascimento = new DateTime(1970, 4, 23)
            //};

            _mockService.Setup(s => s.Adicionar(oCreateProprietarioDto)).ReturnsAsync(AppResultado<bool>.Ok(true));

            // Act
            var result = await _controller.Post(oCreateProprietarioDto);

            //// Assert
            var createdResult = Assert.IsType<IActionResult>(result);

            //Assert.Equal(201, createdResult.StatusCode);

            var value = Assert.IsType<ProprietarioDto>(createdResult);
            Assert.Equal("Bento Mota de Carvalho", value.Nome);
        }

    }
}