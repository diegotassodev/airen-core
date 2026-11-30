using System.ComponentModel.DataAnnotations;
using Airen.Admin.Infrastructure.Models;

namespace Airen.Admin.Contracts.DTOs;

public record ReadAfiliacaoDto {

    public int Id {get;set;}
    public string? Nome {get;set;}
    public string? Descricao {get;set;}

}