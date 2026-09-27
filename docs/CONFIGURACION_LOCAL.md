# Configuración local segura

## 1. Guardar el secreto JWT

Ejecutá estos comandos desde la raíz de `MuniTrack-API`. Reemplazá los valores de ejemplo con tus datos. La clave JWT debe ser aleatoria y tener al menos 32 caracteres.

```powershell
dotnet user-secrets set "Authentication:SecretForKey" "UNA-CLAVE-ALEATORIA-DE-MAS-DE-32-CARACTERES" --project MuniTrack-API/00-MuniTrackAPI.csproj
dotnet user-secrets set "SysAdmin:NLegajo" "TU_LEGAJO" --project MuniTrack-API/00-MuniTrackAPI.csproj
dotnet user-secrets set "SysAdmin:Dni" "TU_DNI" --project MuniTrack-API/00-MuniTrackAPI.csproj
dotnet user-secrets set "SysAdmin:Name" "Evelyn" --project MuniTrack-API/00-MuniTrackAPI.csproj
dotnet user-secrets set "SysAdmin:LastName" "TU_APELLIDO" --project MuniTrack-API/00-MuniTrackAPI.csproj
dotnet user-secrets set "SysAdmin:Email" "TU_EMAIL" --project MuniTrack-API/00-MuniTrackAPI.csproj
dotnet user-secrets set "SysAdmin:Phone" "TU_TELEFONO" --project MuniTrack-API/00-MuniTrackAPI.csproj
dotnet user-secrets set "SysAdmin:Password" "UNA-CONTRASEÑA-DE-8-O-MAS-CARACTERES" --project MuniTrack-API/00-MuniTrackAPI.csproj
```

Los valores se guardan fuera del repositorio. Para comprobar solamente los nombres configurados:

```powershell
dotnet user-secrets list --project MuniTrack-API/00-MuniTrackAPI.csproj
```

No copies el resultado a Git ni a capturas públicas.

## 2. Crear la base e iniciar

```powershell
dotnet run --project MuniTrack-API/00-MuniTrackAPI.csproj
```

Al iniciar por primera vez, la aplicación:

1. crea `MuniTrack.db` mediante la migración;
2. crea un único SysAdmin si todavía no existe;
3. almacena su contraseña como hash BCrypt;
4. publica Swagger en `http://localhost:5216/swagger`.

## 3. Conectar el frontend

El archivo `.env` local del frontend debe contener:

```text
VITE_API_URL=http://localhost:5216
```

El origen `http://localhost:5173` ya está habilitado por CORS para desarrollo.

## 4. Base anterior

La base previa a la migración se respaldó fuera del repositorio en:

```text
C:\Users\canto\Documents\Programación\MuniTrack\backups\backend-pre-clean-2026-09-27\MuniTrack.db
```

Los archivos SQLite se ignoran en Git. Si necesitás recuperar información, trabajá sobre una copia del respaldo, no sobre el original.
