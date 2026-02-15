using LogisticSimulationBusiness.Logic;
using Microsoft.AspNetCore.Mvc;

namespace LogisticSimulationAPI.Controllers;

[ApiController]
[Route("api/truck")]
public class TruckController : ControllerBase
{
    private readonly ITruckService _service;

    public TruckController(ITruckService service)
    {
        _service = service;
    }
    
    [HttpGet]
    [Route("all")]
    public async Task<IActionResult> GetAll()
    {
        var trucks = await _service.GetAllTrucks();
        return Ok(trucks);
    }
    
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var truck = await _service.GetById(id);
        if (truck == null)
            return NotFound();
        
        return Ok(truck);
    }
    

    [HttpGet]
    [Route("insert-sample-data")]
    public async Task<IActionResult> InsertSampleData()
    {
        var inserts = await _service.InsertSampleData();
        if (inserts > 0)
        {
            return Ok($"Inserted {inserts} objects!");
        }

        return BadRequest();
    }
}