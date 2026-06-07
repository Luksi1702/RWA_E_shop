using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ETrgovina.DAL.Models;
using Microsoft.EntityFrameworkCore; 
using System.Linq; 

namespace WebApplication.Controllers
{
    [Authorize] 
    public class NarudzbeController : Controller
    {
        private readonly EtrgovinaContext _context;

        public NarudzbeController(EtrgovinaContext context) { _context = context; }

        [HttpPost]
        public async Task<IActionResult> Dodaj(int proizvodId)
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(email))
            {
                return Challenge();
            }

            var korisnik = await _context.Korisniks.FirstOrDefaultAsync(u => u.Email == email);
            if (korisnik == null)
            {
                return Challenge();
            }

            var proizvod = await _context.Proizvods.FindAsync(proizvodId);
            if (proizvod == null)
            {
                return NotFound();
            }

            var narudzba = new Narudzba
            {
                KorisnikId = korisnik.KorisnikId,
                DatumKreiranja = DateTime.Now,
                UkupnaCijena = proizvod.Cijena
            };

            _context.Narudzbas.Add(narudzba);
            await _context.SaveChangesAsync();

            var stavka = new NarudzbaProizvod
            {
                NarudzbaId = narudzba.NarudzbaId,
                ProizvodId = proizvodId,
                Kolicina = 1
            };

            _context.NarudzbaProizvods.Add(stavka);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Narudžba je uspješno kreirana!";
            return RedirectToAction("Index", "Home");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminPregled()
        {
            var narudzbe = await _context.Narudzbas
                .Include(n => n.Korisnik) 
                .Include(n => n.NarudzbaProizvods) 
                    .ThenInclude(np => np.Proizvod) 
                .OrderByDescending(n => n.DatumKreiranja)
                .ToListAsync();

            return View(narudzbe);
        }
    }
}
