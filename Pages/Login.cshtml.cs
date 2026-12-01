using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using wt_lab12_12auth_validation_glebko.Data;

namespace wt_lab12_12auth_validation_glebko.Pages;

public class LoginModel : PageModel
{
    private readonly AppDbContext _context;

    public LoginModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    [Required(ErrorMessage = "Р’РІРµРґРёС‚Рµ Р»РѕРіРёРЅ")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Р›РѕРіРёРЅ РґРѕР»Р¶РµРЅ СЃРѕРґРµСЂР¶Р°С‚СЊ РѕС‚ 3 РґРѕ 50 СЃРёРјРІРѕР»РѕРІ")]
    public string Login { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Р’РІРµРґРёС‚Рµ РїР°СЂРѕР»СЊ")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "РџР°СЂРѕР»СЊ РґРѕР»Р¶РµРЅ СЃРѕРґРµСЂР¶Р°С‚СЊ РЅРµ РјРµРЅРµРµ 4 СЃРёРјРІРѕР»РѕРІ")]
    public string Password { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        // 1. РЎРµСЂРІРµСЂРЅР°СЏ РІР°Р»РёРґР°С†РёСЏ (РїСЂРѕРІРµСЂРєР° ModelState)
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // 2. РћР±СЂР°С‰РµРЅРёРµ Рє Р±Р°Р·Рµ РґР°РЅРЅС‹С…
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Login == Login && x.Password == Password);

        if (user == null)
        {
            ModelState.AddModelError("", "РќРµРІРµСЂРЅС‹Р№ Р»РѕРіРёРЅ РёР»Рё РїР°СЂРѕР»СЊ.");
            return Page();
        }

        // 3. РЎРѕС…СЂР°РЅРµРЅРёРµ РІ Session Рё СЂРµРґРёСЂРµРєС‚
        HttpContext.Session.SetString("UserLogin", user.Login);
        return RedirectToPage("/Profile");
    }
}