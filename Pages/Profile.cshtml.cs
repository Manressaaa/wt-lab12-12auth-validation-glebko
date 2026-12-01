using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace wt_lab12_12auth_validation_glebko.Pages;

public class ProfileModel : PageModel
{
    public string? UserLogin { get; private set; }

    public IActionResult OnGet()
    {
        // Получаем логин из сессии
        UserLogin = HttpContext.Session.GetString("UserLogin");

        // Если сессии нет — на страницу входа
        if (UserLogin == null)
        {
            return RedirectToPage("/Login");
        }

        return Page();
    }

    public IActionResult OnPost()
    {
        // Выход: очищаем сессию
        HttpContext.Session.Clear();
        return RedirectToPage("/Login");
    }
}