# Documentacion del Proyecto: Carrito de Ventas Demo

## 1. Descripcion del proyecto

Este sistema es una demo web de carrito de ventas enfocada en interaccion de usuario en una sola pantalla.

El objetivo academico del proyecto es servir como evidencia practica para el ejercicio de flujo Git profesional (ramas, commits convencionales y versionado).

Tecnologias usadas actualmente:

- ASP.NET Core con Razor Pages.
- JavaScript vanilla para la logica de carrito.
- Estado en memoria del navegador (sin persistencia en servidor).

## 2. Justificacion

Se eligio una solucion simple sin backend funcional porque el objetivo principal es demostrar una entrega completa, clara y evaluable en poco tiempo.

Ventajas de esta decision:

- Rapidez de desarrollo para una demostracion academica.
- Claridad funcional del flujo de compra.
- Menor complejidad tecnica y menos puntos de falla.
- Facilidad para explicar alcance, limitaciones y resultados.

## 3. Alcance

En alcance:

- Catalogo estatico de 4 productos.
- Agregar productos al carrito.
- Quitar productos del carrito.
- Vaciar carrito completo.
- Calculo de subtotal, impuestos (IVA 12 por ciento), envio fijo (Q40) y total.
- Visualizacion del resumen de compra en tiempo real.

Fuera de alcance:

- Autenticacion y autorizacion.
- Base de datos.
- Pagos reales.
- Modulo de administracion.
- Persistencia de carrito entre sesiones.

## 4. Entidades actuales del sistema

| Entidad | Proposito | Atributos clave |
| --- | --- | --- |
| Producto | Representa un articulo del catalogo mostrado al usuario. | `id`, `name`, `description`, `price` |
| ItemCarrito | Representa un producto agregado al carrito con su cantidad. | `idProducto`, `name`, `price`, `quantity` |
| Carrito | Agrupa los items seleccionados por el usuario. | Coleccion de `ItemCarrito` |
| ResumenCompra | Resume los montos calculados para mostrar al usuario. | `subtotal`, `impuestos`, `envio`, `total` |

Reglas de negocio actuales:

- IVA = 12 por ciento del subtotal.
- Envio = Q40 cuando el carrito tiene al menos un item.
- Total = subtotal + impuestos + envio.

### 4.1 Diagrama de entidades (Mermaid)

```mermaid
erDiagram
    PRODUCTO {
        string id
        string name
        string description
        decimal price
    }

    ITEM_CARRITO {
        string idProducto
        string name
        decimal price
        int quantity
    }

    CARRITO {
        string id
    }

    RESUMEN_COMPRA {
        decimal subtotal
        decimal impuestos
        decimal envio
        decimal total
    }

    PRODUCTO ||--o{ ITEM_CARRITO : referencia
    CARRITO ||--o{ ITEM_CARRITO : contiene
    CARRITO ||--|| RESUMEN_COMPRA : calcula
```

## 5. Casos de uso

Actor: `Cliente/Usuario`

### 5.1 Diagrama de casos de uso (Mermaid)

```mermaid
flowchart LR
    A["Cliente/Usuario"]
    UC1(("CU-01 Ver catalogo"))
    UC2(("CU-02 Agregar producto al carrito"))
    UC3(("CU-03 Quitar producto del carrito"))
    UC4(("CU-04 Vaciar carrito"))
    UC5(("CU-05 Visualizar resumen de compra"))

    A --> UC1
    A --> UC2
    A --> UC3
    A --> UC4
    A --> UC5
```

### CU-01 Ver catalogo

- Objetivo: visualizar los productos disponibles para compra.
- Precondiciones: la pagina principal carga correctamente.
- Flujo principal:
1. El usuario abre la pagina principal.
2. El sistema renderiza las 4 tarjetas de producto.
3. El usuario observa nombre, descripcion y precio de cada producto.
- Resultado esperado: el catalogo queda visible y listo para interactuar.

### CU-02 Agregar producto al carrito

- Objetivo: incorporar un producto al carrito.
- Precondiciones: catalogo visible y boton `Agregar al carrito` disponible.
- Flujo principal:
1. El usuario hace clic en `Agregar al carrito` de un producto.
2. El sistema agrega el item al carrito o incrementa su cantidad.
3. El sistema recalcula subtotal, impuestos, envio y total.
4. El sistema actualiza la vista del carrito.
- Resultado esperado: el producto queda reflejado en el carrito con montos actualizados.

### CU-03 Quitar producto del carrito

- Objetivo: eliminar un item especifico del carrito.
- Precondiciones: existe al menos un item en el carrito.
- Flujo principal:
1. El usuario hace clic en `Quitar` sobre un item.
2. El sistema elimina ese item del carrito.
3. El sistema recalcula subtotal, impuestos, envio y total.
4. El sistema actualiza la vista del carrito.
- Resultado esperado: el item desaparece y el resumen refleja el nuevo estado.

### CU-04 Vaciar carrito

- Objetivo: eliminar todos los items del carrito en una sola accion.
- Precondiciones: existe al menos un item en el carrito.
- Flujo principal:
1. El usuario hace clic en `Vaciar carrito`.
2. El sistema limpia la coleccion del carrito.
3. El sistema reinicia los montos del resumen.
4. El sistema muestra el estado vacio.
- Resultado esperado: carrito vacio con subtotal/impuestos/envio/total en Q0.00.

### CU-05 Visualizar resumen de compra

- Objetivo: consultar el desglose de montos antes de compra.
- Precondiciones: pagina cargada; puede haber carrito vacio o con items.
- Flujo principal:
1. El usuario revisa el bloque de resumen.
2. El sistema presenta `Subtotal`, `Impuestos (12%)`, `Envio` y `Total`.
3. Ante cualquier cambio del carrito, el sistema recalcula y actualiza el resumen.
- Resultado esperado: el usuario ve montos consistentes con su seleccion actual.

## 6. Diagrama de flujo del sistema (Mermaid)

```mermaid
flowchart TD
    A["Inicio"] --> B["Cargar pagina principal"]
    B --> C["Renderizar catalogo y carrito vacio"]
    C --> D{"Accion del usuario"}

    D -->|"Agregar"| E["Agregar producto o aumentar cantidad"]
    D -->|"Quitar"| F["Eliminar item del carrito"]
    D -->|"Vaciar"| G["Limpiar carrito completo"]
    D -->|"Sin accion"| H["Mantener estado actual"]

    E --> I["Recalcular subtotal, impuestos, envio y total"]
    F --> I
    G --> I
    H --> J["Mostrar resumen actualizado"]
    I --> J

    J --> K{"Desea realizar otra accion?"}
    K -->|"Si"| D
    K -->|"No"| L["Fin"]
```

## 7. Limitaciones y supuestos

- El estado del carrito no es persistente; se pierde al recargar la pagina.
- El catalogo es estatico (no editable en tiempo real).
- No existe integracion con pasarela de pago.
- No existe integracion con proveedor real de envios.
- Los calculos de precios son demostrativos para fines academicos.

## 8. Criterios de aceptacion de la documentacion

- Debe reflejar exactamente el comportamiento actual del sistema.
- No debe describir componentes eliminados (backend/capas DDD).
- Debe incluir alcance, justificacion, descripcion, entidades, casos de uso y diagramas Mermaid.
- Debe ser legible para evaluacion academica y trazable con el codigo actual.
