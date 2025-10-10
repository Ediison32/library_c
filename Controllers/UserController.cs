using library.Data;
using library.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace library.Controllers;

public class UserController : Controller
{
    // configuracion para la db intancia 
    private readonly AppDbContext _context;
    public UserController(AppDbContext context)
    {
        _context = context;
    }
    
    // agregar un usuario
    [HttpPost]
    // para asincronismo agregamos async task<>
    public async Task<IActionResult> AddUser(User User)
    {
        
        // agregar nuevo usuario 
        await _context.users.AddAsync(User);
        await _context.SaveChangesAsync();
       
        return RedirectToAction("Index");
    }
    
    
    
    // traer los usuarios de la db 
    public async Task<IActionResult> Index(int? ediUserId)
    {
        var users = await _context.users.ToListAsync();
        return View(users);
    }
    
    // eliminar usuario por id 
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.users.FirstOrDefaultAsync(u => u.Id == id);
        if (user != null)
        {
            _context.users.Remove(user);  // no necesita await porque es un metodo sincronico 
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
    
    // actualizar 
    public async Task<IActionResult> Update(int id)
    {
        var user = await _context.users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        ViewBag.UserToUpdate = user;
        // ojo retornamos la vista  al modelo principal . --->7
        // var users = await _context.Users.ToListAsync();
        return View("Index");
    }
}