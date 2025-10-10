using library.Data;
using library.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace library.Controllers;

public class LoansController : Controller
{
    private readonly AppDbContext _context;
    public LoansController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
      
        ViewBag.currentDate = DateTime.Now;
        
        // aqui primero traigo lo que tengo en la tabla de loans
        var loans = await _context.loans
            // el include me dice => traigame all lo relacionado a  book o user 
            .Include(l => l.book)
            .Include(l => l.user)
            .ToListAsync();
            
        foreach (var loan in loans)
        {
            Console.WriteLine($"BookId: {loan.BookId}");
            Console.WriteLine($"Book Title: {loan.book.title}");  // ejemplo
            Console.WriteLine($"User: {loan.user.Id}");
            Console.WriteLine($"Fecha Préstamo: {loan.LoandDate}");
            Console.WriteLine($"Fecha Devolución: {loan.ReturnDate}");
        }
        return View(loans);
    }

    // agregar 

    [HttpPost]
    public async Task<IActionResult> AddLoans(LoansBook loans)
    {
        Console.WriteLine("Entro a guardar libros ");
        try
        {
            await _context.loans.AddAsync(loans);
            // await _context.loans.AddRangeAsync(loans);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
}