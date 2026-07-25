namespace FastCartBackendCore.Models;

/// <summary>
/// Representa un movimiento registrado en la bitácora de auditoría.
/// </summary>
public struct LogMovimiento
{
    /// <summary>
    /// Obtiene o establece la marca temporal del movimiento en UTC.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Obtiene o establece el tipo de operación realizada.
    /// </summary>
    public string TipoOperacion { get; set; }

    /// <summary>
    /// Obtiene o establece el SKU del producto afectado.
    /// </summary>
    public int SKUAfectado { get; set; }

    /// <summary>
    /// Obtiene o establece la descripción del movimiento.
    /// </summary>
    public string Descripcion { get; set; }

    /// <summary>
    /// Inicializa un nuevo registro de movimiento.
    /// </summary>
    /// <param name="timestamp">Marca temporal del movimiento en UTC.</param>
    /// <param name="tipoOperacion">Tipo de operación realizada.</param>
    /// <param name="skuAfectado">SKU del producto afectado.</param>
    /// <param name="descripcion">Descripción del movimiento.</param>
    public LogMovimiento(
        DateTime timestamp,
        string tipoOperacion,
        int skuAfectado,
        string descripcion)
    {
        Timestamp = timestamp;
        TipoOperacion = tipoOperacion;
        SKUAfectado = skuAfectado;
        Descripcion = descripcion;
    }
}