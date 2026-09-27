# MuniTrack API

Backend .NET 8 para la gestión municipal de ciudadanos, operadores, áreas e incidencias.

## Proyectos

- `Domain`: entidades, enums y contratos de persistencia.
- `Application`: DTO, reglas de negocio y casos de uso.
- `Infrastructure`: Entity Framework, SQLite, JWT, BCrypt y Georef.
- `MuniTrack-API`: controladores, autorización, CORS, errores y health checks.
- `Application.Tests`, `Infrastructure.Tests` y `Web.Tests`: pruebas unitarias, de infraestructura e integración.

## Preparación local

Los secretos y los datos iniciales del SysAdmin no se guardan en Git. Seguí la guía
[`docs/CONFIGURACION_LOCAL.md`](docs/CONFIGURACION_LOCAL.md) antes de iniciar la API.

```powershell
dotnet restore MuniTrack-API.sln
dotnet build MuniTrack-API.sln --configuration Release
dotnet test MuniTrack-API.sln --configuration Release
dotnet run --project MuniTrack-API/00-MuniTrackAPI.csproj
```

Swagger queda disponible en `http://localhost:5216/swagger` y el health check en
`http://localhost:5216/health`.

## Documentación

- [`docs/CONFIGURACION_LOCAL.md`](docs/CONFIGURACION_LOCAL.md): secretos y primer inicio.
- [`docs/GUIA_AZURE_DEVOPS.md`](docs/GUIA_AZURE_DEVOPS.md): creación manual y despliegue.
- [`docs/GUIA_COLOQUIO_BACKEND.md`](docs/GUIA_COLOQUIO_BACKEND.md): explicación técnica y temas para rendir.
