namespace FastCartBackendCore.Models;

/// <summary>
/// Representa una devolución registrada para su procesamiento.
/// </summary>
public class Devolucion
{
    /// <summary>
    /// Identificador único de la devolución.
    /// </summary>
    public int IdDevolucion { get; set; }

    /// <summary>
    /// SKU del producto devuelto.
    /// </summary>
    public int SKU { get; set; }

    /// <summary>
    /// Cantidad de unidades devueltas.
    /// </summary>
    public int Cantidad { get; set; }

    /// <summary>
    /// Nombre del cliente que realizó la devolución.
    /// </summary>
    public string Cliente { get; set; }

    /// <summary>
    /// Motivo de la devolución.
    /// </summary>
    public string Motivo { get; set; }

    /// <summary>
    /// Fecha y hora en que se registró la devolución.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Inicializa una nueva devolución.
    /// </summary>
    /// <param name="id">Identificador único de la devolución.</param>
    /// <param name="sku">SKU del producto devuelto.</param>
    /// <param name="cantidad">Cantidad de unidades devueltas.</param>
    /// <param name="cliente">Nombre del cliente.</param>
    /// <param name="motivo">Motivo de la devolución.</param>
    public Devolucion(
        int id,
        int sku,
        int cantidad,
        string cliente,
        string motivo)
    {
        IdDevolucion = id;
        SKU = sku;
        Cantidad = cantidad;
        Cliente = cliente;
        Motivo = motivo;
        Timestamp = DateTime.Now;
    }
}