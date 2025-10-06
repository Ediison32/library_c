using libraryPublic.Models;

namespace library.Models;

public class User : Person
{
    public int Id { get; set; }
    public bool Status { get; set; }
    
}