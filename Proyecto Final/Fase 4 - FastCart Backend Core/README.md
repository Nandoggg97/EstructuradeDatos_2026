# Proyecto Final - Fase 4 - Cola y Pila Dinámicas

## Nombre

Fernando Carrillo Rodriguez

## Matrícula

333007334

## Descripción

Este proyecto corresponde a la cuarta fase del proyecto final de la materia Estructura de Datos. En esta etapa se incorporaron dos nuevas estructuras dinámicas desarrolladas manualmente en C#: una cola enlazada para administrar el despacho de pedidos siguiendo el principio FIFO (First In, First Out) y una pila enlazada para gestionar devoluciones utilizando el principio LIFO (Last In, First Out).

Ambas estructuras fueron integradas con el catálogo de productos y con la bitácora de auditoría implementados en las fases anteriores. Cada despacho descuenta automáticamente el inventario disponible y registra la operación en la bitácora, mientras que cada devolución reintegra el stock correspondiente y genera un nuevo registro de auditoría.

Además, se desarrolló un menú interactivo que integra todas las funcionalidades implementadas desde la Fase 1 hasta la Fase 4, permitiendo administrar el catálogo, consultar la bitácora y operar el sistema completo desde una única interfaz de consola.

## Tecnologías utilizadas

- C#
- .NET
- Visual Studio Code
- Git
- GitHub

## Estructura del proyecto

- `Models/Pedido.cs`
  - Representa la información de cada pedido registrado.
  - Contiene el identificador, SKU, cantidad solicitada y nombre del cliente.

- `Models/Devolucion.cs`
  - Representa una devolución registrada por el sistema.
  - Almacena el identificador, SKU, cantidad devuelta y motivo.

- `Models/NodoCola.cs`
  - Representa cada nodo de la cola dinámica.
  - Mantiene una referencia al siguiente pedido pendiente.

- `Models/NodoPila.cs`
  - Representa cada nodo de la pila dinámica.
  - Mantiene una referencia al siguiente elemento de la pila.

- `Services/ColaDespacho.cs`
  - Administra la cola dinámica de pedidos.
  - Permite registrar pedidos, despacharlos y consultar el estado de la cola.

- `Services/PilaDevoluciones.cs`
  - Administra la pila dinámica de devoluciones.
  - Permite registrar devoluciones, procesarlas y reintegrar el inventario.

- `Program.cs`
  - Integra todas las funcionalidades del proyecto mediante un menú interactivo.
  - Permite ejecutar las operaciones correspondientes a las cuatro fases del proyecto.

## Funcionalidades implementadas

- Implementación manual de una cola dinámica mediante nodos enlazados.
- Implementación manual de una pila dinámica mediante nodos enlazados.
- Registro de nuevos pedidos.
- Despacho de pedidos utilizando FIFO.
- Registro de devoluciones utilizando LIFO.
- Reintegración automática del inventario.
- Validación de stock disponible antes del despacho.
- Registro automático de operaciones exitosas y fallidas en la bitácora.
- Consulta del estado actual de la cola y la pila.
- Integración completa mediante un menú interactivo.
- Comentarios XML en métodos y propiedades públicas.

## Valores de prueba

Durante la ejecución del programa se generan automáticamente 15 productos con las mismas características utilizadas en las fases anteriores.

Posteriormente el usuario puede:

- Registrar nuevos pedidos.
- Despachar pedidos.
- Registrar devoluciones.
- Procesar devoluciones.
- Consultar el estado de la cola.
- Consultar el estado de la pila.
- Verificar la actualización automática del inventario.
- Consultar la bitácora de auditoría.

## Pruebas realizadas

### Registro de pedidos

Cada pedido registrado se agrega automáticamente al final de la cola.

```text
[COLA] Pedido #1 (SKU: 1008) encolado.
```

### Despacho de pedidos

El sistema procesa siempre el pedido más antiguo y descuenta automáticamente el stock del inventario.

```text
[COLA] Pedido #1 despachado.
Stock restante: 55
```

### Registro de devoluciones

Cada devolución se almacena en la cima de la pila.

```text
[PILA] Devolución #1 registrada.
```

### Procesamiento de devoluciones

Al procesar la devolución más reciente, el inventario recupera automáticamente las unidades correspondientes.

```text
[PILA] Devolución procesada.
Stock actualizado: 57
```

### Consulta del estado

El sistema muestra la cantidad de pedidos pendientes y devoluciones registradas.

```text
Pedidos pendientes: 1
Devoluciones pendientes: 0
```

## Comparación técnica: cola vs. pila

| Característica | Cola (FIFO) | Pila (LIFO) |
|---|---|---|
| Orden de procesamiento | Primero en entrar | Último en entrar |
| Inserción | Al final | En la cima |
| Eliminación | Desde el frente | Desde la cima |
| Aplicación | Despacho de pedidos | Gestión de devoluciones |
| Complejidad Push/Enqueue | O(1) | O(1) |
| Complejidad Pop/Dequeue | O(1) | O(1) |

### Uso de memoria

Tanto la cola como la pila fueron implementadas mediante listas enlazadas dinámicas, por lo que únicamente reservan memoria para los elementos almacenados en cada momento. Esto evita desperdiciar espacio y permite que ambas estructuras crezcan o disminuyan dinámicamente según las necesidades del sistema.

### Ventajas

- Crecimiento dinámico de las estructuras.
- Operaciones de inserción y eliminación en tiempo constante O(1).
- Integración automática con el inventario.
- Registro de auditoría completamente automatizado.
- Menú unificado para todas las funcionalidades del proyecto.

### Desventajas

- Mayor complejidad respecto al uso de colecciones nativas.
- Requiere administrar correctamente las referencias entre nodos.
- El manejo manual de memoria lógica incrementa la posibilidad de errores durante la implementación.

## Resultados obtenidos

```text
FASTCART BACKEND CORE - FASE 4

✓ Registro de pedidos
✓ Despacho FIFO
✓ Registro de devoluciones
✓ Procesamiento LIFO
✓ Actualización automática del inventario
✓ Registro en bitácora
✓ Menú interactivo completamente funcional
```

Las pruebas realizadas demostraron el correcto funcionamiento de las estructuras dinámicas implementadas. La cola procesa los pedidos respetando el orden de llegada, mientras que la pila administra correctamente las devoluciones más recientes. Ambas estructuras permanecen integradas con el inventario y la bitácora, permitiendo mantener actualizado el estado del sistema en todo momento.

## Ejecutar el proyecto

Abrir una terminal dentro de la carpeta de la Fase 4 y ejecutar:

```bash
dotnet run
```

## Conclusión

Durante esta fase fue posible implementar dos de las estructuras dinámicas más utilizadas en el desarrollo de software: la cola y la pila. Ambas permitieron representar procesos reales dentro de un sistema logístico, como el despacho de pedidos respetando el orden de llegada y el procesamiento de devoluciones comenzando por la más reciente.

La integración con el inventario y la bitácora permitió que cada operación modificara automáticamente el estado del sistema y quedara registrada para su posterior consulta. Además, la incorporación de un menú interactivo consolidó todas las funcionalidades desarrolladas a lo largo del proyecto, dando como resultado una aplicación más completa, organizada y cercana al funcionamiento de un sistema empresarial.

Esta fase representa la integración final de las estructuras de datos estudiadas durante el curso y demuestra cómo pueden combinarse para resolver problemas reales mediante una arquitectura modular, reutilizable y escalable.