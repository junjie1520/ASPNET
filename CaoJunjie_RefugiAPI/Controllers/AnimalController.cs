using System.Xml.Serialization;
using CaoJunjie_API.DTOs;
using CaoJunjie_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaoJunjie_API.Controllers;

[ApiController]
[Route("api/animals")]
public class AnimalController
{
    private readonly AnimalService _animalService;
    public AnimalController(AnimalService animalService)
    {
        _animalService = animalService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAnimals()
    {
        return await _animalService.GetAnimals();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAnimal(int id)
    {
        return await _animalService.GetAnimal(id);
    }

    [HttpGet("disponibles/{especie}")]
    public async Task<IActionResult> GetDisponiblesEspecie(string especie)
    {
        return await _animalService.GetDisponiblesEspecie(especie);
    }

    [HttpGet("xip/{codi}")]
    public async Task<IActionResult> GetAnimalPerXip(string codi)
    {
        return await _animalService.GetAnimalPerXip(codi);
    }

    [HttpGet("cerca")]
    public async Task<IActionResult> GetAnimalsPerNom([FromQuery] string? text)
    {
        return await _animalService.GetAnimalsPerNom(text);
    }

    [HttpPost]
    public async Task<IActionResult> CrearAnimal(AnimalDTO dto)
    {
        return await _animalService.CrearAnimal(dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarAnimal(int id)
    {
        return await _animalService.EliminarAnimal(id);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ModificarAnimal(int id, [FromQuery] string? nom, [FromQuery] double? pes)
    {
        return await _animalService.ModificarAnimal(id, nom, pes);
    }
}