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

    /// <summary>
    /// Extrae y procesa el pedido ubicado al frente de la cola.
    /// </summary>
    /// <param name="catalogo">Catálogo dinámico de productos.</param>
    /// <param name="auditoria">Servicio de auditoría del sistema.</param>
    /// <returns>
    /// Pedido procesado o null si no fue posible completar el despacho.
    /// </returns>
    public Pedido? DespacharPedido(
        InventarioLista catalogo,
        AuditoriaService auditoria)
    {
        if (EstaVacia())
        {
            Console.WriteLine(
                "[COLA] ERROR: La cola está vacía. " +
                "No hay pedidos para despachar."
            );

            return null;
        }

        Pedido pedidoDespachado = Frente!.Dato;
        Frente = Frente.Siguiente;

        if (Frente == null)
        {
            Fin = null;
        }

        _totalEncolados--;
        Producto producto;
        try
        {
            producto = catalogo.BuscarPorSKU(
                pedidoDespachado.SKU
            );
        }
        catch (KeyNotFoundException)
        {
            auditoria.RegistrarMovimiento(
                "DESPACHO_FALLIDO",
                pedidoDespachado.SKU,
                $"SKU {pedidoDespachado.SKU} no encontrado en el catálogo."
            );

            Console.WriteLine(
                $"[ERROR] SKU {pedidoDespachado.SKU} " +
                "no encontrado en el catálogo."
            );

            return null;
        }

        if (producto.Stock < pedidoDespachado.Cantidad)
        {
            auditoria.RegistrarMovimiento(
                "STOCK_INSUFICIENTE",
                pedidoDespachado.SKU,
                $"Stock insuficiente para el SKU " +
                $"{pedidoDespachado.SKU}. " +
                $"Disponible: {producto.Stock}, " +
                $"Solicitado: {pedidoDespachado.Cantidad}"
            );

            Console.WriteLine(
                $"[ERROR] Stock insuficiente para el SKU " +
                $"{pedidoDespachado.SKU}."
            );

            return null;
        }

        producto.Stock -= pedidoDespachado.Cantidad;

        string mensajeExito =
            $"Pedido #{pedidoDespachado.IdPedido} despachado. " +
            $"SKU: {pedidoDespachado.SKU}, " +
            $"Cantidad: {pedidoDespachado.Cantidad}, " +
            $"Stock restante: {producto.Stock}, " +
            $"Cliente: {pedidoDespachado.Cliente}";

        auditoria.RegistrarMovimiento(
            "DESPACHO_EXITOSO",
            pedidoDespachado.SKU,
            mensajeExito
        );

        Console.WriteLine($"[COLA] {mensajeExito}");

        return pedidoDespachado;
    }
}