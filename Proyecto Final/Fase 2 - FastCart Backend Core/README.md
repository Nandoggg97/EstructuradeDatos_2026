# Proyecto Final - Fase 2 - Arquitectura Dinámica del Catálogo Maestro

## Nombre

Fernando Carrillo Rodriguez

## Matrícula

333007334

## Descripción

Este proyecto corresponde a la segunda fase del proyecto final de la materia Estructura de Datos. En esta etapa, el catálogo maestro de FastCart fue migrado de un arreglo fijo a una lista simplemente enlazada desarrollada manualmente en C#.

La nueva estructura permite agregar, buscar, recorrer y eliminar productos de forma dinámica, sin depender de un tamaño fijo definido desde el inicio. Cada producto se almacena dentro de un nodo que contiene la información del producto y una referencia al siguiente elemento de la lista.

También se implementó la inserción ordenada por precio ascendente, de manera que el catálogo conserva su organización desde el momento en que se agregan los productos, sin requerir un algoritmo de ordenamiento posterior.

## Tecnologías utilizadas

- C#
- .NET
- Visual Studio Code
- Git
- GitHub

## Estructura del proyecto

- `Models/Proveedor.cs`
  - Representa los datos del proveedor asociado a cada producto.
- `Models/Producto.cs`
  - Contiene la información principal de cada producto.
- `Models/NodoProducto.cs`
  - Representa cada nodo de la lista enlazada.
  - Almacena un producto mediante la propiedad `Data`.
  - Mantiene la referencia al siguiente nodo mediante `Siguiente`.
- `Services/InventarioLista.cs`
  - Administra la lista enlazada y sus operaciones principales.
- `Program.cs`
  - Genera los productos de prueba.
  - Inserta los productos directamente en la lista.
  - Ejecuta las pruebas de búsqueda, excepción y eliminación.

## Funcionalidades implementadas

- Creación manual de una lista simplemente enlazada.
- Nodo autoreferenciado mediante la clase `NodoProducto`.
- Referencia privada `_cabeza` para controlar el inicio de la lista.
- Inserción de productos al inicio mediante `InsertarInicio`.
- Inserción ordenada por precio ascendente mediante `InsertarOrdenado`.
- Recorrido completo de la lista.
- Visualización de todos los productos almacenados.
- Búsqueda lineal de productos mediante SKU.
- Manejo de excepción cuando un SKU no existe.
- Eliminación de productos mediante SKU.
- Reenlace correcto de nodos después de una eliminación.
- Conteo dinámico de los productos almacenados.
- Generación directa de productos dentro de la lista.
- Eliminación de la dependencia de un arreglo fijo.
- Comentarios XML en métodos y propiedades públicas.

## Valores de prueba

El programa genera dinámicamente 15 productos con las siguientes características:

- SKU únicos desde 1001 hasta 1015.
- Diferentes nombres de productos.
- Precios variados.
- Valores bajos, medios y altos.
- Productos con precios repetidos.
- Stock entre 0 y 500 unidades.
- Proveedores generados de manera automática.
- Semilla fija `2026` para obtener resultados reproducibles.

Los productos se insertan directamente en la lista mediante:

```csharp
inventario.InsertarOrdenado(producto);
```

Por lo tanto, el catálogo queda ordenado de menor a mayor precio sin ejecutar un algoritmo adicional de ordenamiento.

## Pruebas realizadas

### Inserción dinámica

Se generaron 15 productos durante la ejecución y se insertaron directamente en la lista enlazada.

La estructura crece nodo por nodo:

```text
Cabeza
   |
   v
Nodo 1 -> Nodo 2 -> Nodo 3 -> ... -> null
```

### Orden por precio

La salida demuestra que los productos quedan ordenados de forma ascendente:

```text
1009 | Laptop 9       | $ 795.10
1004 | Impresora 4    | $1260.26
1008 | Monitor 8      | $1420.88
...
1001 | Monitor 1      | $9177.73
```

### Búsqueda de SKU existente

Se realizó una búsqueda del SKU `1008`:

```text
BÚSQUEDA POR SKU
----------------
Producto encontrado: Monitor 8 | Precio: $1420.88
```

### Búsqueda de SKU inexistente

Se probó el SKU `9999`, que no se encuentra registrado:

```text
BÚSQUEDA DE SKU INEXISTENTE
---------------------------
Error controlado: SKU 9999 no encontrado.
```

La excepción fue controlada mediante `try` y `catch`, por lo que el programa continuó su ejecución normalmente.

### Eliminación de producto

Se eliminó el producto con SKU `1008`:

```text
ELIMINAR PRODUCTO
-----------------
Producto eliminado correctamente.
```

Después de la eliminación, el SKU ya no aparece en la lista y los enlaces entre nodos permanecen correctamente conectados.

## Comparación técnica: arreglo estático vs. lista enlazada

| Característica | Arreglo estático | Lista enlazada |
|---|---|---|
| Tamaño | Fijo | Dinámico |
| Inserción ordenada | Requiere desplazamientos | Requiere recorrido y reenlace |
| Acceso por índice | O(1) | O(n) |
| Búsqueda por SKU | O(n) | O(n) |
| Eliminación | Desplaza elementos | Reenlaza nodos |
| Uso de memoria | Puede reservar espacio sin utilizar | Asigna memoria solo a nodos existentes |
| Liberación de memoria | Se libera al salir de alcance | El Garbage Collector recupera nodos desenlazados |

### Uso de memoria

En la Fase 1, el arreglo debía reservar un bloque continuo de memoria para una cantidad determinada de productos. Si se reservaba más espacio del necesario, parte de la memoria podía quedar sin utilizar. Si el arreglo alcanzaba su límite, era necesario crear uno nuevo y copiar los datos.

En la Fase 2, la lista enlazada asigna memoria únicamente cuando se crea un nuevo nodo. Cada producto utiliza espacio para sus datos y para la referencia al siguiente nodo. Esto evita reservar capacidad que todavía no se necesita y permite que el catálogo crezca o disminuya durante la ejecución.

Cuando un nodo se elimina y deja de ser alcanzable desde `_cabeza`, el Garbage Collector de .NET puede recuperar automáticamente su memoria.

### Ventajas de la lista enlazada

- Crece dinámicamente.
- No requiere redimensionar un contenedor fijo.
- Facilita la inserción y eliminación mediante enlaces.
- Representa mejor un catálogo que cambia constantemente.
- Permite conservar la Fase 1 sin modificarla.

### Desventajas de la lista enlazada

- No permite acceso directo por índice.
- Requiere recorrer los nodos para buscar productos.
- Cada nodo necesita memoria adicional para la referencia `Siguiente`.
- Una referencia mal actualizada puede romper la continuidad de la lista.

Para FastCart, la lista enlazada resulta conveniente cuando el catálogo cambia con frecuencia y se prioriza la flexibilidad sobre el acceso aleatorio inmediato.

## Resultados obtenidos

```text
FASTCART BACKEND CORE - FASE 2

Total de productos: 15

CATÁLOGO EN LISTA ENLAZADA
--------------------------
Los productos aparecen ordenados de menor a mayor precio.

BÚSQUEDA POR SKU
----------------
Producto encontrado: Monitor 8 | Precio: $1420.88

BÚSQUEDA DE SKU INEXISTENTE
---------------------------
Error controlado: SKU 9999 no encontrado.

ELIMINAR PRODUCTO
-----------------
Producto eliminado correctamente.
```

Durante las pruebas se comprobó que la lista puede crecer dinámicamente, mantener el orden por precio, localizar productos, controlar búsquedas inexistentes y eliminar nodos sin romper la estructura.

## Ejecutar el proyecto

Abrir una terminal dentro de la carpeta de la Fase 2 y ejecutar:

```bash
dotnet run
```

## Conclusión

Esta segunda fase permitió comprender el funcionamiento interno de una lista simplemente enlazada y la manera en que los nodos se relacionan mediante referencias. A diferencia del arreglo utilizado en la Fase 1, la nueva estructura puede crecer y reducirse durante la ejecución sin reservar una capacidad fija desde el inicio.

La implementación de `InsertarOrdenado`, `BuscarPorSKU` y `EliminarPorSKU` permitió trabajar directamente con recorridos, comparaciones y reenlaces entre nodos. También se comprobó la importancia de mantener correctamente la referencia `_cabeza`, ya que representa el punto de acceso principal a toda la lista.

El manejo de excepciones permitió responder de forma segura cuando un SKU no existe, mientras que el Garbage Collector de .NET facilita la recuperación de memoria de los nodos que dejan de ser alcanzables. Esta arquitectura ofrece una base más flexible para futuras fases del proyecto, en las que podrán agregarse operaciones de actualización, filtrado y administración más avanzada del catálogo.