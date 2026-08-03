using FastCartBackendCore.Models;
using FastCartBackendCore.Services;

class Program
{
    static void Main(string[] args)
    {
        const int cantidadProductos = 15;

        AuditoriaService auditoria = new AuditoriaService();
        InventarioLista inventario = new InventarioLista(auditoria);

        GenerarCatalogo(inventario, cantidadProductos);

        Console.WriteLine("==========================================");
        Console.WriteLine(" FASTCART BACKEND CORE - FASE 3");
        Console.WriteLine("==========================================");
        Console.WriteLine($"Total de productos: {inventario.Contar()}");

        Console.WriteLine("\nCATÁLOGO EN LISTA ENLAZADA");
        Console.WriteLine("--------------------------");
        inventario.MostrarLista();

        Console.WriteLine();
        Console.WriteLine("BÚSQUEDA POR SKU");
        Console.WriteLine("----------------");

        try
        {
            Producto encontrado = inventario.BuscarPorSKU(1008);

            Console.WriteLine(
                $"Producto encontrado: {encontrado.Nombre} | " +
                $"Precio: ${encontrado.Precio:F2}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine();
        Console.WriteLine("BÚSQUEDA DE SKU INEXISTENTE");
        Console.WriteLine("--------------------------");

        try
        {
            Producto inexistente = inventario.BuscarPorSKU(9999);

            Console.WriteLine(
                $"Producto encontrado: {inexistente.Nombre}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"Error controlado: {ex.Message}");
        }

        Console.WriteLine();

        Console.WriteLine("ELIMINAR PRODUCTO");
        Console.WriteLine("-----------------");

        bool eliminado = inventario.EliminarPorSKU(1008);

        if (eliminado)
        {
            Console.WriteLine("Producto eliminado correctamente.");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }

        Console.WriteLine();
        Console.WriteLine("LISTA DESPUÉS DE ELIMINAR");
        Console.WriteLine("-------------------------");
        inventario.MostrarLista();

        Console.WriteLine("\n=== HISTORIAL DE AUDITORÍA ===");
        auditoria.MostrarHistorial();

        Console.WriteLine("\n=== HISTORIAL DE AUDITORÍA (INVERSO) ===");
        auditoria.MostrarHistorialInverso();

    }

    static void GenerarCatalogo(
        InventarioLista inventario,
        int cantidad)
    {
        Random random = new Random(2026);

        string[] nombresProductos =
        {
            "Laptop",
            "Monitor",
            "Teclado",
            "Mouse",
            "Impresora",
            "Disco SSD",
            "Memoria RAM",
            "Audífonos",
            "Webcam",
            "Router"
        };

        string[] nombresProveedores =
        {
            "Tecnología del Centro",
            "Periféricos MX",
            "Oficina Express",
            "Distribuidora Digital",
            "Soluciones FastCart"
        };

        for (int i = 0; i < cantidad; i++)
        {
            int indiceProducto =
                random.Next(nombresProductos.Length);

            int indiceProveedor =
                random.Next(nombresProveedores.Length);

            Producto producto = new Producto
            {
                SKU = 1001 + i,
                Nombre =
                    $"{nombresProductos[indiceProducto]} {i + 1}",
                Precio = Math.Round(
                    random.NextDouble() * (9999.99 - 10.00)
                    + 10.00,
                    2),
                Stock = random.Next(0, 501),

                DatosProveedor = new Proveedor
                {
                    IdProveedor = indiceProveedor + 1,
                    NombreCorporativo =
                        nombresProveedores[indiceProveedor]
                }
            };

            inventario.InsertarOrdenado(producto);
        }
    }

    static void MostrarPrimeros(Producto[] catalogo, int cantidad)
    {
        int limite = Math.Min(cantidad, catalogo.Length);

        for (int i = 0; i < limite; i++)
        {
            Producto producto = catalogo[i];

            Console.WriteLine(
                $"{producto.SKU} | " +
                $"{producto.Nombre,-18} | " +
                $"${producto.Precio,8:F2} | " +
                $"Stock: {producto.Stock,3} | " +
                $"{producto.DatosProveedor.NombreCorporativo}");
        }   

    }
}