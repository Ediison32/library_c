using libraryPublic.Models;

namespace library.Models;

public class User : Person
{
    public int Id { get; set; }
    public bool Status { get; set; }
    
    // Relacion de muchnos --> 1 == loans 
    public ICollection<LoansBook> LoansBooks { get; set; } = new List<LoansBook>();

}