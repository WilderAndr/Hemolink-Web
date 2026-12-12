using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HemolinkWeb.Data;
using HemolinkWeb.Models;
using System.Linq;
using System.Threading.Tasks;

namespace HemolinkWeb.Controllers;

public class HomeController : Controller
{
    private readonly HemolinkDbContext _db;

    public HomeController(HemolinkDbContext db)
    {
        _db = db;
    }

 
    public async Task<IActionResult> Index()
    {
        
        ViewBag.TotalDonantes = await _db.Donantes.CountAsync();
        ViewBag.TotalSolicitudes = await _db.Solicitudes.CountAsync();
        ViewBag.TotalBancos = await _db.BancosSangre.CountAsync();

        
        ViewBag.UltimosDonantes = await _db.Donantes
            .Include(d => d.Usuario)
            .OrderByDescending(d => d.Id) 
            .Take(5)
            .ToListAsync();

        return View();
    }

      public async Task<IActionResult> Donantes()
    {
        var lista = await _db.Donantes.Include(d => d.Usuario).ToListAsync();
        return View(lista);
    }

        public async Task<IActionResult> Solicitudes()
    {
        var lista = await _db.Solicitudes.OrderByDescending(s => s.CreatedAt).ToListAsync();
        return View(lista);
    }

    public IActionResult RegistrarSolicitud() => View();
    public IActionResult RevisionSolicitudes() => View();
    public IActionResult Matching() => View();
    public IActionResult Instituciones() => View();
}