using Tutorial5.Models;

namespace Tutorial5.Services;

public interface IRoomServices
{
    List<Room> GetAll();
    Room? GetById(int id);
    List<Room?> GetByBuildingCode(string buildingCode);
    void Create(Room room);
    void Delete(Room room);
    void Update(Room existingRoom, Room updatedRoom);
}