using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_glebko.Data;
using wt_lab12_12auth_validation_glebko.Models;

namespace wt_lab12_12auth_validation_glebko.Pages.Flights;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Flight Flight { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // РџРѕР»СѓС‡Р°РµРј СЂРµР№СЃ РёР· Р±Р°Р·С‹ РґР°РЅРЅС‹С…
        var existing = await _context.Flights.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        Flight = existing;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Flight.vremya_vileta = DateTime.SpecifyKind(Flight.vremya_vileta, DateTimeKind.Utc);

        // РќР°С…РѕРґРёРј СЃСѓС‰РµСЃС‚РІСѓСЋС‰РёР№ СЂРµР№СЃ РІ Р±Р°Р·Рµ
        var existing = await _context.Flights.FindAsync(Flight.nomer_reisa);
        if (existing == null)
        {
            return NotFound();
        }

        // РћР±РЅРѕРІР»СЏРµРј РїРѕР»СЏ
        existing.gorod_vilet = Flight.gorod_vilet;
        existing.gorod_prilet = Flight.gorod_prilet;
        existing.vremya_vileta = Flight.vremya_vileta;
        existing.cena = Flight.cena;
        existing.mesta = Flight.mesta;
        existing.dostupno = Flight.dostupno;

        // РЎРѕС…СЂР°РЅСЏРµРј РёР·РјРµРЅРµРЅРёСЏ РІ Р±Р°Р·Рµ РґР°РЅРЅС‹С…!
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
