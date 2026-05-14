using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

public class LanguageController : Controller
{
    public IActionResult SetLanguage(string culture)
    {
        // Сохраняем выбор в Cookie, чтобы язык не сбрасывался при обновлении страницы
        Response.Cookies.Append("lang", culture);
        return Redirect(Request.Headers["Referer"].ToString());
    }
}