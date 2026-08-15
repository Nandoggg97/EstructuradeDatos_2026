using FastCartBackendCore.Models;
using FastCartBackendCore.Services;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--benchmark")
        {
            BenchmarkService.EjecutarBenchmarkShellSort();
            return;
        }
        
        const int cantidadProductos = 15;

        AuditoriaService auditoria = new AuditoriaService();
        InventarioLista inventario = new InventarioLista(auditoria);
        ColaDespacho colaDespacho =
            new ColaDespacho();
        PilaDevoluciones pilaDevoluciones =
            new PilaDevoluciones();

        GenerarCatalogo(inventario, cantidadProductos);

        Console.Title = "Motor de Despacho Logístico v4.0";

        bool ejecutando = true;

        while (ejecutando)
        {
            Console.Clear();

            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║   MOTOR DE DESPACHO LOGÍSTICO v4.0        ║");
            Console.WriteLine("╠════════════════════════════════════════════╣");
            Console.WriteLine("║ FASE 1 — NODOS Y ESTRUCTURAS              ║");
            Console.WriteLine("║ [1] Crear nodo de prueba                   ║");
            Console.WriteLine("╠════════════════════════════════════════════╣");
            Console.WriteLine("║ FASE 2 — LISTA DINÁMICA (CATÁLOGO)        ║");
            Console.WriteLine("║ [2] Agregar producto al catálogo          ║");
            Console.WriteLine("║ [3] Buscar producto por SKU               ║");
            Console.WriteLine("║ [4] Eliminar producto del catálogo        ║");
            Console.WriteLine("║ [5] Mostrar catálogo completo             ║");
            Console.WriteLine("╠════════════════════════════════════════════╣");
            Console.WriteLine("║ FASE 3 — BITÁCORA DE OPERACIONES          ║");
            Console.WriteLine("║ [6] Ver historial de bitácora             ║");
            Console.WriteLine("║ [7] Ver historial inverso                 ║");
            Console.WriteLine("╠════════════════════════════════════════════╣");
            Console.WriteLine("║ FASE 4 — COLA Y PILA DINÁMICAS            ║");
            Console.WriteLine("║ [8] Encolar nuevo pedido                  ║");
            Console.WriteLine("║ [9] Despachar pedido (FIFO)               ║");
            Console.WriteLine("║ [10] Registrar devolución (LIFO)          ║");
            Console.WriteLine("║ [11] Procesar devolución del Top          ║");
            Console.WriteLine("║ [12] Ver estado de cola y pila            ║");
            Console.WriteLine("╠════════════════════════════════════════════╣");
            Console.WriteLine("║ [0] Salir del sistema                     ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");

            Console.Write("\nSeleccione una opción: ");
            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                Console.WriteLine();
                Console.WriteLine("CREAR NODO DE PRUEBA");
                Console.WriteLine("--------------------");

                Producto productoPrueba = new Producto
                {
                    SKU = 9001,
                    Nombre = "Producto de prueba",
                    Precio = 100.00,
                    Stock = 10,
                    DatosProveedor = new Proveedor
                    {
                        IdProveedor = 99,
                        NombreCorporativo = "Proveedor de prueba"
                    }
                };

                NodoProducto nodoPrueba =
                    new NodoProducto(productoPrueba);

                Console.WriteLine(
                    $"Nodo creado | SKU: {nodoPrueba.Data.SKU} | " +
                    $"Producto: {nodoPrueba.Data.Nombre} | " +
                    $"Siguiente: " +
                    $"{(nodoPrueba.Siguiente == null ? "null" : "asignado")}"
                );

                Console.WriteLine();
                Console.WriteLine(
                    "Presione una tecla para continuar..."
                );
                Console.ReadKey();
                break;

                case "2":
                Console.WriteLine();
                Console.WriteLine("AGREGAR PRODUCTO AL CATÁLOGO");
                Console.WriteLine("----------------------------");

                Console.Write("Ingrese el SKU: ");
                bool skuProductoValido =
                    int.TryParse(
                        Console.ReadLine(),
                        out int skuProducto
                    );

                Console.Write("Ingrese el nombre del producto: ");
                string? nombreProducto =
                    Console.ReadLine();

                Console.Write("Ingrese el precio: ");
                bool precioValido =
                    double.TryParse(
                        Console.ReadLine(),
                        out double precioProducto
                    );

                Console.Write("Ingrese el stock: ");
                bool stockValido =
                    int.TryParse(
                        Console.ReadLine(),
                        out int stockProducto
                    );

                Console.Write("Ingrese el ID del proveedor: ");
                bool proveedorIdValido =
                    int.TryParse(
                        Console.ReadLine(),
                        out int idProveedor
                    );

                Console.Write("Ingrese el nombre del proveedor: ");
                string? nombreProveedor =
                    Console.ReadLine();

                if (!skuProductoValido ||
                    !precioValido ||
                    !stockValido ||
                    !proveedorIdValido ||
                    precioProducto < 0 ||
                    stockProducto < 0 ||
                    string.IsNullOrWhiteSpace(nombreProducto) ||
                    string.IsNullOrWhiteSpace(nombreProveedor))
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Los datos del producto no son válidos."
                    );
                }
                else
                {
                    Producto nuevoProducto = new Producto
                    {
                        SKU = skuProducto,
                        Nombre = nombreProducto,
                        Precio = precioProducto,
                        Stock = stockProducto,
                        DatosProveedor = new Proveedor
                        {
                            IdProveedor = idProveedor,
                            NombreCorporativo = nombreProveedor
                        }
                    };

                    inventario.InsertarOrdenado(
                        nuevoProducto
                    );

                    Console.WriteLine();
                    Console.WriteLine(
                        "Producto agregado correctamente."
                    );
                }

                Console.WriteLine();
                Console.WriteLine(
                    "Presione una tecla para continuar..."
                );
                Console.ReadKey();
                break;
                
                case "3":
                Console.WriteLine();
                Console.Write("Ingrese el SKU del producto: ");

                if (int.TryParse(Console.ReadLine(), out int skuBuscar))
                {
                    try
                    {
                        Producto encontrado =
                            inventario.BuscarPorSKU(skuBuscar);

                        Console.WriteLine();
                        Console.WriteLine("Producto encontrado:");
                        Console.WriteLine(
                            $"SKU: {encontrado.SKU}");
                        Console.WriteLine(
                            $"Nombre: {encontrado.Nombre}");
                        Console.WriteLine(
                            $"Precio: ${encontrado.Precio:F2}");
                        Console.WriteLine(
                            $"Stock: {encontrado.Stock}");
                        Console.WriteLine(
                            $"Proveedor: {encontrado.DatosProveedor.NombreCorporativo}");
                    }
                    catch (KeyNotFoundException ex)
                    {
                        Console.WriteLine();
                        Console.WriteLine(ex.Message);
                    }
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("El SKU debe ser un número entero.");
                }

                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                break;

                case "4":
                Console.WriteLine();
                Console.Write("Ingrese el SKU del producto a eliminar: ");

                if (int.TryParse(Console.ReadLine(), out int skuEliminar))
                {
                    bool eliminado =
                        inventario.EliminarPorSKU(skuEliminar);

                    Console.WriteLine();

                    if (eliminado)
                    {
                        Console.WriteLine(
                            "Producto eliminado correctamente."
                        );
                    }
                    else
                    {
                        Console.WriteLine(
                            "Producto no encontrado."
                        );
                    }
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "El SKU debe ser un número entero."
                    );
                }

                Console.WriteLine();
                Console.WriteLine(
                    "Presione una tecla para continuar..."
                );
                Console.ReadKey();
                break;
                
                case "5":
                Console.WriteLine();
                Console.WriteLine("CATÁLOGO COMPLETO");
                Console.WriteLine("-----------------");

                inventario.MostrarLista();

                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                break;

                case "6":
                Console.WriteLine();
                Console.WriteLine("HISTORIAL DE BITÁCORA");
                Console.WriteLine("---------------------");

                auditoria.MostrarHistorial();

                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                break;

                case "7":
                    Console.WriteLine();
                    Console.WriteLine("HISTORIAL DE BITÁCORA (INVERSO)");
                    Console.WriteLine("--------------------------------");

                    auditoria.MostrarHistorialInverso();

                    Console.WriteLine();
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    break;

                case "8":
                Console.WriteLine();
                Console.WriteLine("ENCOLAR NUEVO PEDIDO");
                Console.WriteLine("--------------------");

                Console.Write("Ingrese el ID del pedido: ");
                bool idValido =
                    int.TryParse(
                        Console.ReadLine(),
                        out int idPedido
                    );

                Console.Write("Ingrese el SKU del producto: ");
                bool skuValido =
                    int.TryParse(
                        Console.ReadLine(),
                        out int skuPedido
                    );

                Console.Write("Ingrese la cantidad solicitada: ");
                bool cantidadValida =
                    int.TryParse(
                        Console.ReadLine(),
                        out int cantidadPedido
                    );

                Console.Write("Ingrese el nombre del cliente: ");
                string? clientePedido =
                    Console.ReadLine();

                if (!idValido ||
                    !skuValido ||
                    !cantidadValida ||
                    cantidadPedido <= 0 ||
                    string.IsNullOrWhiteSpace(clientePedido))
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Los datos del pedido no son válidos."
                    );
                }
                else
                {
                    Pedido nuevoPedido = new Pedido(
                        idPedido,
                        skuPedido,
                        cantidadPedido,
                        clientePedido
                    );

                    colaDespacho.EncolarPedido(
                        nuevoPedido
                    );
                }

                Console.WriteLine();
                Console.WriteLine(
                    "Presione una tecla para continuar..."
                );
                Console.ReadKey();
                break;

                case "9":
                Console.WriteLine();
                Console.WriteLine("DESPACHAR PEDIDO");
                Console.WriteLine("----------------");

                Pedido? pedidoProcesado =
                    colaDespacho.DespacharPedido(
                        inventario,
                        auditoria
                    );

                if (pedidoProcesado == null)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "El pedido no pudo ser despachado."
                    );
                }

                Console.WriteLine();
                Console.WriteLine(
                    "Presione una tecla para continuar..."
                );
                Console.ReadKey();
                break;

                case "10":
                Console.WriteLine();
                Console.WriteLine("REGISTRAR DEVOLUCIÓN");
                Console.WriteLine("--------------------");

                Console.Write("Ingrese el ID de la devolución: ");
                bool idDevolucionValido =
                    int.TryParse(
                        Console.ReadLine(),
                        out int idDevolucion
                    );

                Console.Write("Ingrese el SKU del producto: ");
                bool skuDevolucionValido =
                    int.TryParse(
                        Console.ReadLine(),
                        out int skuDevolucion
                    );

                Console.Write("Ingrese la cantidad devuelta: ");
                bool cantidadDevolucionValida =
                    int.TryParse(
                        Console.ReadLine(),
                        out int cantidadDevolucion
                    );

                Console.Write("Ingrese el nombre del cliente: ");
                string? clienteDevolucion =
                    Console.ReadLine();

                Console.Write("Ingrese el motivo de la devolución: ");
                string? motivoDevolucion =
                    Console.ReadLine();

                if (!idDevolucionValido ||
                    !skuDevolucionValido ||
                    !cantidadDevolucionValida ||
                    cantidadDevolucion <= 0 ||
                    string.IsNullOrWhiteSpace(clienteDevolucion) ||
                    string.IsNullOrWhiteSpace(motivoDevolucion))
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Los datos de la devolución no son válidos."
                    );
                }
                else
                {
                    Devolucion nuevaDevolucion =
                        new Devolucion(
                            idDevolucion,
                            skuDevolucion,
                            cantidadDevolucion,
                            clienteDevolucion,
                            motivoDevolucion
                        );

                    pilaDevoluciones.PushDevolucion(
                        nuevaDevolucion
                    );
                }

                Console.WriteLine();
                Console.WriteLine(
                    "Presione una tecla para continuar..."
                );
                Console.ReadKey();
                break;

                case "11":
                Console.WriteLine();
                Console.WriteLine("PROCESAR DEVOLUCIÓN");
                Console.WriteLine("-------------------");

                Devolucion? devolucionProcesada =
                    pilaDevoluciones.PopDevolucion(
                        inventario,
                        auditoria
                    );

                if (devolucionProcesada == null)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "La devolución no pudo ser procesada."
                    );
                }

                Console.WriteLine();
                Console.WriteLine(
                    "Presione una tecla para continuar..."
                );
                Console.ReadKey();
                break;

                case "12":
                Console.WriteLine();
                Console.WriteLine("ESTADO DE LAS ESTRUCTURAS");
                Console.WriteLine("-------------------------");

                Console.WriteLine(
                    $"Pedidos pendientes en cola: " +
                    $"{colaDespacho.TotalEncolados}"
                );

                Console.WriteLine(
                    $"Devoluciones pendientes en pila: " +
                    $"{pilaDevoluciones.TotalDevoluciones}"
                );

                Console.WriteLine();
                Console.WriteLine(
                    "Presione una tecla para continuar..."
                );
                Console.ReadKey();
                break;

                case "0":
                    ejecutando = false;
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Opción no válida.");
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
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