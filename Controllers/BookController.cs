using library.Data;
using library.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace library.Controllers;

public class BookController : Controller
{
    // configuracion para la db intancia 
    private readonly AppDbContext _context;
    public BookController(AppDbContext context)
    {
        _context = context;
    }
    
    
    // agregar un libro 
    [HttpPost]
    public async Task<IActionResult> AddBook(Book book)
    {
        await _context.books.AddAsync(book);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    
    // treaer los libros de la db 

    public async Task<IActionResult> Index()
    {
        var books = await _context.books.ToListAsync();
        return View(books);
    }
    
    
    //Eliminar por id 

    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.books.FirstOrDefaultAsync(b => b.Id == id);
        if (book != null)
        {
            _context.books.Remove(book);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}
