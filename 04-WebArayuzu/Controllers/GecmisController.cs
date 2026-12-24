using AutoMapper;
using _04_WebArayuzu.Models;
using _04_WebArayuzu.Repositories;
using _04_WebArayuzu.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _04_WebArayuzu.Controllers;

// ============================================================
//  TAHMİN GEÇMİŞİ CONTROLLER (final)
//  Veritabanındaki kayıtları listeler ve AJAX ile siler.
//  Repository: tek GenericRepository<TahminKaydi>
//  Dönüşüm   : AutoMapper (MapProfile) ile entity -> ViewModel
// ============================================================

public class GecmisController : Controller
{
    private readonly GenericRepository<TahminKaydi> _repo;
    private readonly IMapper _mapper;

    public GecmisController(GenericRepository<TahminKaydi> repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // GET /Gecmis
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Aktif"] = "gecmis";

        // Yalnız aktif kayıtlar, en yeni en üstte.
        var kayitlar = await _repo.Where(k => k.IsActive)
                                  .OrderByDescending(k => k.Created)
                                  .ToListAsync();

        var model = _mapper.Map<List<TahminKaydiModel>>(kayitlar);
        return View(model);
    }

    // AJAX: POST /Gecmis/Sil/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var kayit = await _repo.GetByIdAsync(id);
        if (kayit == null)
            return NotFound(new { basarili = false, mesaj = "Kayıt bulunamadı." });

        await _repo.DeleteAsync(id);
        return Json(new { basarili = true, mesaj = "Kayıt silindi." });
    }
}
