using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace wt_lab12_12auth_validation_glebko.Pages;

public class ProfileModel : PageModel
{
    public string? UserLogin { get; private set; }

    public IActionResult OnGet()
    {
        // РџРѕР»СѓС‡Р°РµРј Р»РѕРіРёРЅ РёР· СЃРµСЃСЃРёРё
        UserLogin = HttpContext.Session.GetString("UserLogin");

        // Р•СЃР»Рё СЃРµСЃСЃРёРё РЅРµС‚ вЂ” РЅР° СЃС‚СЂР°РЅРёС†Сѓ РІС…РѕРґР°
        if (UserLogin == null)
        {
            return RedirectToPage("/Login");
        }

        return Page();
    }

    public IActionResult OnPost()
    {
        // Р’С‹С…РѕРґ: РѕС‡РёС‰Р°РµРј СЃРµСЃСЃРёСЋ
        HttpContext.Session.Clear();
        return RedirectToPage("/Login");
    }
}