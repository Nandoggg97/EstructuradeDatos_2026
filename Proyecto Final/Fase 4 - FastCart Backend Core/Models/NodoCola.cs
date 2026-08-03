namespace FastCartBackendCore.Models;

/// <summary>
/// Representa un nodo de la cola dinámica de despacho.
/// </summary>
public class NodoCola
{
    /// <summary>
    /// Pedido almacenado en el nodo.
    /// </summary>
    public Pedido Dato { get; set; }

    /// <summary>
    /// Referencia al siguiente nodo de la cola.
    /// </summary>
    public NodoCola? Siguiente { get; set; }

    /// <summary>
    /// Inicializa un nuevo nodo de la cola.
    /// </summary>
    /// <param name="pedido">Pedido que almacenará el nodo.</param>
    public NodoCola(Pedido pedido)
    {
        Dato = pedido;
        Siguiente = null;
    }
}