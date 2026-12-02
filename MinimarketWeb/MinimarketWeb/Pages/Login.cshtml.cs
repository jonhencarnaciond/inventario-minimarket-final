using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MinimarketWeb.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty] public string? Usuario { get; set; }
        [BindProperty] public string? Clave { get; set; }
        public string Mensaje { get; set; } = "";

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrWhiteSpace(Clave))
            {
                Mensaje = "Debe ingresar usuario y contraseña";
                return Page();
            }

            if (Usuario == "admin" && Clave == "Admin123")
            {
                var identidad = new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.Name, Usuario) }, "Cookies");
                await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identidad));
                return RedirectToPage("/Productos/Index");
            }

            Mensaje = "Usuario o contraseña incorrectos";
            return Page();
        }
    }
}