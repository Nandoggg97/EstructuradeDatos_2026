# Proyecto Final - Fase 3 - Bitácora de Auditoría

## Nombre

Fernando Carrillo Rodriguez

## Matrícula

333007334

## Descripción

Este proyecto corresponde a la tercera fase del proyecto final de la materia Estructura de Datos. En esta etapa se incorporó un sistema de auditoría para registrar todas las operaciones realizadas sobre el inventario de FastCart.

La bitácora fue implementada mediante una lista doblemente enlazada desarrollada manualmente en C#. Cada movimiento almacena el tipo de operación realizada, el SKU afectado, una descripción de la acción y la fecha y hora en que ocurrió.

Además, el sistema registra automáticamente cada inserción y eliminación de productos, permitiendo consultar el historial tanto en orden cronológico como en orden inverso aprovechando los enlaces hacia adelante y hacia atrás de la estructura.

## Tecnologías utilizadas

- C#
- .NET
- Visual Studio Code
- Git
- GitHub

## Estructura del proyecto

- `Models/LogMovimiento.cs`
  - Representa cada registro almacenado en la bitácora.
  - Contiene el tipo de operación, SKU, descripción y fecha del movimiento.

- `Models/NodoAuditoria.cs`
  - Representa cada nodo de la lista doblemente enlazada.
  - Mantiene referencias al nodo anterior y siguiente.

- `Services/AuditoriaService.cs`
  - Administra la bitácora de auditoría.
  - Registra automáticamente los movimientos.
  - Permite recorrer el historial en ambos sentidos.

- `Services/InventarioLista.cs`
  - Continúa administrando el inventario.
  - Notifica automáticamente a la bitácora cada inserción y eliminación realizada.

- `Program.cs`
  - Genera los productos de prueba.
  - Ejecuta inserciones y eliminación.
  - Muestra el historial cronológico e inverso.

## Funcionalidades implementadas

- Creación manual de una lista doblemente enlazada.
- Nodo autoreferenciado mediante la clase `NodoAuditoria`.
- Referencias al nodo anterior y siguiente.
- Registro automático de inserciones.
- Registro automático de eliminaciones.
- Integración mediante inyección de dependencias.
- Historial cronológico de movimientos.
- Historial inverso utilizando la referencia `Anterior`.
- Recorrido completo de la lista doblemente enlazada.
- Comentarios XML en métodos y propiedades públicas.

## Valores de prueba

Durante la ejecución del programa se generan automáticamente 15 productos con las mismas características utilizadas en la Fase 2.

Cada inserción genera un registro de auditoría con:

- Tipo de operación.
- SKU del producto.
- Descripción del movimiento.
- Fecha y hora del registro.

Posteriormente se elimina el producto con SKU `1008`, generando automáticamente un nuevo registro dentro de la bitácora.

## Pruebas realizadas

### Registro automático de inserciones

Cada producto agregado al inventario genera automáticamente un movimiento de auditoría.

```text
INSERT | SKU: 1001 | Producto "Monitor 1" agregado al inventario.
```

### Registro de eliminación

Al eliminar el SKU `1008`, la operación también queda registrada.

```text
DELETE | SKU: 1008 | Producto "Monitor 8" eliminado del inventario.
```

### Historial cronológico

El historial muestra primero los movimientos más antiguos y termina con los más recientes.

```text
INSERT
INSERT
...
DELETE
```

### Historial inverso

La lista doblemente enlazada permite recorrer los movimientos desde el último registro hacia el primero.

```text
DELETE
...
INSERT
```

## Comparación técnica: lista simple vs. lista doblemente enlazada

| Característica | Lista simplemente enlazada | Lista doblemente enlazada |
|---|---|---|
| Referencia siguiente | Sí | Sí |
| Referencia anterior | No | Sí |
| Recorrido inverso | No | Sí |
| Inserción | O(1) al inicio | O(1) al inicio |
| Eliminación | O(n) | O(n) |
| Memoria por nodo | Menor | Mayor |
| Flexibilidad de recorrido | Un solo sentido | Ambos sentidos |

### Uso de memoria

La lista doblemente enlazada requiere una referencia adicional por cada nodo para mantener el enlace hacia el nodo anterior. Esto incrementa ligeramente el consumo de memoria respecto a la lista simplemente enlazada, pero permite recorrer la estructura en ambos sentidos sin reconstruir el recorrido.

### Ventajas de la lista doblemente enlazada

- Recorrido en ambos sentidos.
- Facilita la navegación desde el último elemento.
- Mantiene un historial cronológico e inverso.
- Mejora la flexibilidad para futuras operaciones de auditoría.

### Desventajas de la lista doblemente enlazada

- Mayor consumo de memoria por nodo.
- Mayor complejidad al actualizar referencias.
- Requiere mantener sincronizados los enlaces `Anterior` y `Siguiente`.

## Resultados obtenidos

```text
FASTCART BACKEND CORE - FASE 3

Total de productos: 15

=== HISTORIAL DE AUDITORÍA ===
INSERT ...
INSERT ...
DELETE ...

=== HISTORIAL DE AUDITORÍA (INVERSO) ===
DELETE ...
INSERT ...
INSERT ...
```

Las pruebas demostraron que todos los movimientos del inventario quedan registrados automáticamente y pueden consultarse tanto en orden cronológico como en orden inverso, validando el funcionamiento de la lista doblemente enlazada.

## Ejecutar el proyecto

Abrir una terminal dentro de la carpeta de la Fase 3 y ejecutar:

```bash
dotnet run
```

## Conclusión

Durante esta fase fue posible comprender el funcionamiento de una lista doblemente enlazada y las ventajas que ofrece respecto a una lista simplemente enlazada. La incorporación de referencias tanto al nodo siguiente como al anterior permitió implementar un historial de auditoría que puede consultarse en ambos sentidos sin necesidad de reorganizar los datos.

La integración del servicio de auditoría con el inventario mediante inyección de dependencias permitió registrar automáticamente cada inserción y eliminación realizada sobre los productos, manteniendo separadas las responsabilidades de cada componente. Además, el recorrido inverso demostró la utilidad práctica de esta estructura para consultar información histórica de manera eficiente.

Esta implementación fortalece la arquitectura del proyecto y establece una base sólida para incorporar en futuras fases nuevas funcionalidades relacionadas con el seguimiento, control y administración del catálogo de productos.