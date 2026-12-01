using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_glebko.Data;
using wt_lab12_12auth_validation_glebko.Models;

namespace wt_lab12_12auth_validation_glebko.Pages.Flights;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    // РЎРІРѕР№СЃС‚РІРѕ, РєРѕС‚РѕСЂРѕРµ РёСЃРїРѕР»СЊР·СѓРµС‚ РІР°С€ Index.cshtml
    public IList<Flight> Flights { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Flights.AsQueryable();

        // РџРѕРёСЃРє РїРѕ РіРѕСЂРѕРґР°Рј (РµСЃР»Рё РІРІРµР»Рё РІ СЃС‚СЂРѕРєСѓ РїРѕРёСЃРєР°)
        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(p => p.gorod_prilet.Contains(Search) || p.gorod_vilet.Contains(Search));
        }

        Flights = await query.OrderBy(p => p.nomer_reisa).ToListAsync();
    }

    // РћР±СЂР°Р±РѕС‚С‡РёРє РґР»СЏ СѓРґР°Р»РµРЅРёСЏ (РµСЃР»Рё РґРѕР±Р°РІРёС‚Рµ РєРЅРѕРїРєСѓ СѓРґР°Р»РµРЅРёСЏ РІ Index.cshtml)
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var flight = await _context.Flights.FindAsync(id);
        if (flight != null)
        {
            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage("./Index");
    }
}
