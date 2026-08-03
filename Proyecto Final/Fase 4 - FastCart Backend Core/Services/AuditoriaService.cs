using FastCartBackendCore.Models;

namespace FastCartBackendCore.Services;

/// <summary>
/// Administra la bitácora de movimientos mediante una lista doblemente enlazada.
/// </summary>
public class AuditoriaService
{
    /// <summary>
    /// Primer nodo de la bitácora.
    /// </summary>
    private NodoAuditoria? cabeza;

    /// <summary>
    /// Último nodo de la bitácora.
    /// </summary>
    private NodoAuditoria? cola;

    /// <summary>
    /// Cantidad de movimientos registrados.
    /// </summary>
    private int cantidad;

    /// <summary>
    /// Inicializa una nueva bitácora de auditoría vacía.
    /// </summary>
    public AuditoriaService()
    {
        cabeza = null;
        cola = null;
        cantidad = 0;
    }

    /// <summary>
    /// Registra un nuevo movimiento al final de la bitácora.
    /// </summary>
    /// <param name="tipoOperacion">Tipo de operación realizada.</param>
    /// <param name="skuAfectado">SKU del producto afectado.</param>
    /// <param name="descripcion">Descripción del movimiento.</param>
    public void RegistrarMovimiento(
        string tipoOperacion,
        int skuAfectado,
        string descripcion)
    {
        LogMovimiento movimiento = new LogMovimiento(
            DateTime.UtcNow,
            tipoOperacion,
            skuAfectado,
            descripcion
        );

        NodoAuditoria nuevoNodo = new NodoAuditoria(movimiento);

        if (cabeza == null)
        {
            cabeza = nuevoNodo;
            cola = nuevoNodo;
        }
        else
        {
            nuevoNodo.Anterior = cola;
            cola!.Siguiente = nuevoNodo;
            cola = nuevoNodo;
        }

        cantidad++;
    }

    /// <summary>
    /// Obtiene los movimientos desde el más antiguo hasta el más reciente.
    /// </summary>
    /// <returns>Lista de movimientos registrados.</returns>
    public List<LogMovimiento> ObtenerMovimientos()
    {
        List<LogMovimiento> movimientos = new List<LogMovimiento>();

        NodoAuditoria? actual = cabeza;
        while (actual != null)
        {
            movimientos.Add(actual.Movimiento);
            actual = actual.Siguiente;
        }
        return movimientos;
    }

    /// <summary>
    /// Muestra el historial de movimientos en orden cronológico.
    /// </summary>
    public void MostrarHistorial()
    {
        List<LogMovimiento> movimientos = ObtenerMovimientos();

        foreach (LogMovimiento movimiento in movimientos)
        {
            Console.WriteLine(
                $"{movimiento.Timestamp:u} | " +
                $"{movimiento.TipoOperacion} | " +
                $"SKU: {movimiento.SKUAfectado} | " +
                $"{movimiento.Descripcion}"
            );
        }
    }

    /// <summary>
    /// Muestra el historial de movimientos desde el más reciente
    /// hasta el más antiguo.
    /// </summary>
    public void MostrarHistorialInverso()
    {
        NodoAuditoria? actual = cola;

        while (actual != null)
        {
            Console.WriteLine(
            $"{actual.Movimiento.Timestamp:u} | " +
            $"{actual.Movimiento.TipoOperacion} | " +
            $"SKU: {actual.Movimiento.SKUAfectado} | " +
            $"{actual.Movimiento.Descripcion}"
            );

            actual = actual.Anterior;
        }
    }
}