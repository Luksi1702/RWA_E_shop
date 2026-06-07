using Microsoft.AspNetCore.Mvc;
using ETrgovina.DAL.Models;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using WebApplication.DTOs;

namespace WebApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly EtrgovinaContext _context;
        private readonly IMapper _mapper;

        public HomeController(EtrgovinaContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: /Home/Index
        public async Task<IActionResult> Index(string? searchString, int pg = 1)
        {
            const int pageSize = 6;
            pg = Math.Max(pg, 1);

            var upit = _context.Proizvods
                .Include(p => p.Kategorija)
                .Include(p => p.Drzavas)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                upit = upit.Where(s => s.Naziv.Contains(searchString) ||
                                       (s.Opis != null && s.Opis.Contains(searchString)));
            }

            var ukupnoProizvoda = await upit.CountAsync();
            var ukupnoStranica = Math.Max(1, (int)Math.Ceiling((double)ukupnoProizvoda / pageSize));
            pg = Math.Min(pg, ukupnoStranica);

            var proizvodiEntiteti = await upit
                .OrderBy(p => p.Naziv)
                .Skip((pg - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Mapiranje u DTO
            var modelZaPrikaz = _mapper.Map<List<ProizvodDTO>>(proizvodiEntiteti);

            ViewBag.CurrentPage = pg;
            ViewBag.TotalPages = ukupnoStranica;
            ViewBag.SearchString = searchString;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_ProizvodiPartial", modelZaPrikaz);
            }

            return View(modelZaPrikaz);
        }
    }
}
