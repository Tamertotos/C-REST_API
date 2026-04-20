using System.ComponentModel.DataAnnotations;

namespace Tutorial5.Models;

public class Room
{
    
    
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(10)]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "Building code is required")]
    public string BuildingCode { get; set; }
    public int Floor  { get; set; }
    
    [Range(0, 25, ErrorMessage = "Capacity cannot be less than 0")]
    public int Capacity  { get; set; }
    public bool HasProjecter { get; set; }
    public bool IsActive { get; set; }
    
}