using Airen.Admin.Infrastructure.Models;

using Airen.Admin.Contracts.DTOs;
using Airen.Admin.Api.Mappers;
using Microsoft.AspNetCore.Mvc;
using Airen.Admin.Api.Repositories;

namespace Airen.Admin.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class HabilidadeController : ControllerBase 
{
    private IRepository<Habilidade, ReadHabilidadeDto, UpdateHabilidadeDto> _repository;

    public HabilidadeController(IRepository<Habilidade, ReadHabilidadeDto, UpdateHabilidadeDto> repository) 
    {
        _repository = repository;
    }

    [HttpPost]
    public IActionResult AdicionarHabilidade([FromBody] CreateHabilidadeDto habilidadeDto) 
    {
        var habilidade = habilidadeDto.MapToHabilidade();
        _repository.Create(habilidade);
        return CreatedAtAction(nameof(BuscaHabilidadePorId), new {Id = habilidade.Id}, habilidade.MapToReadHabilidade());
    }

    [HttpGet]
    public IActionResult VerHabilidades() 
    {
        var listaHabilidades = _repository.ReadAll();
        return Ok(listaHabilidades);
    }

    [HttpGet("{id}")]
    public IActionResult BuscaHabilidadePorId(int id) 
    {
        var habilidade = _repository.ReadById(id);
        if (habilidade == null) return NotFound();
        else return Ok(habilidade);
    }

    [HttpPut("{id}")]
    public IActionResult AtualizaHabilidade(int id, [FromBody] UpdateHabilidadeDto habilidadeDto) 
    {
        var habilidade = _repository.ReadEntityById(id);
        if (habilidade == null) return NotFound();

        _repository.Update(habilidadeDto, habilidade);

        return Ok(habilidadeDto);
    } 

    [HttpDelete("{id}")]
    public IActionResult DeletaHabilidade (int id) 
    {
        var habilidade = _repository.ReadEntityById(id);
        if (habilidade == null) return NotFound();

        _repository.Delete(habilidade);

        return NoContent();
    }
}