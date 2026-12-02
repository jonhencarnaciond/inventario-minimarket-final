using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using MinimarketWeb.Data;
using MinimarketWeb.Models;

namespace MinimarketWeb.Pages.Productos
{
    public class EditModel : PageModel
    {
        private readonly ProductoRepository _repo;
        public EditModel(ProductoRepository repo) { _repo = repo; }

        [BindProperty(SupportsGet = true)] public int Id { get; set; }
        [BindProperty] public string? Codigo { get; set; }
        [BindProperty] public string? Nombre { get; set; }
        [BindProperty] public string? Categoria { get; set; }
        [BindProperty] public string? Precio { get; set; }
        [BindProperty] public string? Stock { get; set; }

        public List<string> Errores { get; set; } = new();

        public IActionResult OnGet()
        {
            var p = _repo.ObtenerPorId(Id);
            if (p == null) return RedirectToPage("Index");

            Codigo = p.Codigo;
            Nombre = p.Nombre;
            Categoria = p.Categoria;
            Precio = p.Precio.ToString("0.00", CultureInfo.InvariantCulture);
            Stock = p.Stock.ToString();
            return Page();
        }

        public IActionResult OnPost()
        {
            Errores = ProductoValidador.Validar(Codigo, Nombre, Categoria, Precio, Stock, out var producto);
            if (Errores.Count > 0) return Page();

            producto.Id = Id;
            try
            {
                _repo.Actualizar(producto);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Errores.Add("Ya existe otro producto con ese código.");
                return Page();
            }

            TempData["Mensaje"] = "Producto actualizado correctamente.";
            return RedirectToPage("Index");
        }
    }
}
