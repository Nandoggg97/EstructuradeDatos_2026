namespace FastCartBackendCore.Models;

/// <summary>
/// Representa un nodo de la lista doblemente enlazada de auditoría.
/// </summary>
public class NodoAuditoria
{
    /// <summary>
    /// Registro de auditoría almacenado en el nodo.
    /// </summary>
    public LogMovimiento Movimiento { get; set; }

    /// <summary>
    /// Referencia al nodo anterior.
    /// </summary>
    public NodoAuditoria? Anterior { get; set; }

    /// <summary>
    /// Referencia al nodo siguiente.
    /// </summary>
    public NodoAuditoria? Siguiente { get; set; }

    /// <summary>
    /// Inicializa un nuevo nodo de auditoría.
    /// </summary>
    /// <param name="movimiento">Registro de auditoría que almacenará el nodo.</param>
    public NodoAuditoria(LogMovimiento movimiento)
    {
        Movimiento = movimiento;
        Anterior = null;
        Siguiente = null;
    }
}