using System.ComponentModel.DataAnnotations;
using Airen.Admin.Infrastructure.Models;

namespace Airen.Admin.Contracts.DTOs;

public record ReadCapituloDto {

    public int Id {get;set;}
    public int Numero {get;set;}
    public string? Titulo {get;set;}
    public string? Resumo {get;set;}
    public int NumeroPaginas {get;set;}
    public int NumeroVolume {get;set;}
}