

namespace libraryPublic.Models;

public abstract class Person
{
    
    public string Name { get; set; }
    public string Dni { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public string PhoneNumber { get; set; }
    public string Enum { get; set; } = "user";

}