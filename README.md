# MuniTrack API

API .NET 8 para gestionar ciudadanos, operadores, áreas e incidencias.

## Estructura

- `Domain`: entidades y contratos de repositorios.
- `Application`: DTO y servicios.
- `Infrastructure`: Entity Framework, SQLite, autenticación y cliente Georef.
- `MuniTrack-API`: controladores y configuración de la API.

## Configuración local

En Visual Studio, iniciá el proyecto `00-MuniTrackAPI` con Play. Los perfiles locales usan `Development` y toman la configuración JWT de `appsettings.json` por defecto. La API aplica las migraciones y carga la cuenta de prueba definida en `MuniDbContext.cs` cuando la base no tiene un SysAdmin y no se configuró otro legajo inicial. Si ya existe un SysAdmin, se usa esa cuenta.

- Legajo de prueba: `900001`.
- Contraseña de prueba: `MuniTrack-Local!`.

Fuera de `Development`, configurá una clave JWT distinta de la local, de al menos 32 caracteres, y los datos del SysAdmin inicial con la configuración del entorno. Estas son las claves:

```text
Authentication:SecretForKey
SysAdmin:NLegajo
SysAdmin:Dni
SysAdmin:Name
SysAdmin:LastName
SysAdmin:Email
SysAdmin:Phone
SysAdmin:Password
```

Para iniciar desde la terminal:

```powershell
dotnet restore MuniTrack-API.sln
dotnet build MuniTrack-API.sln
dotnet run --project MuniTrack-API/00-MuniTrackAPI.csproj
```

Swagger: `http://localhost:5216/swagger`. El frontend local debe usar `VITE_API_URL=http://localhost:5216`.
