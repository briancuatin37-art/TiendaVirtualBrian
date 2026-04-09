using Microsoft.AspNetCore.Mvc;
using System.Linq;
using TiendaVirtualBrian.Models;
using TiendaVirtualBrian.Data;

public class UsuarioController : Controller
{
    private readonly TiendaContext _context;

    public UsuarioController(TiendaContext context)
    {
        _context = context;
    }

    // LISTAR
    public IActionResult Index()
    {
        var usuarios = _context.Usuarios.ToList();
        return View(usuarios);
    }

    // CREAR (GET)
    public IActionResult Create()
    {
        return View();
    }

    // CREAR (POST)
    [HttpPost]
    public IActionResult Create(Usuario usuario)
    {
        if (ModelState.IsValid)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges(); 
            return RedirectToAction("Index");
        }
        return View(usuario);
    }

    // EDITAR (GET)
    public IActionResult Edit(int id)
    {
        var usuario = _context.Usuarios.Find(id);
        return View(usuario);
    }

    // EDITAR (POST)
    [HttpPost]
    public IActionResult Edit(Usuario usuario)
    {
        if (ModelState.IsValid)
        {
            _context.Usuarios.Update(usuario);
            _context.SaveChanges(); // 👈 GUARDA CAMBIOS
            return RedirectToAction("Index");
        }
        return View(usuario);
    }

    // ELIMINAR (GET)
    public IActionResult Delete(int id)
    {
        var usuario = _context.Usuarios.Find(id);
        return View(usuario);
    }

    // ELIMINAR (POST)
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var usuario = _context.Usuarios.Find(id);
        if (usuario != null)
        {
            _context.Usuarios.Remove(usuario);
            _context.SaveChanges(); // 👈 ELIMINA EN BD
        }
        return RedirectToAction("Index");
    }
}