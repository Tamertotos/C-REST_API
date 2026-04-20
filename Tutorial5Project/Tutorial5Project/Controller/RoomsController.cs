using Microsoft.AspNetCore.Mvc;
using Tutorial5.Models;
using Tutorial5.Services;

namespace Tutorial5.Controller;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IRoomServices _roomsServices;
    private readonly IReservationServices _reservationServices;

    public RoomsController(IRoomServices rooms,  IReservationServices reservationServices)
    {
        _reservationServices = reservationServices;
        _roomsServices = rooms;
    }

    [HttpGet]
    public ActionResult<List<Room>> GetAll(int? capacity, bool? hasProjector, bool? isActive)
    {
        var rooms = _roomsServices.GetAll();

        if (capacity.HasValue)
            rooms = rooms.Where(r => r.Capacity == capacity.Value).ToList();
    
        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjecter == hasProjector.Value).ToList();
    
        if (isActive.HasValue)
            rooms = rooms.Where(r => r.IsActive == isActive.Value).ToList();

        if (!rooms.Any()) return NotFound();
        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public ActionResult GetById(int id)
    {
        var rm = _roomsServices.GetById(id);
        if (rm == null)
            return NotFound();
        
        return Ok(rm);
    }
    
    [HttpGet("{code}")]
    public ActionResult GetByBuildingCode(string code)
    {
        var rm = _roomsServices.GetByBuildingCode(code);
        if (!rm.Any())
            return NotFound();
        
        return Ok(rm);
    }
    
    [HttpPost]
    public ActionResult Create(Room room)
    {
        try
        {
            _roomsServices.Create(room);
            return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public ActionResult Delete(int id)
    {
        var rm = _roomsServices.GetById(id);
        var res = _reservationServices.GetById(id);
       
        if (rm == null)
            return NotFound();
        
        if (res != null && res.RoomId == rm.Id)
            return Conflict();


        

        _roomsServices.Delete(rm);
        return NoContent();
    }

    [HttpPut("{id:int}")]
    public ActionResult Update(int id, Room room)
    {
        var existingRoom = _roomsServices.GetById(id);
        if (existingRoom == null)
            return NotFound();
        
        _roomsServices.Update(existingRoom, room);
        return Ok("Updated successfully");
    }
}