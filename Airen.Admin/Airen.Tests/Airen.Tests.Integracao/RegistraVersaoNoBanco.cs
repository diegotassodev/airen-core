using Airen.Admin.Api.Controllers;
using Airen.Admin.Api.Repositories;
using Airen.Admin.Contracts.DTOs;
using Airen.Admin.Infrastructure.Models;
using Airen.Admin.Tests.Integracao.Fixture;
using Bogus;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Airen.Admin.Tests.Integracao;

[Collection("CollectionFixture")]
public class RegistraVersaoNoBanco
{
    private readonly MySqlFixture fixture;

    public RegistraVersaoNoBanco(MySqlFixture mySqlFixture)
    {
        fixture = mySqlFixture;
    }

    [Fact]
    public async Task GeraVersaoNoBancoEObtemVersaoEspecifica()
    {
        // Arrange
        using var context = fixture.CreateContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        var personagem = new Personagem
        {
            Id = 1,
            Nome = "Personagem com versoes",
            EstaVivo = true
        };
        await context.Personagens!.AddAsync(personagem);

        var faker = new Faker<Versao>()
            .RuleFor(v => v.Id, f => f.IndexFaker + 1)
            .RuleFor(v => v.Nome, f => f.Name.FirstName())
            .RuleFor(v => v.Genero, f => f.PickRandom("Masculino", "Feminino"))
            .RuleFor(v => v.IdadeInicial, f => f.Random.Int(10, 30))
            .RuleFor(v => v.IdadeFinal, f => f.Random.Int(31, 60))
            .RuleFor(v => v.Descricao, f => f.Lorem.Sentence())
            .RuleFor(v => v.Personalidade, f => f.Lorem.Word())
            .RuleFor(v => v.IdPersonagem, _ => personagem.Id);

        var lista = faker.Generate(50);
        var versaoEspecifica = new Versao
        {
            Id = 51,
            Nome = "Versao especifica",
            Genero = "Masculino",
            IdadeInicial = 18,
            IdadeFinal = 30,
            Descricao = "Esta versao deve ser encontrada",
            Personalidade = "Determinado",
            IdPersonagem = personagem.Id
        };

        await context.Versoes!.AddRangeAsync(lista);
        await context.Versoes.AddAsync(versaoEspecifica);
        await context.SaveChangesAsync();
    
        // Act
        var encontrada = await context.Versoes
            .Include(v => v.Personagem)
            .SingleAsync(v => v.Id == versaoEspecifica.Id);

        // Assert   
        Assert.Equal("Versao especifica", encontrada.Nome);
        Assert.Equal("Determinado", encontrada.Personalidade);
        Assert.Equal("Personagem com versoes", encontrada.Personagem!.Nome);
    }

    [Fact]
    public async Task CriaVersaoComVolumesRelacionadosNoBanco()
    {
        using var context = fixture.CreateContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        var personagem = new Personagem
        {
            Nome = "Personagem da nova versão",
            EstaVivo = true
        };
        var volume = new Volume
        {
            Numero = 1,
            Nome = "Volume relacionado"
        };
        context.Personagens!.Add(personagem);
        context.Volumes!.Add(volume);
        await context.SaveChangesAsync();

        var controller = new VersaoController(new VersaoRepository(context), context);
        var resultado = controller.AdicionaVersao(new CreateVersaoDto
        {
            Nome = "Versão criada",
            Genero = "Fantasia",
            IdadeInicial = 10,
            IdadeFinal = 20,
            Descricao = "Descrição da versão",
            Personalidade = "Determinada",
            IdPersonagem = personagem.Id,
            IdVolumes = [volume.Id]
        });

        var resposta = Assert.IsType<CreatedAtActionResult>(resultado);
        var versaoCriada = Assert.IsType<ReadVersaoDto>(resposta.Value);

        using var verificacao = fixture.CreateContext();
        var versaoPersistida = await verificacao.Versoes!
            .Include(versao => versao.Personagem)
            .Include(versao => versao.Volumes)
            .SingleAsync(versao => versao.Id == versaoCriada.Id);

        Assert.Equal(personagem.Id, versaoPersistida.IdPersonagem);
        Assert.Equal("Versão criada", versaoPersistida.Nome);
        Assert.Equal(personagem.Nome, versaoPersistida.Personagem!.Nome);
        Assert.Contains(versaoPersistida.Volumes!, item => item.Id == volume.Id);
    }
}
