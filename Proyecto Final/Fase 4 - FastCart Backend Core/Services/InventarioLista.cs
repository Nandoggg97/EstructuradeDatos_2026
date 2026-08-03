using FastCartBackendCore.Models;

namespace FastCartBackendCore.Services;

public class InventarioLista
{
    private NodoProducto? _cabeza;
    
    /// <summary>
    /// Servicio encargado de registrar los movimientos del inventario.
    /// </summary>
    private readonly AuditoriaService auditoria;

    /// <summary>
    /// Inicializa una nueva lista de inventario con servicio de auditoría.
    /// </summary>
    /// <param name="auditoria">
    /// Servicio encargado de registrar los movimientos del inventario.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Se produce cuando el servicio de auditoría es nulo.
    /// </exception>
    public InventarioLista(AuditoriaService auditoria)
    {
        _cabeza = null;

        this.auditoria = auditoria
            ?? throw new ArgumentNullException(
                nameof(auditoria),
                "AuditoriaService es requerido."
            );
    }

    /// <summary>
    /// Inserta un producto al inicio de la lista enlazada.
    /// </summary>
    /// <param name="producto">Producto que se agregará al catálogo.</param>
    public void InsertarInicio(Producto producto)
    {
        NodoProducto nuevo = new NodoProducto(producto);

        nuevo.Siguiente = _cabeza;
        _cabeza = nuevo;
        auditoria.RegistrarMovimiento(
        "INSERT",
        producto.SKU,
        $"Producto '{producto.Nombre}' agregado al inventario."
         );
    }

    /// <summary>
    /// Inserta un producto manteniendo la lista ordenada
    /// por precio ascendente.
    /// </summary>
    /// <param name="producto">Producto que se agregará al catálogo.</param>
    public void InsertarOrdenado(Producto producto)
    {
        NodoProducto nuevo = new NodoProducto(producto);

        if (_cabeza == null || producto.Precio < _cabeza.Data.Precio)
        {
            nuevo.Siguiente = _cabeza;
            _cabeza = nuevo;
            auditoria.RegistrarMovimiento(
            "INSERT",
            producto.SKU,
            $"Producto '{producto.Nombre}' agregado al inventario."
             );

            return;
        }

        NodoProducto actual = _cabeza;

        while (actual.Siguiente != null &&
            actual.Siguiente.Data.Precio <= producto.Precio)
        {
            actual = actual.Siguiente;
        }

        nuevo.Siguiente = actual.Siguiente;
        actual.Siguiente = nuevo;

        auditoria.RegistrarMovimiento(
        "INSERT",
        producto.SKU,
        $"Producto '{producto.Nombre}' agregado al inventario."
         );
    }

    /// <summary>
    /// Recorre y muestra todos los productos almacenados
    /// en la lista enlazada.
    /// </summary>
    public void MostrarLista()
    {
        NodoProducto? actual = _cabeza;

        while (actual != null)
        {
            Producto producto = actual.Data;

            Console.WriteLine(
                $"{producto.SKU} | " +
                $"{producto.Nombre,-18} | " +
                $"${producto.Precio,8:F2} | " +
                $"Stock: {producto.Stock,3} | " +
                $"{producto.DatosProveedor.NombreCorporativo}");

            actual = actual.Siguiente;
        }
    }

    /// <summary>
    /// Busca un producto dentro de la lista mediante su SKU.
    /// </summary>
    /// <param name="sku">SKU único del producto buscado.</param>
    /// <returns>El producto que coincide con el SKU.</returns>
    /// <exception cref="KeyNotFoundException">
    /// Se produce cuando el SKU no está registrado.
    /// </exception>
    public Producto BuscarPorSKU(int sku)
    {
        NodoProducto? actual = _cabeza;

        while (actual != null)
        {
            if (actual.Data.SKU == sku)
            {
                return actual.Data;
            }

            actual = actual.Siguiente;
        }

        throw new KeyNotFoundException(
            $"SKU {sku} no encontrado.");
    }


    /// <summary>
    /// Elimina un producto de la lista mediante su SKU.
    /// </summary>
    /// <param name="sku">SKU del producto que se desea eliminar.</param>
    /// <returns>
    /// Devuelve true si el producto fue eliminado;
    /// de lo contrario, devuelve false.
    /// </returns>
    public bool EliminarPorSKU(int sku)
    {
        if (_cabeza == null)
        {
            return false;
        }

        if (_cabeza.Data.SKU == sku)
        {
            string nombreEliminado = _cabeza.Data.Nombre;

            _cabeza = _cabeza.Siguiente;

            auditoria.RegistrarMovimiento(
                "DELETE",
                sku,
                $"Producto '{nombreEliminado}' eliminado del inventario."
            );

            return true;
        }

        NodoProducto actual = _cabeza;

        while (actual.Siguiente != null)
        {
            if (actual.Siguiente.Data.SKU == sku)
            {
                string nombreEliminado = actual.Siguiente.Data.Nombre;

                actual.Siguiente = actual.Siguiente.Siguiente;

                auditoria.RegistrarMovimiento(
                    "DELETE",
                    sku,
                    $"Producto '{nombreEliminado}' eliminado del inventario."
                );

                return true;
            }

            actual = actual.Siguiente;
        }

        return false;
    }

    /// <summary>
    /// Muestra una cantidad determinada de productos recorriendo
    /// la lista desde la _cabeza.
    /// </summary>
    /// <param name="cantidad">Número máximo de productos que se mostrarán.</param>
    public void MostrarProductos(int cantidad)
    {
        NodoProducto? actual = _cabeza;
        int contador = 0;

        while (actual != null && contador < cantidad)
        {
            Producto producto = actual.Data;

            Console.WriteLine(
                $"{producto.SKU} | " +
                $"{producto.Nombre,-18} | " +
                $"${producto.Precio,8:F2} | " +
                $"Stock: {producto.Stock,3} | " +
                $"{producto.DatosProveedor.NombreCorporativo}"
            );

            actual = actual.Siguiente;
            contador++;
        }
    }

    /// <summary>
    /// Obtiene la cantidad total de productos almacenados en la lista.
    /// </summary>
    /// <returns>Número de productos en la lista.</returns>
    public int Contar()
    {
        int contador = 0;
        NodoProducto? actual = _cabeza;

        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }

        return contador;
    }
}