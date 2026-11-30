using Airen.Admin.Contracts.DTOs;
using Airen.Admin.Infrastructure.Models;

namespace Airen.Admin.Api.Mappers;

public static class ParentescoExtensions 
{
    public static Parentesco MapToParentesco (this CreateParentescoDto dto) 
    {
        return new Parentesco 
        {
            IdPersonagem = dto.IdPersonagem,
            IdParente = dto.IdParente,
            TipoParentesco = dto.TipoParentesco
        };
    }

    public static Parentesco MapToParentesco(this UpdateParentescoDto dto, Parentesco parentesco) 
    {
        parentesco.IdPersonagem = dto.IdPersonagem;
        parentesco.IdParente = dto.IdParente;
        parentesco.TipoParentesco = dto.TipoParentesco;
        return parentesco;
    }

    public static ReadParentescoDto MapToReadParentesco (this Parentesco obj) 
    {
        return new ReadParentescoDto 
        {
            Id = obj.Id,
            IdPersonagem = obj.IdPersonagem,
            IdParente = obj.IdParente,
            NomePersonagem = obj.Personagem!.Nome,
            NomeParente = obj.Parente!.Nome,
            TipoParentesco = obj.TipoParentesco
        };
    }
}