using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MinimarketWeb.Data;
using MinimarketWeb.Models;

namespace MinimarketWeb.Pages.Productos
{
    public class IndexModel : PageModel
    {
        private readonly ProductoRepository _repo;
        public IndexModel(ProductoRepository repo) { _repo = repo; }

        public List<Producto> Productos { get; set; } = new();

        [TempData] public string? Mensaje { get; set; }

        public void OnGet()
        {
            Productos = _repo.ObtenerTodos();
        }

        public IActionResult OnPostEliminar(int id)
        {
            _repo.Eliminar(id);
            Mensaje = "Producto eliminado correctamente.";
            return RedirectToPage();
        }
    }
}