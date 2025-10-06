using library.Data;
using library.Models;
using Microsoft.AspNetCore.Mvc;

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
    public IActionResult AddUser(User User)
    {
        // agregar nuevo usuario 
        _context.users.Add(User);
        _context.SaveChanges();
       
        return RedirectToAction("Index");
    }
    
    // traer los usuarios de la db 
    public IActionResult Index()
    {
        var users = _context.users.ToList();
        return View(users);
    }
    
    // eliminar usuario por id 
    public IActionResult Delete(int id)
    {
        var user = _context.users.FirstOrDefault(u => u.Id == id);
        if (user != null)
        {
            _context.users.Remove(user);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }
    
    // actualizar 
}