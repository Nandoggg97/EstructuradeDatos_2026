using FastCartBackendCore.Models;

namespace FastCartBackendCore.Services;

/// <summary>
/// Administra la cola dinámica de pedidos para despacho.
/// </summary>
public class ColaDespacho
{
    private NodoCola? Frente;
    private NodoCola? Fin;
    private int _totalEncolados;

    /// <summary>
    /// Inicializa una cola de despacho vacía.
    /// </summary>
    public ColaDespacho()
    {
        Frente = null;
        Fin = null;
        _totalEncolados = 0;
    }

    /// <summary>
    /// Indica si la cola se encuentra vacía.
    /// </summary>
    /// <returns>True si la cola no contiene pedidos.</returns>
    public bool EstaVacia() => Frente == null;

    /// <summary>
    /// Obtiene el total de pedidos encolados.
    /// </summary>
    public int TotalEncolados => _totalEncolados;

    /// <summary>
    /// Agrega un nuevo pedido al final de la cola.
    /// </summary>
    /// <param name="pedido">Pedido que será encolado.</param>
    public void EncolarPedido(Pedido pedido)
    {
        if (pedido == null)
        {
            throw new ArgumentNullException(
                nameof(pedido),
                "El pedido no puede ser nulo."
            );
        }

        NodoCola nuevo = new NodoCola(pedido);

        if (EstaVacia())
        {
            Frente = nuevo;
            Fin = nuevo;
        }

        else
        {
            Fin!.Siguiente = nuevo;
            Fin = nuevo;
        }

        _totalEncolados++;

        Console.WriteLine(
        $"[COLA] Pedido #{pedido.IdPedido} " +
        $"(SKU: {pedido.SKU}) encolado. " +
        $"Total en cola: {_totalEncolados}"
        );
    }
}