using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using MinimarketWeb.Data;
using MinimarketWeb.Models;

namespace MinimarketWeb.Pages.Productos
{
    public class CreateModel : PageModel
    {
        private readonly ProductoRepository _repo;
        public CreateModel(ProductoRepository repo) { _repo = repo; }

        [BindProperty] public string? Codigo { get; set; }
        [BindProperty] public string? Nombre { get; set; }
        [BindProperty] public string? Categoria { get; set; }
        [BindProperty] public string? Precio { get; set; }
        [BindProperty] public string? Stock { get; set; } = "0";

        public List<string> Errores { get; set; } = new();

        public void OnGet() { }

        public IActionResult OnPost()
        {
            Errores = ProductoValidador.Validar(Codigo, Nombre, Categoria, Precio, Stock, out var producto);
            if (Errores.Count > 0) return Page();

            try
            {
                _repo.Insertar(producto);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Errores.Add("Ya existe un producto con ese código.");
                return Page();
            }

            TempData["Mensaje"] = "Producto guardado correctamente.";
            return RedirectToPage("Index");
        }
    }
}
