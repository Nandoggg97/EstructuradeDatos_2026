namespace FastCartBackendCore.Models;

/// <summary>
/// Representa un pedido registrado para su despacho.
/// </summary>
public class Pedido
{
    /// <summary>
    /// Identificador único del pedido.
    /// </summary>
    public int IdPedido { get; set; }

    /// <summary>
    /// SKU del producto solicitado.
    /// </summary>
    public int SKU { get; set; }

    /// <summary>
    /// Cantidad de unidades solicitadas.
    /// </summary>
    public int Cantidad { get; set; }

    /// <summary>
    /// Nombre del cliente que realizó el pedido.
    /// </summary>
    public string Cliente { get; set; }

    /// <summary>
    /// Fecha y hora en que se creó el pedido.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Inicializa un nuevo pedido.
    /// </summary>
    /// <param name="id">Identificador único del pedido.</param>
    /// <param name="sku">SKU del producto solicitado.</param>
    /// <param name="cantidad">Cantidad de unidades solicitadas.</param>
    /// <param name="cliente">Nombre del cliente.</param>
    public Pedido(
        int id,
        int sku,
        int cantidad,
        string cliente)
    {
        IdPedido = id;
        SKU = sku;
        Cantidad = cantidad;
        Cliente = cliente;
        Timestamp = DateTime.Now;
    }
}