using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using JurassicCode.Requests;
using JurassicCode.Db2;

namespace JurassicCode.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ParkController(ParkService parkService) : ControllerBase
{
    private readonly IParkService _parkService = parkService;

    [HttpPost("AddZone")]
    public IActionResult AddZone([FromBody] ZoneRequest request)
    {
        try
        {
            _parkService.AddZone(request.Name, request.IsOpen);
            return Ok("Zone added successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500);
        }
    }

    [HttpPost("AddDinosaurToZone")]
    public IActionResult AddDinosaurToZone([FromBody] AddDinosaurRequest request)
    {
        try
        {
            _parkService.AddDinosaurToZone(request.ZoneName, request.Dinosaur);
            return Ok("Dinosaur added to zone successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500);
        }
    }

    [HttpPost("MoveDinosaur")]
    public IActionResult MoveDinosaur([FromBody] MoveDinosaurRequest request)
    {
        try
        {
            _parkService.MoveDinosaur(request.FromZoneName, request.ToZoneName, request.DinosaurName);
            return Ok("Dinosaur moved successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500);
        }
    }

    [HttpPost("ToggleZone")]
    public IActionResult ToggleZone([FromBody] ZoneToggleRequest request)
    {
        try
        {
            _parkService.ToggleZone(request.ZoneName);
            return Ok("Zone toggled successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500);
        }
    }

    [HttpPost("CanSpeciesCoexist")]
    public IActionResult CanSpeciesCoexist([FromBody] SpeciesCoexistRequest request)
    {
        try
        {
            bool canCoexist = _parkService.CanSpeciesCoexist(request.Species1, request.Species2);
            return Ok(canCoexist);
        }
        catch (Exception ex)
        {
            return StatusCode(500);
        }
    }

    [HttpPost("GetDinosaursInZone")]
    public IActionResult GetDinosaursInZone([FromBody] ZoneRequest request)
    {
        try
        {
            var dinosaurs = _parkService.GetDinosaursInZone(request.Name);
            return Ok(dinosaurs);
        }
        catch (Exception ex)
        {
            return StatusCode(500);
        }
    }
}