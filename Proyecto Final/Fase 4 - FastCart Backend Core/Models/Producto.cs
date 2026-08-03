namespace FastCartBackendCore.Models;

public class Producto
{
    public int SKU;
    public string Nombre = string.Empty;
    public double Precio;
    public int Stock;
    public Proveedor DatosProveedor = new Proveedor();
}