using System.Diagnostics;
using FastCartBackendCore.Models;

namespace FastCartBackendCore.Services;

public static class BenchmarkService
{
    private static readonly int[] tamanos =
    {
        100,
        1000,
        10000,
        50000
    };

    private const int repeticiones = 10;

    public static void EjecutarBenchmarkShellSort()
    {
        Console.Clear();

        Console.WriteLine(
            "=========================================================================="
        );
        Console.WriteLine(
            " FASTCART BACKEND CORE - BENCHMARK GENERAL"
        );
        Console.WriteLine(
            "=========================================================================="
        );
        Console.WriteLine(
            $"Repeticiones por prueba: {repeticiones}"
        );
        Console.WriteLine();

        // Calentamiento previo para disminuir
        // la influencia inicial del JIT.
        Producto[] calentamiento =
            GenerarCatalogoPrueba(100);

        OrdenamientoService.ShellSort(
            calentamiento
        );

        Console.WriteLine(
            $"{"Operacion",-32}" +
            $"{"N=100",-14}" +
            $"{"N=1,000",-14}" +
            $"{"N=10,000",-14}" +
            $"{"N=50,000",-14}"
        );

        Console.WriteLine(
            new string('-', 88)
        );

        double[] insercion =
            MedirInsercionListaDoble();

        double[] shellSort =
            MedirShellSort();

        double?[] bubbleSort =
            MedirBubbleSort();

        double[] busqueda =
            MedirBusquedaLineal();

        double[] recorrido =
            MedirRecorridoHistorial();

        double[] pila =
            MedirPushPopPila();

        ImprimirFila(
            "Insercion masiva (Lista Doble)",
            insercion
        );

        ImprimirFila(
            "ShellSort (Knuth)",
            shellSort
        );

        ImprimirFilaNullable(
            "Bubble Sort (comparativo)",
            bubbleSort
        );

        ImprimirFila(
            "Busqueda lineal",
            busqueda
        );

        ImprimirFila(
            "Recorrido historial completo",
            recorrido
        );

        ImprimirFila(
            "Push/Pop Pila (xN)",
            pila
        );

        Console.WriteLine();
        Console.WriteLine(
            "Unidad de medida: milisegundos (ms)."
        );

        Console.WriteLine(
            "Bubble Sort para N=50,000 se omite de forma controlada " +
            "por su costo cuadratico O(n^2)."
        );

        Console.WriteLine();
        Console.WriteLine(
            "Benchmark finalizado."
        );
    }

    // =========================================================
    // 1. INSERCION MASIVA - LISTA DOBLEMENTE ENLAZADA
    // =========================================================

    private static double[] MedirInsercionListaDoble()
    {
        double[] resultados =
            new double[tamanos.Length];

        for (int t = 0; t < tamanos.Length; t++)
        {
            int cantidad = tamanos[t];
            double suma = 0;

            for (int r = 0; r < repeticiones; r++)
            {
                NodoAuditoria? cabeza = null;
                NodoAuditoria? cola = null;

                Stopwatch cronometro =
                    Stopwatch.StartNew();

                for (int i = 0; i < cantidad; i++)
                {
                    LogMovimiento movimiento =
                        new LogMovimiento(
                            DateTime.UtcNow,
                            "BENCHMARK",
                            1001 + i,
                            "Movimiento de prueba"
                        );

                    NodoAuditoria nuevo =
                        new NodoAuditoria(
                            movimiento
                        );

                    if (cabeza == null)
                    {
                        cabeza = nuevo;
                        cola = nuevo;
                    }
                    else
                    {
                        nuevo.Anterior = cola;
                        cola!.Siguiente = nuevo;
                        cola = nuevo;
                    }
                }

                cronometro.Stop();

                suma +=
                    cronometro.Elapsed.TotalMilliseconds;
            }

            resultados[t] =
                suma / repeticiones;
        }

        return resultados;
    }

    // =========================================================
    // 2. SHELLSORT
    // =========================================================

    private static double[] MedirShellSort()
    {
        double[] resultados =
            new double[tamanos.Length];

        for (int t = 0; t < tamanos.Length; t++)
        {
            int cantidad = tamanos[t];
            double suma = 0;

            for (int r = 0; r < repeticiones; r++)
            {
                Producto[] catalogo =
                    GenerarCatalogoPrueba(
                        cantidad
                    );

                Stopwatch cronometro =
                    Stopwatch.StartNew();

                OrdenamientoService.ShellSort(
                    catalogo
                );

                cronometro.Stop();

                suma +=
                    cronometro.Elapsed.TotalMilliseconds;
            }

            resultados[t] =
                suma / repeticiones;
        }

        return resultados;
    }

    // =========================================================
    // 3. BUBBLE SORT COMPARATIVO
    // =========================================================

    private static double?[] MedirBubbleSort()
    {
        double?[] resultados =
            new double?[tamanos.Length];

        for (int t = 0; t < tamanos.Length; t++)
        {
            int cantidad = tamanos[t];

            // 50,000 elementos implican aproximadamente
            // miles de millones de comparaciones.
            // Se omite deliberadamente para evitar
            // una prueba excesivamente prolongada.
            if (cantidad == 50000)
            {
                resultados[t] = null;
                continue;
            }

            double suma = 0;

            for (int r = 0; r < repeticiones; r++)
            {
                Producto[] catalogo =
                    GenerarCatalogoPrueba(
                        cantidad
                    );

                Stopwatch cronometro =
                    Stopwatch.StartNew();

                BubbleSort(
                    catalogo
                );

                cronometro.Stop();

                suma +=
                    cronometro.Elapsed.TotalMilliseconds;
            }

            resultados[t] =
                suma / repeticiones;
        }

        return resultados;
    }

    // =========================================================
    // 4. BUSQUEDA LINEAL
    // =========================================================

    private static double[] MedirBusquedaLineal()
    {
        double[] resultados =
            new double[tamanos.Length];

        for (int t = 0; t < tamanos.Length; t++)
        {
            int cantidad = tamanos[t];

            NodoProducto? cabeza =
                GenerarListaProductos(
                    cantidad
                );

            int skuBuscado =
                1000 + cantidad;

            double suma = 0;

            for (int r = 0; r < repeticiones; r++)
            {
                Stopwatch cronometro =
                    Stopwatch.StartNew();

                NodoProducto? actual =
                    cabeza;

                while (actual != null)
                {
                    if (actual.Data.SKU ==
                        skuBuscado)
                    {
                        break;
                    }

                    actual =
                        actual.Siguiente;
                }

                cronometro.Stop();

                suma +=
                    cronometro.Elapsed.TotalMilliseconds;
            }

            resultados[t] =
                suma / repeticiones;
        }

        return resultados;
    }

    // =========================================================
    // 5. RECORRIDO COMPLETO DE HISTORIAL
    // =========================================================

    private static double[] MedirRecorridoHistorial()
    {
        double[] resultados =
            new double[tamanos.Length];

        for (int t = 0; t < tamanos.Length; t++)
        {
            int cantidad = tamanos[t];

            NodoAuditoria? cabeza =
                GenerarHistorialPrueba(
                    cantidad
                );

            double suma = 0;

            for (int r = 0; r < repeticiones; r++)
            {
                int contador = 0;

                Stopwatch cronometro =
                    Stopwatch.StartNew();

                NodoAuditoria? actual =
                    cabeza;

                while (actual != null)
                {
                    contador++;

                    actual =
                        actual.Siguiente;
                }

                cronometro.Stop();

                suma +=
                    cronometro.Elapsed.TotalMilliseconds;

                // Evita que el recorrido pueda ser
                // eliminado como trabajo innecesario.
                if (contador != cantidad)
                {
                    throw new InvalidOperationException(
                        "Error en recorrido del historial."
                    );
                }
            }

            resultados[t] =
                suma / repeticiones;
        }

        return resultados;
    }

    // =========================================================
    // 6. PUSH / POP PILA
    // =========================================================

    private static double[] MedirPushPopPila()
    {
        double[] resultados =
            new double[tamanos.Length];

        for (int t = 0; t < tamanos.Length; t++)
        {
            int cantidad = tamanos[t];
            double suma = 0;

            for (int r = 0; r < repeticiones; r++)
            {
                NodoPila? top = null;

                Stopwatch cronometro =
                    Stopwatch.StartNew();

                // PUSH
                for (int i = 0; i < cantidad; i++)
                {
                    NodoPila nuevo =
                        new NodoPila(
                            null!
                        );

                    nuevo.Siguiente =
                        top;

                    top =
                        nuevo;
                }

                // POP
                for (int i = 0; i < cantidad; i++)
                {
                    if (top != null)
                    {
                        top =
                            top.Siguiente;
                    }
                }

                cronometro.Stop();

                suma +=
                    cronometro.Elapsed.TotalMilliseconds;
            }

            resultados[t] =
                suma / repeticiones;
        }

        return resultados;
    }

    // =========================================================
    // GENERADORES AUXILIARES
    // =========================================================

    private static NodoProducto? GenerarListaProductos(
        int cantidad)
    {
        NodoProducto? cabeza = null;
        NodoProducto? ultimo = null;

        for (int i = 0; i < cantidad; i++)
        {
            Producto producto =
                CrearProductoPrueba(
                    i
                );

            NodoProducto nuevo =
                new NodoProducto(
                    producto
                );

            if (cabeza == null)
            {
                cabeza = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo!.Siguiente =
                    nuevo;

                ultimo =
                    nuevo;
            }
        }

        return cabeza;
    }

    private static NodoAuditoria? GenerarHistorialPrueba(
        int cantidad)
    {
        NodoAuditoria? cabeza = null;
        NodoAuditoria? cola = null;

        for (int i = 0; i < cantidad; i++)
        {
            LogMovimiento movimiento =
                new LogMovimiento(
                    DateTime.UtcNow,
                    "BENCHMARK",
                    1001 + i,
                    "Movimiento de prueba"
                );

            NodoAuditoria nuevo =
                new NodoAuditoria(
                    movimiento
                );

            if (cabeza == null)
            {
                cabeza = nuevo;
                cola = nuevo;
            }
            else
            {
                nuevo.Anterior =
                    cola;

                cola!.Siguiente =
                    nuevo;

                cola =
                    nuevo;
            }
        }

        return cabeza;
    }

    private static Producto[] GenerarCatalogoPrueba(
        int cantidad)
    {
        Producto[] catalogo =
            new Producto[cantidad];

        Random random =
            new Random(2026);

        string[] nombresProductos =
        {
            "Laptop",
            "Monitor",
            "Teclado",
            "Mouse",
            "Impresora",
            "Disco SSD",
            "Memoria RAM",
            "Audifonos",
            "Webcam",
            "Router"
        };

        string[] nombresProveedores =
        {
            "Tecnologia del Centro",
            "Perifericos MX",
            "Oficina Express",
            "Distribuidora Digital",
            "Soluciones FastCart"
        };

        for (int i = 0;
             i < cantidad;
             i++)
        {
            int indiceProducto =
                random.Next(
                    nombresProductos.Length
                );

            int indiceProveedor =
                random.Next(
                    nombresProveedores.Length
                );

            catalogo[i] =
                new Producto
                {
                    SKU =
                        1001 + i,

                    Nombre =
                        $"{nombresProductos[indiceProducto]} {i + 1}",

                    Precio =
                        Math.Round(
                            random.NextDouble()
                            * (9999.99 - 10.00)
                            + 10.00,
                            2
                        ),

                    Stock =
                        random.Next(
                            0,
                            501
                        ),

                    DatosProveedor =
                        new Proveedor
                        {
                            IdProveedor =
                                indiceProveedor + 1,

                            NombreCorporativo =
                                nombresProveedores[
                                    indiceProveedor
                                ]
                        }
                };
        }

        return catalogo;
    }

    private static Producto CrearProductoPrueba(
        int indice)
    {
        return new Producto
        {
            SKU =
                1001 + indice,

            Nombre =
                $"Producto {indice + 1}",

            Precio =
                indice + 1,

            Stock =
                100,

            DatosProveedor =
                new Proveedor
                {
                    IdProveedor = 1,

                    NombreCorporativo =
                        "Proveedor Benchmark"
                }
        };
    }

    // =========================================================
    // BUBBLE SORT
    // =========================================================

    private static void BubbleSort(
        Producto[] catalogo)
    {
        int n =
            catalogo.Length;

        for (int i = 0;
             i < n - 1;
             i++)
        {
            bool huboIntercambio =
                false;

            for (int j = 0;
                 j < n - i - 1;
                 j++)
            {
                if (DebeIntercambiar(
                    catalogo[j],
                    catalogo[j + 1]
                ))
                {
                    Producto temporal =
                        catalogo[j];

                    catalogo[j] =
                        catalogo[j + 1];

                    catalogo[j + 1] =
                        temporal;

                    huboIntercambio =
                        true;
                }
            }

            if (!huboIntercambio)
            {
                break;
            }
        }
    }

    private static bool DebeIntercambiar(
        Producto a,
        Producto b)
    {
        // Precio descendente
        if (a.Precio != b.Precio)
        {
            return
                a.Precio <
                b.Precio;
        }

        // En empate de precio,
        // SKU ascendente
        return
            a.SKU >
            b.SKU;
    }

    // =========================================================
    // IMPRESION
    // =========================================================

    private static void ImprimirFila(
        string nombre,
        double[] valores)
    {
        Console.WriteLine(
            $"{nombre,-32}" +
            $"{Formatear(valores[0]),-14}" +
            $"{Formatear(valores[1]),-14}" +
            $"{Formatear(valores[2]),-14}" +
            $"{Formatear(valores[3]),-14}"
        );
    }

    private static void ImprimirFilaNullable(
        string nombre,
        double?[] valores)
    {
        Console.WriteLine(
            $"{nombre,-32}" +
            $"{FormatearNullable(valores[0]),-14}" +
            $"{FormatearNullable(valores[1]),-14}" +
            $"{FormatearNullable(valores[2]),-14}" +
            $"{FormatearNullable(valores[3]),-14}"
        );
    }

    private static string Formatear(
        double valor)
    {
        if (valor < 0.001)
        {
            return
                $"{valor:F6} ms";
        }

        if (valor < 1)
        {
            return
                $"{valor:F4} ms";
        }

        return
            $"{valor:F2} ms";
    }

    private static string FormatearNullable(
        double? valor)
    {
        if (!valor.HasValue)
        {
            return
                "OMITIDO";
        }

        return
            Formatear(
                valor.Value
            );
    }
}