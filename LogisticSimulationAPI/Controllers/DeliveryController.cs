using LogisticSimulationAPI.DTO;
using LogisticSimulationBusiness.Logic;
using Microsoft.AspNetCore.Mvc;

namespace LogisticSimulationAPI.Controllers;

[ApiController]
[Route("api/delivery")]
public class DeliveryController : ControllerBase
{
    private readonly IDeliveryService _service;

    public DeliveryController(IDeliveryService service)
    {
        _service = service;
    }
    
    
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var delivery = await _service.GetById(id);
        if (delivery == null)
            return NotFound();
        
        return Ok(delivery);
    }

    [HttpGet]
    [Route("all")]
    public async Task<IActionResult> GetAll()
    {
        var deliveries = await _service.GetAll();
        return Ok(deliveries);
    }

    [HttpPost]
    [Route("insert")]
    public async Task<IActionResult> InsertDelivery([FromBody] CreateDeliveryDTO newDelivery)
    {
        var insertedDelivery = await _service.CreateDelivery(newDelivery);
        if (insertedDelivery == null)
            return BadRequest();

        return CreatedAtAction(
            nameof(GetById),
            new {id = insertedDelivery.Id},
            insertedDelivery
            );
    }

    [HttpPatch]
    [Route("assign/{deliveryId}/{truckId}")]
    public async Task<IActionResult> AssignDelivery(int deliveryId, int truckId)
    {
        var delivery = await _service.AssignDeliveryToTruck(deliveryId, truckId);
        if (delivery == null)
            return NotFound();

        return Ok(delivery);
    }
}