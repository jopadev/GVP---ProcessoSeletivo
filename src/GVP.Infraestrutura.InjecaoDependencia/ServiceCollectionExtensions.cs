using FluentValidation;
using GerenciamentoVeiculos.Core.Application.Events;
using GVP.Aplicacao.AppServices;
using GVP.Aplicacao.AppServices.Interfaces;
using GVP.Aplicacao.AutoMapper;
using GVP.Aplicacao.Dtos.Proprietario;
using GVP.Aplicacao.Events;
using GVP.Aplicacao.Validators;
using GVP.Dominio.Interfaces.Repositories;
using GVP.Dominio.Interfaces.Services;
using GVP.Dominio.Services;
using GVP.Infraestrutura.Data;
using GVP.Infraestrutura.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GVP.Infraestrutura.InjecaoDependencia
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddDbContext<GVPContexto>(options => options.UseInMemoryDatabase(databaseName: "GVPDb"));

                services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IServiceBase<>), typeof(ServiceBase<>));

            services.AddScoped<IProprietarioRepository, ProprietarioRepository>();
            services.AddScoped<IProprietarioService, ProprietarioService>();
            services.AddScoped<IProprietarioAppService, ProprietarioAppService>();

            services.AddScoped<IVeiculoRepository, VeiculoRepository>();
            services.AddScoped<IVeiculoService, VeiculoService>();
            services.AddScoped<IVeiculoAppService, VeiculoAppService>();

            services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);

            services.AddScoped<IValidator<ProprietarioDto>, ProprietarioValidator>();

            services.AddScoped<IEventPublisher, EventPublisher>();

            return services;
        }
    }
}
