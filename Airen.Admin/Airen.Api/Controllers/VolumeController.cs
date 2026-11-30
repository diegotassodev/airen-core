using Airen.Admin.Infrastructure.Models;

using Airen.Admin.Contracts.DTOs;
using Airen.Admin.Api.Mappers;
using Airen.Admin.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Airen.Admin.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class VolumeController : ControllerBase 
{
    private IRepository<Volume, ReadVolumeDto, UpdateVolumeDto> _repository;

    public VolumeController(IRepository<Volume, ReadVolumeDto, UpdateVolumeDto> repository) 
    {
        _repository = repository;
    }

    [HttpPost]
    public IActionResult AdicionaVolume([FromBody] CreateVolumeDto volumeDto) 
    {
        var volume = volumeDto.MapToVolume();

        _repository.Create(volume);
        
        return CreatedAtAction(nameof(BuscaVolumePorId), new {Id = volume.Id}, volume.MapToReadVolume());
    }

    [HttpGet]
    public IActionResult VerVolumes() 
    {
        var listaVolumes = _repository.ReadAll();
        return Ok(listaVolumes);
    }

    [HttpGet("{id}")]
    public IActionResult BuscaVolumePorId(int id)
    {
        var volume = _repository.ReadById(id);
        if (volume == null) return NotFound();
        else return Ok(volume);
    }

    [HttpPut("{id}")]
    public IActionResult AtualizaVolume(int id, [FromBody] UpdateVolumeDto volumeDto) 
    {
        var volume = _repository.ReadEntityById(id);
        if (volume == null) return NotFound();

        _repository.Update(volumeDto, volume);

        return Ok(volumeDto);
    } 

    [HttpDelete("{id}")]
    public IActionResult DeletaVolume (int id) 
    {
        var volume = _repository.ReadEntityById(id);
        if (volume == null) return NotFound();

        _repository.Delete(volume);

        return NoContent();
    }
}