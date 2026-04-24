using GVP.API;
using GVP.Aplicacao.Middlewares;
using GVP.Dominio.Entidades;
using GVP.Infraestrutura.Data;
using GVP.Infraestrutura.InjecaoDependencia;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.RegisterServices();
builder.Services.AddHostedService<EventConsumerService>();

var app = builder.Build();


// Seed Data para Testes

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GVPContexto>();

    // Ensure schema is created (Required for In-Memory)
    context.Database.EnsureCreated();

    var oProprietarioList = new List<Proprietario>
    {
        new Proprietario { Id = Guid.NewGuid(), Nome = "João Silva", CPF = "111.444.777-35", DataNascimento = new DateTime(1985, 3, 15) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Maria Oliveira", CPF = "529.982.247-25", DataNascimento = new DateTime(1990, 7, 22) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Carlos Souza", CPF = "123.456.789-09", DataNascimento = new DateTime(1978, 11, 5) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Ana Costa", CPF = "987.654.321-00", DataNascimento = new DateTime(1995, 1, 30) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Pedro Santos", CPF = "935.411.347-80", DataNascimento = new DateTime(1982, 9, 12) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Juliana Pereira", CPF = "714.602.380-01", DataNascimento = new DateTime(1988, 6, 18) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Fernando Lima", CPF = "390.533.447-05", DataNascimento = new DateTime(1975, 4, 9) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Camila Rocha", CPF = "231.002.999-00", DataNascimento = new DateTime(1992, 12, 3) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Ricardo Alves", CPF = "762.623.904-00", DataNascimento = new DateTime(1980, 8, 25) },
        new Proprietario { Id = Guid.NewGuid(), Nome = "Patrícia Gomes", CPF = "153.509.460-56", DataNascimento = new DateTime(1998, 2, 14) }
        };

    if (!context.Set<Proprietario>().Any())
    {
        context.Set<Proprietario>().AddRange(oProprietarioList);

        context.SaveChanges();
    }

    var oVeiculoList = new List<Veiculo>
    {
        new Veiculo { Id = Guid.NewGuid(), Placa = "ABC-1234", Modelo = "Toyota Corolla", Ano = 2018, ProprietarioId = oProprietarioList[0].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "DEF-1723", Modelo = "Honda Civic", Ano = 2020, ProprietarioId = oProprietarioList[1].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "GHI-5678", Modelo = "Volkswagen Golf", Ano = 2017, ProprietarioId = oProprietarioList[2].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "JKL-2845", Modelo = "Chevrolet Onix", Ano = 2021, ProprietarioId = oProprietarioList[3].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "MNO-9012", Modelo = "Ford Ka", Ano = 2016, ProprietarioId = oProprietarioList[4].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "PQR-3567", Modelo = "Hyundai HB20", Ano = 2019, ProprietarioId = oProprietarioList[5].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "STU-3456", Modelo = "Renault Sandero", Ano = 2015, ProprietarioId = oProprietarioList[6].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "VWX-4589", Modelo = "Fiat Argo", Ano = 2022, ProprietarioId = oProprietarioList[7].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "YZA-7890", Modelo = "Jeep Renegade", Ano = 2020, ProprietarioId = oProprietarioList[8].Id },
        new Veiculo { Id = Guid.NewGuid(), Placa = "BCD-5212", Modelo = "Nissan Kicks", Ano = 2021, ProprietarioId = oProprietarioList[9].Id }
    };

    if (!context.Set<Veiculo>().Any())
    {
        context.Set<Veiculo>().AddRange(oVeiculoList);
        context.SaveChanges();
    }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<LoggingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
