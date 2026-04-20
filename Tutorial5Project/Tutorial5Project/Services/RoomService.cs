using Tutorial5.Models;

namespace Tutorial5.Services;

public class RoomService : IRoomServices
{
    

    private readonly  List<Room> _rooms = new()
    {
        new Room { Id = 1, Name = "LAB 101",  BuildingCode = "A" , Floor = 2, Capacity = 20, HasProjecter  =  true , IsActive = true},
        new Room { Id = 2, Name = "LAB 201",  BuildingCode = "A" , Floor = 3, Capacity = 15, HasProjecter  =  true , IsActive = true},
        new Room { Id = 3, Name = "LAB 301",  BuildingCode = "B" , Floor = 0, Capacity = 10, HasProjecter  =  false , IsActive = false},
        new Room { Id = 4, Name = "LAB 401",  BuildingCode = "B" , Floor = 1, Capacity = 10, HasProjecter  =  true , IsActive = false},
        new Room { Id = 5, Name = "LAB 501",  BuildingCode = "B" , Floor = 4, Capacity = 10, HasProjecter  =  true , IsActive = false},
        new Room { Id = 6, Name = "LAB 601",  BuildingCode = "C" , Floor = 0, Capacity = 10, HasProjecter  =  false , IsActive = false},
        new Room { Id = 7, Name = "LAB 701",  BuildingCode = "C" , Floor = 1, Capacity = 10, HasProjecter  =  true , IsActive = true},
        new Room { Id = 8, Name = "LAB 801",  BuildingCode = "D" , Floor = 2, Capacity = 10, HasProjecter  =  false , IsActive = true},
    };

    public List<Room> GetAll()
    {
        return _rooms;
    }
    
    public Room? GetById(int id)
    {
        return _rooms.FirstOrDefault(s => s.Id == id);
    }

    public List<Room?> GetByBuildingCode(string buildingCode)
    {
        return _rooms.Where(s => s.BuildingCode == buildingCode).ToList();
    }


    public void Create(Room room)
    {
        _rooms.Add(room);
    }

    public void Delete(Room room)
    {
        
        _rooms.Remove(room);
    }
    
    public void Update(Room existingRoom, Room updatedRoom)
    {
        existingRoom.Name = updatedRoom.Name;
        existingRoom.BuildingCode = updatedRoom.BuildingCode;
        existingRoom.Floor = updatedRoom.Floor;
    }
}