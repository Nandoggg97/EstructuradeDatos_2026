using FastCartBackendCore.Models;

namespace FastCartBackendCore.Services;

/// <summary>
/// Administra la pila dinámica de devoluciones.
/// </summary>
public class PilaDevoluciones
{
    private NodoPila? Top;
    private int _totalDevoluciones;

    /// <summary>
    /// Inicializa una pila de devoluciones vacía.
    /// </summary>
    public PilaDevoluciones()
    {
        Top = null;
        _totalDevoluciones = 0;
    }

    /// <summary>
    /// Indica si la pila se encuentra vacía.
    /// </summary>
    /// <returns>True si la pila no contiene devoluciones.</returns>
    public bool EstaVacia() => Top == null;

    /// <summary>
    /// Obtiene el total de devoluciones almacenadas.
    /// </summary>
    public int TotalDevoluciones => _totalDevoluciones;

    /// <summary>
    /// Inserta una nueva devolución en la cima de la pila.
    /// </summary>
    /// <param name="nuevaDevolucion">
    /// Devolución que será registrada.
    /// </param>
    public void PushDevolucion(
        Devolucion nuevaDevolucion)
    {
        if (nuevaDevolucion == null)
        {
            throw new ArgumentNullException(
                nameof(nuevaDevolucion),
                "La devolución no puede ser nula."
            );
        }

        NodoPila nuevoNodo = new NodoPila(nuevaDevolucion);

        nuevoNodo.Siguiente = Top;
        Top = nuevoNodo;
        _totalDevoluciones++;
        Console.WriteLine(
        $"[PILA] Devolución #{nuevaDevolucion.IdDevolucion} " +
        $"(SKU: {nuevaDevolucion.SKU}) registrada en cima. " +
        $"Total en pila: {_totalDevoluciones}"
        );
    }

    /// <summary>
    /// Extrae y procesa la devolución ubicada en la cima de la pila.
    /// </summary>
    /// <param name="catalogo">Catálogo dinámico de productos.</param>
    /// <param name="auditoria">Servicio de auditoría del sistema.</param>
    /// <returns>
    /// La devolución procesada o null si no fue posible procesarla.
    /// </returns>
    public Devolucion? PopDevolucion(
        InventarioLista catalogo,
        AuditoriaService auditoria)
    {
        if (EstaVacia())
        {
            Console.WriteLine(
                "[PILA] No existen devoluciones pendientes."
            );

            return null;
        }

        Devolucion devolucionProcesada = Top!.Dato;
        Top = Top.Siguiente;

        _totalDevoluciones--;

        Producto producto;
        try
        {
            producto = catalogo.BuscarPorSKU(
                devolucionProcesada.SKU
            );
        }
        catch (KeyNotFoundException)
        {
            auditoria.RegistrarMovimiento(
                "DEVOLUCION_FALLIDA",
                devolucionProcesada.SKU,
                $"SKU {devolucionProcesada.SKU} no encontrado. " +
                "No se puede reintegrar el stock."
            );

            Console.WriteLine(
                $"[ERROR] SKU {devolucionProcesada.SKU} " +
                "no encontrado. No se puede reintegrar el stock."
            );

            return null;
        }
        producto.Stock += devolucionProcesada.Cantidad;
        string mensajeExito =
            $"Devolución #{devolucionProcesada.IdDevolucion} procesada. " +
            $"SKU: {devolucionProcesada.SKU}, " +
            $"Stock reintegrado: +{devolucionProcesada.Cantidad}, " +
            $"Nuevo stock: {producto.Stock}, " +
            $"Motivo: {devolucionProcesada.Motivo}";

        auditoria.RegistrarMovimiento(
            "DEVOLUCION_EXITOSA",
            devolucionProcesada.SKU,
            mensajeExito
        );

        Console.WriteLine($"[PILA] {mensajeExito}");

        return devolucionProcesada;
    }
}