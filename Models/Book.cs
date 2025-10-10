namespace library.Models;
public class Book : Bibliographic
{
    public int Id { get; set; }
    public int Code { get; set; }
    
    
    // Relacion de muchos n ---> 1 = loans  
    public ICollection<LoansBook> loansBooks { get; set; } = new List<LoansBook>();
}