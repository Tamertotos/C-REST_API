using Microsoft.AspNetCore.Mvc;
using Tutorial5.Models;
using Tutorial5.Services;

namespace Tutorial5.Controller;


[ApiController]
[Route("api/reservations")]
public class ReservationsController : ControllerBase
{
    private readonly IRoomServices _roomsServices;
    private readonly IReservationServices _reservationServices;

    public ReservationsController(IRoomServices rooms,  IReservationServices reservationServices)
    {
        _reservationServices = reservationServices;
        _roomsServices = rooms;
    }
    
    [HttpGet]
    public ActionResult<List<Reservation>> GetAll(DateOnly? date, string? status, int? roomId)
    {
        var reservations = _reservationServices.GetAll();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value).ToList();
    
        if (status != null)
            reservations = reservations.Where(r => r.Status == status).ToList();
    
        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value).ToList();

        if (!reservations.Any()) return NotFound();
        return Ok(reservations);
    }
    
    [HttpGet("{id:int}")]
    public ActionResult GetById(int id)
    {
        var rm = _reservationServices.GetById(id);
        if (rm == null)
            return NotFound();
        
        return Ok(rm);
    }

    [HttpPost]
    public ActionResult Create(Reservation reservation)
    {
        var room =  _roomsServices.GetById(reservation.RoomId);
        if (room == null)
            return BadRequest(new {message = "Room does not exists"});
        
        if (room.IsActive == false)
            return BadRequest(new {message = "Room does not active for the reservation"});
            
        try
        {
            
            _reservationServices.Create(reservation);
            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new {message = ex.Message});
        }
    }
    
    [HttpDelete("{id:int}")]
    public ActionResult Delete(int id)
    {
        var rm = _reservationServices.GetById(id);

        if (rm == null)
            return NotFound();

        _reservationServices.Delete(rm);
        return NoContent();
    }

    [HttpPut("{id:int}")]
    public ActionResult Update(int id, Reservation reservation)
    {
        var room =  _roomsServices.GetById(reservation.RoomId);
        if (room == null)
            return BadRequest(new {message = "Room does not exists"});
        if (room.IsActive == false)
            return BadRequest(new {message = "Room does not active for the reservation"});


        
        var existingRes = _reservationServices.GetById(id);
        if (existingRes == null)
            return NotFound();
        
        _reservationServices.Update(existingRes,reservation);
        return Ok("Updated successfully");
    }



}