# CarritoIngenieriaSoftware

Demo frontend de carrito de ventas para ejercicio de flujo Git profesional.

## Alcance actual

- Proyecto minimo con una sola aplicacion Web (Razor Pages + JavaScript vanilla).
- Catalogo estatico de 4 productos.
- Carrito en memoria (sin backend ni base de datos).
- Moneda en quetzales (`Q`).
- Resumen de compra con:
- Subtotal
- Impuestos (12%)
- Envio fijo (Q40)
- Total

## Ejecucion local

Desde la raiz del repositorio:

```bash
dotnet restore
dotnet build
dotnet run --project src/CarritoIngenieriaSoftware.Web
```

La configuracion de lanzamiento abre por defecto en:

- `http://localhost:5050/`

## Validacion manual

1. Abrir `http://localhost:5050/`.
2. Verificar que se muestran 4 tarjetas de productos.
3. Agregar productos y comprobar actualizacion de subtotal, impuestos, envio y total.
4. Probar `Quitar` y `Vaciar carrito`.

## Evidencia de Git

```bash
git log --oneline --graph --decorate --all
```
