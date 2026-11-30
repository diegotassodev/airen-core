using Airen.Admin.Contracts.DTOs;
using Airen.Admin.Infrastructure.Models;

namespace Airen.Admin.Api.Mappers;

public static class HabilidadeExtensions 
{
    public static Habilidade MapToHabilidade(this CreateHabilidadeDto dto) 
    {
        return new Habilidade 
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            IdPotentia = dto.IdPotentia
        };
    }

    public static Habilidade MapToHabilidade(this UpdateHabilidadeDto dto) 
    {
        return new Habilidade 
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            IdPotentia = dto.IdPotentia
        };
    }

    public static Habilidade MapToHabilidade(this UpdateHabilidadeDto dto, Habilidade habilidade) 
    {
        habilidade.Nome = dto.Nome;
        habilidade.Descricao = dto.Descricao;
        habilidade.IdPotentia = dto.IdPotentia;
        return habilidade;
    }

    public static ReadHabilidadeDto MapToReadHabilidade(this Habilidade obj) 
    {
        return new ReadHabilidadeDto 
        {
            Id = obj.Id,
            Nome = obj.Nome,
            Descricao = obj.Descricao,
            NomePotentia = obj.Potentia!.Nome
        };
    }
}