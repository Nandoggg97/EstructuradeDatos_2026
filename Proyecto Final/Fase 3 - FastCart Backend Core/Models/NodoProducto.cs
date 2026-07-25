namespace FastCartBackendCore.Models;

/// <summary>
/// Representa un nodo autoreferenciado de la lista enlazada
/// utilizada para almacenar productos del catálogo.
/// </summary>
public class NodoProducto
{
    /// <summary>
    /// Obtiene o establece el producto almacenado en el nodo.
    /// </summary>
    public Producto Data { get; set; }

    /// <summary>
    /// Obtiene o establece la referencia al siguiente nodo.
    /// Un valor null indica el final de la lista.
    /// </summary>
    public NodoProducto? Siguiente { get; set; }

    /// <summary>
    /// Inicializa un nodo con el producto recibido.
    /// </summary>
    /// <param name="producto">Producto que se almacenará en el nodo.</param>
    public NodoProducto(Producto producto)
    {
        Data = producto;
        Siguiente = null;
    }
}