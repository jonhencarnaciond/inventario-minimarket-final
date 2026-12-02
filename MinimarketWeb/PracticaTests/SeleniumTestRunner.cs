using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.ExceptionServices;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using PracticaTests.Reporting;

namespace PracticaTests
{
    public class SeleniumTestRunner
    {
        public const string BaseUrl = "http://localhost:5080";
        public const string Usuario = "admin";
        public const string Clave = "Admin123";

        private readonly string _carpetaSalida;
        private readonly string _carpetaCapturas;
        private readonly List<ScenarioResult> _resultados = new();

        public IWebDriver Driver { get; }

        public SeleniumTestRunner()
        {
            string raiz = BuscarCarpetaProyecto();
            _carpetaSalida = Path.Combine(raiz, "TestResults", $"Ejecucion_{DateTime.Now:yyyyMMdd_HHmmss}");
            _carpetaCapturas = Path.Combine(_carpetaSalida, "capturas");
            Directory.CreateDirectory(_carpetaCapturas);

            var opciones = new ChromeOptions();
            opciones.AddArgument("--start-maximized");
            Driver = new ChromeDriver(opciones);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        }

        // Ejecuta un escenario: lo corre, toma la captura y guarda el resultado
        public void Ejecutar(string historia, string escenario, Action prueba)
        {
            var inicio = DateTime.Now;
            var resultado = new ScenarioResult { UserStory = historia, Scenario = escenario, Time = inicio };
            Exception? error = null;

            try
            {
                prueba();
                resultado.Passed = true;
                resultado.Message = "Prueba exitosa.";
            }
            catch (Exception ex)
            {
                error = ex;
                resultado.Passed = false;
                resultado.Message = ex.Message;
            }

            resultado.Screenshot = TomarCaptura(historia, escenario, resultado.Passed);
            resultado.DurationSeconds = (DateTime.Now - inicio).TotalSeconds;
            _resultados.Add(resultado);

            // Se vuelve a lanzar el error para que NUnit marque la prueba como fallida
            if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
        }

        public string Finalizar()
        {
            string reporte = HtmlReportWriter.Escribir(_resultados, _carpetaSalida);
            Driver.Quit();
            return reporte;
        }

        private string TomarCaptura(string historia, string escenario, bool paso)
        {
            try
            {
                string nombre = $"{Limpiar(historia)}_{Limpiar(escenario)}_{(paso ? "OK" : "FALLO")}.png";
                string ruta = Path.Combine(_carpetaCapturas, nombre);
                var captura = ((ITakesScreenshot)Driver).GetScreenshot();
                File.WriteAllBytes(ruta, captura.AsByteArray);
                return "capturas/" + nombre;
            }
            catch
            {
                return "";
            }
        }

        private static string Limpiar(string texto) =>
            new string(texto.Where(char.IsLetterOrDigit).ToArray());

        // Sube desde la carpeta bin hasta encontrar la carpeta del proyecto de pruebas
        private static string BuscarCarpetaProyecto()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "PracticaTests.csproj")))
                dir = dir.Parent;
            return dir?.FullName ?? AppContext.BaseDirectory;
        }
    }
}
