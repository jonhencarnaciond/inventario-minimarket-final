using System.Diagnostics;
using OpenQA.Selenium;

namespace PracticaTests
{
    [TestFixture]
    [NonParallelizable]
    public class PruebasMinimarket
    {
        private const string HU1 = "HU-01 - Iniciar sesión";
        private const string HU2 = "HU-02 - Registrar producto";
        private const string HU3 = "HU-03 - Consultar listado de productos";
        private const string HU4 = "HU-04 - Actualizar producto";
        private const string HU5 = "HU-05 - Eliminar producto";

        private SeleniumTestRunner _runner = null!;
        private IWebDriver Driver => _runner.Driver;

        [OneTimeSetUp]
        public void Inicio() => _runner = new SeleniumTestRunner();

        [OneTimeTearDown]
        public void Fin()
        {
            string reporte = _runner.Finalizar();
            TestContext.Progress.WriteLine("Reporte generado en: " + reporte);
        }

        // ---------- HU-01: Inicio de sesión ----------

        [Test, Order(1)]
        public void LoginValido() => Escenario(HU1, "Camino feliz - Login válido", () =>
        {
            IniciarSesion(SeleniumTestRunner.Usuario, SeleniumTestRunner.Clave);
            Assert.That(Esperar("#tablaProductos").Displayed, Is.True);
            Assert.That(Driver.Url, Does.Contain("/Productos"));
        });

        [Test, Order(2)]
        public void LoginCredencialesIncorrectas() => Escenario(HU1, "Negativa - Credenciales incorrectas", () =>
        {
            IniciarSesion(SeleniumTestRunner.Usuario, "incorrecta");
            Assert.That(Esperar("#mensaje").Text, Does.Contain("incorrectos"));
            Assert.That(Driver.Url, Does.Contain("/Login"));
        });

        [Test, Order(3)]
        public void LoginLimites() => Escenario(HU1, "Límites - Campos vacíos y clave muy larga", () =>
        {
            IniciarSesion("", "");
            Assert.That(Esperar("#mensaje").Text, Does.Contain("Debe ingresar"));

            IniciarSesion(SeleniumTestRunner.Usuario, new string('x', 200));
            Assert.That(Esperar("#mensaje").Text, Does.Contain("incorrectos"));
        });

        // ---------- HU-02: Registrar producto ----------

        [Test, Order(4)]
        public void CrearProductoValido() => Escenario(HU2, "Camino feliz - Crear producto", () =>
        {
            Entrar();
            string codigo = NuevoCodigo();
            CrearProducto(codigo);
            Assert.That(Esperar("#mensaje").Text, Does.Contain("guardado"));
            Assert.That(VerFila(codigo).Text, Does.Contain("Leche"));
        });

        [Test, Order(5)]
        public void CrearCodigoDuplicado() => Escenario(HU2, "Negativa - Código duplicado", () =>
        {
            Entrar();
            string codigo = NuevoCodigo();
            CrearProducto(codigo);
            Esperar(Fila(codigo));

            CrearProducto(codigo);
            Assert.That(Esperar("#errores").Text, Does.Contain("Ya existe un producto"));
        });

        [Test, Order(6)]
        public void CrearValoresEnElLimite() => Escenario(HU2, "Límites - Valores máximos permitidos", () =>
        {
            Entrar();
            string codigo = NuevoCodigo().PadRight(20, 'X');
            string nombre = new string('N', 50);
            CrearProducto(codigo, nombre, "1000000", "100000");
            Assert.That(VerFila(codigo).Text, Does.Contain(nombre));
        });

        [Test, Order(7)]
        public void CrearValoresFueraDelLimite() => Escenario(HU2, "Límites - Valores fuera de rango", () =>
        {
            Entrar();

            CrearProducto(NuevoCodigo().PadRight(21, 'X'));
            Assert.That(Esperar("#errores").Text, Does.Contain("20 caracteres"));

            CrearProducto(NuevoCodigo(), nombre: new string('N', 51));
            Assert.That(Esperar("#errores").Text, Does.Contain("50 caracteres"));

            CrearProducto(NuevoCodigo(), precio: "0");
            Assert.That(Esperar("#errores").Text, Does.Contain("El precio debe estar"));

            CrearProducto(NuevoCodigo(), stock: "100001");
            Assert.That(Esperar("#errores").Text, Does.Contain("El stock debe estar"));

            CrearProducto(NuevoCodigo(), stock: "-1");
            Assert.That(Esperar("#errores").Text, Does.Contain("El stock debe estar"));
        });

        // ---------- HU-03: Consultar productos ----------

        [Test, Order(8)]
        public void ListadoMuestraProducto() => Escenario(HU3, "Camino feliz - Producto visible en el listado", () =>
        {
            Entrar();
            string codigo = NuevoCodigo();
            CrearProducto(codigo, nombre: "Arroz", stock: "25");
            Assert.That(VerFila(codigo).Text, Does.Contain("Arroz").And.Contain("25"));
        });

        [Test, Order(9)]
        public void ListadoSinSesion() => Escenario(HU3, "Negativa - Listado sin iniciar sesión", () =>
        {
            Ir("/Productos");
            Assert.That(Esperar("#btnLogin").Displayed, Is.True);
            Assert.That(Driver.Url, Does.Contain("/Login"));
        });

        [Test, Order(10)]
        public void ListadoValoresMinimos() => Escenario(HU3, "Límites - Producto con valores mínimos", () =>
        {
            Entrar();
            string codigo = NuevoCodigo();
            CrearProducto(codigo, nombre: "A", precio: "0.01", stock: "0");
            Assert.That(VerFila(codigo).Text, Does.Contain("A"));
        });

        // ---------- HU-04: Actualizar producto ----------

        [Test, Order(11)]
        public void EditarProductoValido() => Escenario(HU4, "Camino feliz - Editar producto", () =>
        {
            string codigo = CrearYAbrirEdicion();
            Escribir("nombre", "Leche descremada");
            Clic("#btnActualizar");
            Assert.That(Esperar("#mensaje").Text, Does.Contain("actualizado"));
            Assert.That(VerFila(codigo).Text, Does.Contain("Leche descremada"));
        });

        [Test, Order(12)]
        public void EditarNombreVacio() => Escenario(HU4, "Negativa - Nombre vacío", () =>
        {
            CrearYAbrirEdicion();
            Escribir("nombre", "");
            Clic("#btnActualizar");
            Assert.That(Esperar("#errores").Text, Does.Contain("El nombre es obligatorio"));
        });

        [Test, Order(13)]
        public void EditarNombreSobreElLimite() => Escenario(HU4, "Límites - Nombre de 51 caracteres", () =>
        {
            CrearYAbrirEdicion();
            Escribir("nombre", new string('N', 51));
            Clic("#btnActualizar");
            Assert.That(Esperar("#errores").Text, Does.Contain("50 caracteres"));
        });

        // ---------- HU-05: Eliminar producto ----------

        [Test, Order(14)]
        public void ConfirmarEliminacion() => Escenario(HU5, "Camino feliz - Confirmar eliminación", () =>
        {
            string codigo = CrearParaEliminar();
            Clic(Fila(codigo) + " .btn-eliminar");
            Driver.SwitchTo().Alert().Accept();
            Assert.That(Esperar("#mensaje").Text, Does.Contain("eliminado"));
            Assert.That(Driver.FindElements(By.CssSelector(Fila(codigo))), Is.Empty);
        });

        [Test, Order(15)]
        public void CancelarEliminacion() => Escenario(HU5, "Negativa - Cancelar eliminación", () =>
        {
            string codigo = CrearParaEliminar();
            Clic(Fila(codigo) + " .btn-eliminar");
            Driver.SwitchTo().Alert().Dismiss();
            Assert.That(VerFila(codigo).Displayed, Is.True);
        });

        [Test, Order(16)]
        public void EliminarProductoEnElLimite() => Escenario(HU5, "Límites - Eliminar producto con valores máximos", () =>
        {
            string codigo = CrearParaEliminar("1000000", "100000");
            Clic(Fila(codigo) + " .btn-eliminar");
            Driver.SwitchTo().Alert().Accept();
            Assert.That(Esperar("#mensaje").Text, Does.Contain("eliminado"));
            Assert.That(Driver.FindElements(By.CssSelector(Fila(codigo))), Is.Empty);
        });

        // ---------- Métodos de apoyo ----------

        // Cada escenario empieza sin sesión iniciada
        private void Escenario(string historia, string nombre, Action pasos) =>
            _runner.Ejecutar(historia, nombre, () =>
            {
                Ir("/");
                Driver.Manage().Cookies.DeleteAllCookies();
                pasos();
                Thread.Sleep(1000); // pausa para que se aprecie en el video
            });

        private void Ir(string ruta) =>
            Driver.Navigate().GoToUrl(SeleniumTestRunner.BaseUrl + ruta);

        // Espera explícita: busca el elemento hasta por 10 segundos
        private IWebElement Esperar(string css)
        {
            var reloj = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    return Driver.FindElement(By.CssSelector(css));
                }
                catch (NoSuchElementException) when (reloj.Elapsed.TotalSeconds < 10)
                {
                    Thread.Sleep(200);
                }
            }
        }

        private void Clic(string css)
        {
            var elemento = Esperar(css);
            Desplazar(elemento);
            elemento.Click();
        }

        // Centra el elemento en la pantalla para que salga en la captura
        private void Desplazar(IWebElement elemento) =>
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                "arguments[0].scrollIntoView({block:'center', behavior:'instant'});", elemento);

        private void Escribir(string id, string texto)
        {
            var campo = Esperar("#" + id);
            campo.Clear();
            campo.SendKeys(texto);
        }

        private void IniciarSesion(string usuario, string clave)
        {
            Ir("/Login");
            Escribir("usuario", usuario);
            Escribir("clave", clave);
            Clic("#btnLogin");
        }

        private void Entrar()
        {
            IniciarSesion(SeleniumTestRunner.Usuario, SeleniumTestRunner.Clave);
            Esperar("#tablaProductos");
        }

        private static string NuevoCodigo() => "T" + Guid.NewGuid().ToString("N")[..8];

        private static string Fila(string codigo) => $"tr[data-codigo='{codigo}']";

        private IWebElement VerFila(string codigo)
        {
            var fila = Esperar(Fila(codigo));
            Desplazar(fila);
            return fila;
        }

        private void CrearProducto(string codigo, string nombre = "Leche",
            string precio = "75.50", string stock = "10")
        {
            Ir("/Productos/Create");
            Escribir("codigo", codigo);
            Escribir("nombre", nombre);
            Escribir("categoria", "Pruebas");
            Escribir("precio", precio);
            Escribir("stock", stock);
            Clic("#btnGuardar");
        }

        private string CrearYAbrirEdicion()
        {
            Entrar();
            string codigo = NuevoCodigo();
            CrearProducto(codigo);
            Clic(Fila(codigo) + " .btn-editar");
            Esperar("#btnActualizar");
            return codigo;
        }

        private string CrearParaEliminar(string precio = "75.50", string stock = "10")
        {
            Entrar();
            string codigo = NuevoCodigo();
            CrearProducto(codigo, precio: precio, stock: stock);
            Esperar(Fila(codigo));
            return codigo;
        }
    }
}