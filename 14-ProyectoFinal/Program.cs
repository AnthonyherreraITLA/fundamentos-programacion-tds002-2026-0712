using System;
using System.Collections.Generic;
using System.IO;

// ============================================================================
// 14-PROYECTOFINAL: SISTEMA DE GESTIÓN DE INVENTARIO Y FACTURACIÓN (RD$)
// Asignatura: TDS-002 Fundamentos de Programación | Grupo 5
// ============================================================================

const string ArchivoDatos = "inventario.txt";
List<Producto> inventario = CargarInventario(ArchivoDatos);
int opcion = -1;

do
{
    Console.Clear();
    Console.WriteLine("=================================================================");
    Console.WriteLine("     SISTEMA INTEGRAL DE INVENTARIO Y FACTURACIÓN (RD$) — ITLA   ");
    Console.WriteLine("=================================================================");
    Console.WriteLine("  1. Consultar inventario completo y buscar productos");
    Console.WriteLine("  2. Registrar nuevo producto o reabastecer stock");
    Console.WriteLine("  3. Procesar venta y generar factura (con ITBIS y descuento)");
    Console.WriteLine("  4. Reporte estadístico y alertas de stock crítico");
    Console.WriteLine("  0. Guardar cambios y salir del sistema");
    Console.WriteLine("=================================================================");
    Console.Write("Seleccione una opción: ");

    if (!int.TryParse(Console.ReadLine() ?? "", out opcion))
    {
        opcion = -1;
    }

    Console.WriteLine();

    switch (opcion)
    {
        case 1:
            // PARTE 1 — Anthony Gabriel Peña Herrera (2026-0712)
            ConsultarYBuscarInventario(inventario);
            break;

        case 2:
            // PARTE 2 — Dayan Yeneve Reyes Sanchez (2026-1515)
            RegistrarOReabastecerProducto(inventario, ArchivoDatos);
            break;

        case 3:
            // PARTE 3 — Richard Eduardo Damaso Batista (2026-1539)
            ProcesarVentaYFacturar(inventario, ArchivoDatos);
            break;

        case 4:
            // PARTE 4 — Albert Adrian Peña Ponceano (2026-0769)
            MostrarReporteEstadistico(inventario);
            break;

        case 0:
            GuardarInventario(inventario, ArchivoDatos);
            Console.WriteLine("Datos guardados en 'inventario.txt'. Cerrando sistema...");
            break;

        default:
            Console.WriteLine("Opción no válida. Ingrese un número entre 0 y 4.");
            break;
    }

    if (opcion != 0)
    {
        Console.WriteLine("\nPresione cualquier tecla para volver al menú principal...");
        Console.ReadKey();
    }

} while (opcion != 0);


// ============================================================================
// PARTE 1: CONSULTA, BÚSQUEDA Y PERSISTENCIA DE ARCHIVOS (Anthony — 2026-0712)
// ============================================================================

static void ConsultarYBuscarInventario(List<Producto> inventario)
{
    Console.WriteLine("--- INVENTARIO ACTUAL DEL ALMACÉN ---");
    Console.WriteLine("1. Ver todos los productos");
    Console.WriteLine("2. Buscar producto por nombre o categoría");
    Console.Write("Elija una opción (1 o 2): ");

    if (!int.TryParse(Console.ReadLine() ?? "", out int subOpcion) || (subOpcion != 1 && subOpcion != 2))
    {
        Console.WriteLine("Selección inválida.");
        return;
    }

    string filtro = "";
    if (subOpcion == 2)
    {
        Console.Write("Escriba el texto a buscar: ");
        filtro = (Console.ReadLine() ?? "").Trim().ToLower();
    }

    Console.WriteLine();
    Console.WriteLine($"{"CÓDIGO",-8} | {"PRODUCTO",-24} | {"CATEGORÍA",-14} | {"PRECIO (RD$)",13} | {"STOCK",6} | {"ESTADO",-11}");
    Console.WriteLine(new string('-', 88));

    int encontrados = 0;

    foreach (Producto p in inventario)
    {
        bool coincide = string.IsNullOrEmpty(filtro)
            || p.Nombre.ToLower().Contains(filtro)
            || p.Categoria.ToLower().Contains(filtro)
            || p.Codigo.ToLower().Contains(filtro);

        if (coincide)
        {
            string estado = p.Stock == 0 ? "AGOTADO" : (p.Stock <= 3 ? "STOCK BAJO" : "DISPONIBLE");
            Console.WriteLine($"{p.Codigo,-8} | {p.Nombre,-24} | {p.Categoria,-14} | {p.Precio,13:N2} | {p.Stock,6} | {estado,-11}");
            encontrados++;
        }
    }

    Console.WriteLine(new string('-', 88));
    Console.WriteLine($"Total de registros mostrados: {encontrados}");
}

static List<Producto> CargarInventario(string ruta)
{
    List<Producto> lista = new List<Producto>();

    if (File.Exists(ruta))
    {
        string[] lineas = File.ReadAllLines(ruta);
        foreach (string linea in lineas)
        {
            string[] partes = linea.Split('|');
            if (partes.Length == 5
                && double.TryParse(partes[3], out double precio)
                && int.TryParse(partes[4], out int stock))
            {
                lista.Add(new Producto(partes[0], partes[1], partes[2], precio, stock));
            }
        }
    }

    if (lista.Count == 0)
    {
        lista.Add(new Producto("P-101", "Teclado Mecánico RGB", "Periféricos", 3250.00, 12));
        lista.Add(new Producto("P-102", "Mouse Óptico Gamer", "Periféricos", 1450.00, 18));
        lista.Add(new Producto("P-103", "Monitor LED 24 Pulg.", "Pantallas", 9800.00, 3));
        lista.Add(new Producto("P-104", "Memoria USB 64GB", "Almacenamiento", 650.00, 25));
        lista.Add(new Producto("P-105", "Router Wi-Fi Dual Band", "Redes", 2850.00, 2));
        GuardarInventario(lista, ruta);
    }

    return lista;
}

static void GuardarInventario(List<Producto> inventario, string ruta)
{
    List<string> lineas = new List<string>();
    foreach (Producto p in inventario)
    {
        lineas.Add($"{p.Codigo}|{p.Nombre}|{p.Categoria}|{p.Precio}|{p.Stock}");
    }
    File.WriteAllLines(ruta, lineas);
}


// ============================================================================
// PARTE 2: REGISTRO Y REABASTECIMIENTO DE STOCK (Dayan — 2026-1515)
// ============================================================================

static void RegistrarOReabastecerProducto(List<Producto> inventario, string ruta)
{
    Console.WriteLine("--- REGISTRO O REABASTECIMIENTO DE PRODUCTO ---");
    Console.Write("Ingrese el código del producto (ej. P-106 o existente): ");
    string codigo = (Console.ReadLine() ?? "").Trim().ToUpper();

    if (string.IsNullOrWhiteSpace(codigo))
    {
        Console.WriteLine("Error: El código no puede estar vacío.");
        return;
    }

    Producto? existente = BuscarPorCodigo(inventario, codigo);

    if (existente != null)
    {
        Console.WriteLine($"Producto encontrado: {existente.Nombre} (Stock actual: {existente.Stock})");
        Console.Write("¿Cuántas unidades nuevas desea sumar al stock?: ");
        if (int.TryParse(Console.ReadLine() ?? "", out int unidadesSumar) && unidadesSumar > 0)
        {
            existente.Stock += unidadesSumar;
            GuardarInventario(inventario, ruta);
            Console.WriteLine($"Stock actualizado correctamente. Nuevo stock de {existente.Nombre}: {existente.Stock} unidades.");
        }
        else
        {
            Console.WriteLine("Error: Debe ingresar una cantidad entera mayor a cero.");
        }
        return;
    }

    Console.Write("Nombre del nuevo producto: ");
    string nombre = (Console.ReadLine() ?? "").Trim();

    Console.Write("Categoría (ej. Redes, Audio, Cables): ");
    string categoria = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(categoria))
    {
        Console.WriteLine("Error: El nombre y la categoría son obligatorios.");
        return;
    }

    Console.Write("Precio unitario en RD$: ");
    if (!double.TryParse(Console.ReadLine() ?? "", out double precio) || precio <= 0)
    {
        Console.WriteLine("Error: El precio debe ser un número mayor a cero.");
        return;
    }

    Console.Write("Cantidad inicial en inventario: ");
    if (!int.TryParse(Console.ReadLine() ?? "", out int stockInicial) || stockInicial < 0)
    {
        Console.WriteLine("Error: El stock inicial debe ser 0 o mayor.");
        return;
    }

    inventario.Add(new Producto(codigo, nombre, categoria, precio, stockInicial));
    GuardarInventario(inventario, ruta);
    Console.WriteLine($"Producto '{nombre}' ({codigo}) registrado y guardado exitosamente.");
}

static Producto? BuscarPorCodigo(List<Producto> inventario, string codigo)
{
    for (int i = 0; i < inventario.Count; i++)
    {
        if (inventario[i].Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase))
        {
            return inventario[i];
        }
    }
    return null;
}


// ============================================================================
// PARTE 3: PROCESAMIENTO DE VENTAS Y FACTURACIÓN (Richard — 2026-1539)
// ============================================================================

static void ProcesarVentaYFacturar(List<Producto> inventario, string ruta)
{
    Console.WriteLine("--- PUNTO DE VENTA Y FACTURACIÓN (RD$) ---");
    Console.Write("Ingrese el código del producto a vender (ej. P-101): ");
    string codigo = (Console.ReadLine() ?? "").Trim().ToUpper();

    Producto? producto = BuscarPorCodigo(inventario, codigo);
    if (producto == null)
    {
        Console.WriteLine("Error: No existe ningún producto con ese código.");
        return;
    }

    Console.WriteLine($"Producto: {producto.Nombre} | Precio: RD$ {producto.Precio:N2} | Disponibles: {producto.Stock}");
    Console.Write("Cantidad de unidades a comprar: ");

    if (!int.TryParse(Console.ReadLine() ?? "", out int cantidad) || cantidad <= 0)
    {
        Console.WriteLine("Error: La cantidad debe ser un número mayor a cero.");
        return;
    }

    if (cantidad > producto.Stock)
    {
        Console.WriteLine($"Venta rechazada: Stock insuficiente (solo quedan {producto.Stock} unidades).");
        return;
    }

    double subtotal = producto.Precio * cantidad;
    bool aplicaDescuento = (cantidad >= 5);
    double descuento = aplicaDescuento ? subtotal * 0.10 : 0.0;
    double totalPagar = CalcularTotalConItbis(subtotal, descuento);
    double itbis = (subtotal - descuento) * 0.18;

    producto.Stock -= cantidad;
    GuardarInventario(inventario, ruta);

    Console.WriteLine("\n================ FACTURA DE VENTA ================");
    Console.WriteLine($"Artículo   : {producto.Nombre} ({producto.Codigo})");
    Console.WriteLine($"Cantidad   : {cantidad} x RD$ {producto.Precio:N2}");
    Console.WriteLine($"Subtotal   : RD$ {subtotal:N2}");
    Console.WriteLine($"Descuento  : RD$ {descuento:N2} {(aplicaDescuento ? "(10% por volumen)" : "(N/A)")}");
    Console.WriteLine($"ITBIS (18%): RD$ {itbis:N2}");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"TOTAL NETO : RD$ {totalPagar:N2}");
    Console.WriteLine("==================================================");
}

static double CalcularTotalConItbis(double subtotal, double descuento)
{
    double baseImponible = subtotal - descuento;
    double itbis = baseImponible * 0.18;
    return baseImponible + itbis;
}


// ============================================================================
// PARTE 4: REPORTE ESTADÍSTICO Y ALERTAS DE STOCK (Albert — 2026-0769)
// Método de reporte estadístico y alerta  de stock...
// ============================================================================

static void MostrarReporteEstadistico(List<Producto> inventario)
{
    Console.WriteLine("--- REPORTE GENERAL DEL INVENTARIO ---");

    if (inventario.Count == 0)
    {
        Console.WriteLine("No hay productos registrados en el sistema.");
        return;
    }

    double valorTotalInventario = 0;
    int totalUnidades = 0;
    Producto masCaro = inventario[0];
    Producto masBarato = inventario[0];

    for (int i = 0; i < inventario.Count; i++)
    {
        Producto actual = inventario[i];
        valorTotalInventario += actual.Precio * actual.Stock;
        totalUnidades += actual.Stock;

        if (actual.Precio > masCaro.Precio)
        {
            masCaro = actual;
        }

        if (actual.Precio < masBarato.Precio)
        {
            masBarato = actual;
        }
    }

    Console.WriteLine($"Productos distintos registrados : {inventario.Count}");
    Console.WriteLine($"Total de unidades en almacén    : {totalUnidades} unidades");
    Console.WriteLine($"Valor total del inventario      : RD$ {valorTotalInventario:N2}");
    Console.WriteLine($"Artículo de mayor valor         : {masCaro.Nombre} (RD$ {masCaro.Precio:N2})");
    Console.WriteLine($"Artículo de menor valor         : {masBarato.Nombre} (RD$ {masBarato.Precio:N2})");

    Console.WriteLine("\n--- ALERTAS DE REABASTECIMIENTO (STOCK <= 3) ---");
    int alertas = 0;
    foreach (Producto p in inventario)
    {
        if (p.Stock <= 3)
        {
            Console.WriteLine($"[!] {p.Codigo} - {p.Nombre}: quedan {p.Stock} unidad(es).");
            alertas++;
        }
    }

    if (alertas == 0)
    {
        Console.WriteLine("Todos los productos cuentan con niveles óptimos de inventario.");
    }
}


// ============================================================================
// CLASE DE MODELO DE DATOS
// ============================================================================

class Producto
{
    public string Codigo { get; set; }
    public string Nombre { get; set; }
    public string Categoria { get; set; }
    public double Precio { get; set; }
    public int Stock { get; set; }

    public Producto(string codigo, string nombre, string categoria, double precio, int stock)
    {
        Codigo = codigo;
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Stock = stock;
    }
}
