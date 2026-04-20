using Microsoft.AspNetCore.Http.HttpResults;
using Tutorial5.Models;

namespace Tutorial5.Services;

public class ReservationService : IReservationServices
{
    
   
    
    private readonly List<Reservation> _reservations = new()
    {
        new Reservation {Id=1, RoomId=1 ,OrganizerName = "TamerCan", Topic = "Workshop", Date= new DateOnly(2025,01,01), StartTime = new TimeOnly(9,0), EndTime = new TimeOnly(12,0), Status="confirmed"},
        new Reservation {Id=2, RoomId=2,OrganizerName = "Anıl", Topic = "Conference", Date= new DateOnly(2025,02,01), StartTime = new TimeOnly(10,0), EndTime = new TimeOnly(18,0), Status="confirmed"},
        new Reservation {Id=3, RoomId=3,OrganizerName = "Dogukan", Topic = "Workshop", Date= new DateOnly(2025,03,01), StartTime = new TimeOnly(11,0), EndTime = new TimeOnly(19,0), Status="confirmed"},
        new Reservation {Id=4, RoomId=4,OrganizerName = "Batuhan", Topic = "Conference", Date= new DateOnly(2025,04,01), StartTime = new TimeOnly(12,0), EndTime = new TimeOnly(20,0), Status="confirmed"},
        new Reservation {Id=5, RoomId=5,OrganizerName = "Omer", Topic = "Party", Date= new DateOnly(2025,05,01), StartTime = new TimeOnly(13,0), EndTime = new TimeOnly(21,0), Status="refused"},
        new Reservation {Id=6, RoomId=6,OrganizerName = "Defne", Topic = "Workshop", Date= new DateOnly(2025,06,01), StartTime = new TimeOnly(14,0), EndTime = new TimeOnly(22,0), Status="confirmed"},
    };

    
    public List<Reservation> GetAll()
    {
        return _reservations;
    }
    
    public Reservation? GetById(int id)
    {
        return _reservations.FirstOrDefault(s => s.Id == id);
    }

    public void Create(Reservation res)
    {
        _reservations.Add(res);
    }

    public void Delete(Reservation res)
    {
        _reservations.Remove(res);
    }

    public void Update(Reservation existingRes, Reservation updatedRes)
    {
        existingRes.Id = updatedRes.Id;
        existingRes.RoomId = updatedRes.RoomId;
        existingRes.OrganizerName = updatedRes.OrganizerName;
        existingRes.Topic = updatedRes.Topic;
        existingRes.Date = updatedRes.Date;
        existingRes.StartTime = updatedRes.StartTime;
        existingRes.EndTime = updatedRes.EndTime;
        existingRes.Status = updatedRes.Status;
    }


    
    
}