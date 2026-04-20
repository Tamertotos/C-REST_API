using Tutorial5.Models;

namespace Tutorial5.Services;

public interface IReservationServices
{
    List<Reservation> GetAll();
    Reservation? GetById(int id);
    void Create(Reservation res);
    void Delete(Reservation res);
    void Update(Reservation existingRes, Reservation updatedRes);
}