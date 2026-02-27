# CarritoIngenieriaSoftware

Base inicial del proyecto con arquitectura DDD en 4 capas:

- `Domain`: entidades y reglas del dominio.
- `Application`: casos de uso, contratos y servicios de aplicación.
- `Infrastructure`: persistencia (`DbContext`) e implementaciones técnicas.
- `Web`: host ASP.NET Core con Razor Pages y endpoints JSON (`/api`).

## Arquitectura y regla de dependencias

La dirección de dependencias es estricta:

- `Domain` no depende de otras capas.
- `Application` depende de `Domain`.
- `Infrastructure` depende de `Application` y `Domain`.
- `Web` depende de `Application` e `Infrastructure`.

## Convención de API

Los endpoints bajo `/api` devuelven JSON plano (sin envoltorios tipo `data/success/errors`).

## Ejecución local

Desde la raíz del repositorio:

```bash
dotnet restore
dotnet build
dotnet run --project src/CarritoIngenieriaSoftware.Web
```

Pruebas manuales:

- API: `GET http://localhost:5050/api/system-info`
- UI: `GET http://localhost:5050/`

Nota: el puerto puede variar según tu entorno de ASP.NET Core.

## Fase 2 - Frontend Shell

La interfaz principal (`/`) ahora funciona como un cascaron de tienda para demostracion:

- Catalogo de 4 productos estaticos.
- Carrito manejado en memoria con JavaScript (sin backend ni base de datos).
- Acciones de agregar, quitar y vaciar carrito.
- Calculo de subtotal, impuestos (12%), envio (Q40) y total.

### Validacion manual de la interfaz

1. Ejecutar `dotnet run --project src/CarritoIngenieriaSoftware.Web`
2. Abrir `http://localhost:5050/`
3. Verificar que:
- Se muestran 4 tarjetas de productos.
- Al agregar productos se actualizan subtotal/impuestos/envio/total.
- El boton `Vaciar carrito` limpia todos los items.

### Evidencia de flujo Git

Para mostrar historial de ramas, merges y versionado:

```bash
git log --oneline --graph --decorate --all
```
