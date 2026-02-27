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

- API: `GET http://localhost:5000/api/system-info`
- UI: `GET http://localhost:5000/`

Nota: el puerto puede variar según tu entorno de ASP.NET Core.
