using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices.JavaScript;

namespace library.Models;
public class LoansBook
{
    public int Id { get; set; }
    
    
    [ForeignKey("User")]
    public int UserId { get; set; }
    public User user { get; set; }
    
    [ForeignKey("Book")]
    public int BookId { get; set; }
    // relacion de 1 --> n  = books  ====> ojito 
    public Book book { get; set; }
    
    
    public DateTime LoandDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public string Status { get; set; } = "---";
}