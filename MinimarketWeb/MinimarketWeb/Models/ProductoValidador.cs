using System.Globalization;

namespace MinimarketWeb.Models
{
    public static class ProductoValidador
    {
        public static List<string> Validar(string? codigo, string? nombre, string? categoria,
            string? precioTxt, string? stockTxt, out Producto producto)
        {
            var errores = new List<string>();
            codigo = codigo?.Trim() ?? "";
            nombre = nombre?.Trim() ?? "";
            categoria = categoria?.Trim() ?? "";

            if (codigo.Length == 0) errores.Add("El código es obligatorio.");
            else if (codigo.Length > 20) errores.Add("El código no puede superar 20 caracteres.");

            if (nombre.Length == 0) errores.Add("El nombre es obligatorio.");
            else if (nombre.Length > 50) errores.Add("El nombre no puede superar 50 caracteres.");

            if (categoria.Length > 50) errores.Add("La categoría no puede superar 50 caracteres.");

            decimal precio = 0;
            if (!decimal.TryParse((precioTxt ?? "").Trim().Replace(',', '.'),
                    NumberStyles.Number, CultureInfo.InvariantCulture, out precio))
                errores.Add("El precio debe ser un número.");
            else if (precio < 0.01m || precio > 1000000m)
                errores.Add("El precio debe estar entre 0.01 y 1,000,000.");

            int stock = 0;
            if (!int.TryParse((stockTxt ?? "").Trim(), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out stock))
                errores.Add("El stock debe ser un número entero.");
            else if (stock < 0 || stock > 100000)
                errores.Add("El stock debe estar entre 0 y 100,000.");

            producto = new Producto
            {
                Codigo = codigo,
                Nombre = nombre,
                Categoria = categoria,
                Precio = precio,
                Stock = stock
            };
            return errores;
        }
    }
}
