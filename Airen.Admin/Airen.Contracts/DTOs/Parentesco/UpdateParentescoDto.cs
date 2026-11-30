using System.ComponentModel.DataAnnotations;
using Airen.Admin.Infrastructure.Models;

namespace Airen.Admin.Contracts.DTOs;

public record UpdateParentescoDto {

    [Required (ErrorMessage = "O id do personagem não foi definido")]
    public int IdPersonagem {get;set;}

    [Required (ErrorMessage = "O id do parente não foi definido")]
    public int IdParente {get;set;}

    public string? TipoParentesco {get;set;}
}