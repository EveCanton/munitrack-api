# Guía manual de Azure y Azure DevOps

Esta guía no ejecuta acciones en tu cuenta. Todos los recursos se crean manualmente desde los portales de Azure y Azure DevOps.

## 1. Crear los recursos en Azure

1. Ingresá a [Azure Portal](https://portal.azure.com/).
2. Creá un Resource Group llamado `rg-munitrack-academic`.
3. Dentro del grupo, creá un **Web App** con estas opciones:
   - Publicación: `Code`.
   - Runtime stack: `.NET 8 (LTS)`.
   - Sistema operativo: `Linux`.
   - Nombre sugerido: `munitrack-api-evecanton`.
   - Región: la misma para todos los recursos; elegí una cercana con disponibilidad.
   - App Service Plan: uno nuevo en nivel `Free F1`.
4. Si el nombre ya existe, agregá un sufijo corto, por ejemplo `munitrack-api-evecanton-ar`.
5. Si F1 no está disponible en la región elegida, probá otra región. Usá B1 solamente si aceptás que sea facturable.
6. Activá Application Insights durante la creación o crealo después dentro del mismo Resource Group.

El plan debe permanecer con **una sola instancia**. SQLite no es apropiado para varias instancias escribiendo al mismo tiempo.

## 2. Configurar variables y secretos del Web App

En el Web App abrí **Settings → Environment variables** y agregá:

| Nombre | Valor |
|---|---|
| `ConnectionStrings__MuniAPIDBConnectionString` | `Data Source=/home/data/MuniTrack.db` |
| `Authentication__Issuer` | `https://NOMBRE-DEL-WEBAPP.azurewebsites.net` |
| `Authentication__Audience` | `MuniTrack.Web` |
| `Authentication__SecretForKey` | Clave aleatoria de 32 caracteres o más |
| `Authentication__ExpirationMinutes` | `60` |
| `SysAdmin__Enabled` | `true` |
| `SysAdmin__NLegajo` | Tu legajo |
| `SysAdmin__Dni` | Tu DNI |
| `SysAdmin__Name` | `Evelyn` |
| `SysAdmin__LastName` | Tu apellido |
| `SysAdmin__Email` | Tu email |
| `SysAdmin__Phone` | Tu teléfono |
| `SysAdmin__Password` | Contraseña inicial segura |
| `Cors__AllowedOrigins__0` | URL final del frontend, sin `/` al final |

Application Insights agrega automáticamente `APPLICATIONINSIGHTS_CONNECTION_STRING`. No copies estos secretos a `appsettings.json`, al YAML ni a GitHub.

Guardá los cambios y reiniciá el Web App. La carpeta `/home` es persistente en App Service; allí quedarán la base y hasta cinco respaldos automáticos previos a migraciones.

## 3. Crear el proyecto de Azure DevOps

1. Ingresá a [Azure DevOps](https://dev.azure.com/).
2. Creá una organización si todavía no tenés una.
3. Creá un proyecto llamado `MuniTrack`.
4. Cuando el fork personal esté listo, importalo o vinculalo en **Repos**.
5. Confirmá que `azure-pipelines.yml` esté en la raíz del repositorio.

## 4. Crear la conexión con Azure

1. Abrí **Project settings → Service connections**.
2. Elegí **New service connection → Azure Resource Manager**.
3. Usá la creación automática si tu cuenta tiene permisos.
4. Limitá el alcance al Resource Group `rg-munitrack-academic`.
5. Asignale un nombre claro, por ejemplo `sc-munitrack-academic`.
6. Habilitá el uso para el pipeline cuando Azure DevOps lo solicite.

La conexión permite desplegar, pero los secretos de la aplicación siguen almacenados en App Service.

## 5. Crear el pipeline

1. Abrí **Pipelines → New pipeline**.
2. Seleccioná el repositorio de MuniTrack.
3. Elegí **Existing Azure Pipelines YAML file**.
4. Indicá `/azure-pipelines.yml`.
5. Antes de ejecutarlo, reemplazá o sobrescribí estas variables:
   - `azureServiceConnection`: nombre de la conexión, por ejemplo `sc-munitrack-academic`.
   - `webAppName`: nombre real del Web App.
6. Guardá y ejecutá el pipeline.

Comportamiento esperado:

- En un pull request: restaura, compila y ejecuta pruebas; no despliega.
- En `master`: además publica el artefacto, despliega la API y consulta `/health`.
- Si falla la compilación, una prueba o `/health`, la ejecución queda fallida.

## 6. Verificación posterior

1. Abrí `https://NOMBRE-DEL-WEBAPP.azurewebsites.net/health`.
2. Debe responder HTTP `200` y mostrar el estado `Healthy`.
3. Revisá **Application Insights → Live Metrics** para confirmar solicitudes.
4. Probá el login del SysAdmin con Postman o con el frontend.
5. Verificá que `/api/operators` sin token responda `401`.
6. Configurá el frontend con la URL HTTPS de la API.

Swagger solo se habilita en desarrollo. En Azure se valida mediante el frontend, Postman o los endpoints conocidos.

## 7. Recuperación y límites de SQLite

- Antes de una migración, la aplicación copia la base en `/home/data/backups`.
- Conserva los cinco respaldos más recientes.
- Para recuperar, detené la aplicación, descargá primero la base actual y restaurá una copia conocida.
- No aumentes la cantidad de instancias mientras se use SQLite.
- Para una aplicación productiva con escala real, la evolución natural es Azure SQL o PostgreSQL.
- En F1 no hay slots de despliegue. Para volver atrás, volvé a ejecutar el pipeline sobre un commit anterior estable.

## 8. Lista de control

- [ ] Resource Group creado.
- [ ] Web App Linux .NET 8 creado.
- [ ] Plan F1 y una sola instancia confirmados.
- [ ] Application Insights conectado.
- [ ] Secretos y CORS cargados en Environment variables.
- [ ] Conexión de servicio limitada al Resource Group.
- [ ] Variables del pipeline configuradas.
- [ ] Pipeline de pull request sin despliegue verificado.
- [ ] Pipeline de `master` desplegado.
- [ ] `/health` responde `200`.
- [ ] Login y permisos probados desde el frontend.

Referencias oficiales: [despliegue de App Service con Azure Pipelines](https://learn.microsoft.com/azure/app-service/deploy-azure-pipelines), [configuración de App Service](https://learn.microsoft.com/azure/app-service/configure-common) y [health checks de ASP.NET Core](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks).
