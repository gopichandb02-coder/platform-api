using Microsoft.AspNetCore.Mvc;
using Api.Data;
using Api.Models;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly AppDbContext _context;

    public DevicesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetDevices()
    {
        var devices = _context.Devices.ToList();

        return Ok(devices);
    }

    [HttpPost]
    public IActionResult AddDevice(Device device)
    {
        _context.Devices.Add(device);

        _context.SaveChanges();

        return Ok(device);
    }
}