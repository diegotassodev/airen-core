using Airen.Admin.Api.Mappers;
using Airen.Admin.Api.Repositories;
using Airen.Admin.Contracts.DTOs;
using Airen.Admin.Infrastructure.Context;
using Airen.Admin.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

public class ParentescoRepository : IRepository<Parentesco, ReadParentescoDto, UpdateParentescoDto>
{
    private AirenContext _context;

    public ParentescoRepository(AirenContext context) 
    {
        _context = context;
    }

    public ReadParentescoDto? Create(Parentesco parentesco)
    {
        parentesco.Personagem = _context.Personagens!.Find(parentesco.IdPersonagem);
        parentesco.Parente = _context.Personagens!.Find(parentesco.IdParente);
        if (parentesco.Personagem is null || parentesco.Parente is null)
            return null;

        _context.Parentescos!.Add(parentesco);
        _context.SaveChanges();
        return parentesco.MapToReadParentesco();
    }

    public IEnumerable<ReadParentescoDto> ReadAll() 
    {
        return _context.Parentescos!
            .Include(p => p.Personagem)
            .Include(p => p.Parente)
            .Select(p => p.MapToReadParentesco()).ToList();
    }

    public ReadParentescoDto? ReadById(int id) 
    {
        var parentesco =_context.Parentescos!.FirstOrDefault(p => p.Id == id);
        if (parentesco is not null) return parentesco.MapToReadParentesco();
        else return null;
    }

    public Parentesco? ReadEntityById(int id) 
    {
        var parentesco =_context.Parentescos!.FirstOrDefault(p => p.Id == id);
        if (parentesco is not null) return parentesco;
        else return null;
    }

    public ReadParentescoDto? Update(UpdateParentescoDto parentescoDto, Parentesco parentesco)
    {
        var novoParentesco = parentescoDto.MapToParentesco(parentesco);
        _context.SaveChanges();
        return novoParentesco.MapToReadParentesco();
    }

    public void Delete(Parentesco parentesco)
    {
        _context.Parentescos!.Remove(parentesco);
        _context.SaveChanges();
    }
}
