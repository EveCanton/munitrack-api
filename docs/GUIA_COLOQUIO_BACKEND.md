# Guía para explicar y defender el backend de MuniTrack

## 1. Qué se cambió y por qué

### Protección inicial

- Se creó la rama local `codex/backend-completion`.
- Los cambios que ya existían quedaron guardados en un commit independiente.
- La base anterior se copió fuera del repositorio antes de reemplazar el esquema.
- Git dejó de versionar `*.db`, `*.db-shm` y `*.db-wal` porque son datos locales, no código fuente.
- Los secretos JWT y del SysAdmin ya no están en `appsettings.json`.

Idea para el coloquio: **el repositorio debe permitir reconstruir la aplicación, pero no debe publicar bases locales ni credenciales**.

### Clean Architecture

La dirección de dependencias es:

```text
API → Application → Domain
API → Infrastructure → Application/Domain
```

- `Domain` contiene el modelo central y los contratos de repositorio. No conoce HTTP, SQLite ni JWT.
- `Application` implementa casos de uso con DTO y reglas de negocio. Depende de abstracciones.
- `Infrastructure` resuelve esas abstracciones con Entity Framework, BCrypt, JWT y Georef.
- `MuniTrack-API` configura dependencias y traduce HTTP a llamadas de aplicación.

No se usaron MediatR, AutoMapper, CQRS ni Identity porque el objetivo académico puede resolverse claramente con servicios, inyección de dependencias y mapeos explícitos.

### Modelo de datos

- `Citizen`, `Operator` y `Area` tienen una relación uno-a-muchos con `Incidence`.
- La incidencia guarda las claves `citizenDni`, `operatorNLegajo` y `areaId`.
- `Address` reemplaza al nombre incorrecto `Adress`.
- Los enums `IncidenceType` e `IncidenceState` están en los archivos correctos.
- Todos los módulos utilizan `isDeleted` para baja lógica.
- Los filtros globales de Entity Framework excluyen automáticamente registros dados de baja.
- DNI, legajo, email y nombre de área tienen restricciones únicas donde corresponde.
- Los enums se almacenan y exponen como texto, lo que vuelve la base y el JSON más legibles.

### DTO y asincronía

Los controladores nunca devuelven entidades de Entity Framework. Devuelven DTO sin hashes ni propiedades internas.

Todas las operaciones de entrada/salida utilizan:

```text
Task + async/await + CancellationToken
```

El token de cancelación permite abandonar una consulta si el cliente cierra la conexión. Esto evita seguir consumiendo recursos para una respuesta que nadie recibirá.

## 2. Flujo de una petición

Ejemplo: crear un ciudadano.

```text
React
  → POST /api/citizens
  → CitizensController
  → CitizenService
  → ICitizenRepository
  → CitizenRepository
  → Entity Framework / SQLite
  → CitizenDto + contraseña temporal
  → respuesta HTTP 201
```

Responsabilidad de cada parte:

1. React valida la experiencia del usuario.
2. ASP.NET valida nuevamente el DTO; nunca se confía solo en el frontend.
3. El controlador traduce HTTP, pero no contiene reglas de negocio.
4. El servicio comprueba duplicados, genera la contraseña y pide hashearla.
5. El repositorio persiste la entidad.
6. La respuesta devuelve datos seguros; nunca devuelve `passwordHash`.

## 3. Autenticación y autorización

### Contraseñas

BCrypt aplica hash con salt. No es cifrado reversible: al iniciar sesión se verifica la contraseña contra el hash.

- Operadores: reciben una contraseña al ser creados.
- Citizens: reciben una contraseña temporal generada criptográficamente.
- La contraseña temporal se devuelve una sola vez y se persiste únicamente el hash.
- `mustChangePassword` obliga al Citizen a cambiarla.

### JWT

Al iniciar sesión:

1. se busca el usuario activo;
2. BCrypt verifica la contraseña;
3. se genera un JWT firmado;
4. el token incluye `sub`, nombre, apellido, `role` y `jti`;
5. vence a los 60 minutos.

El JWT autentica la identidad, pero las policies autorizan cada acción:

| Policy | Roles |
|---|---|
| `MunicipalAccess` | SysAdmin, OperatorElite, OperatorBasic |
| `OperatorManagement` | SysAdmin, OperatorElite |
| `CitizenAccess` | Citizen |

`OperatorBasic` puede leer la lista mínima de operadores necesaria para asignar incidencias, pero no puede crear, editar ni dar de baja operadores. El frontend tampoco le muestra el módulo administrativo.

El SysAdmin se crea una sola vez durante el arranque a partir de configuración segura y queda excluido de los casos de uso de administración.

### Protección de incidencias privadas

Citizen usa `/api/citizens/me`. El DNI se extrae del claim `sub`; nunca se acepta un DNI enviado por el Citizen para decidir de quién leer datos. La consulta de detalle combina `id` y el DNI autenticado.

## 4. HTTP, errores y CORS

La API utiliza:

- `200` para consultas y actualizaciones correctas.
- `201` para altas.
- `204` para cambios sin cuerpo y bajas lógicas.
- `400` para validaciones.
- `401` para credenciales o token inválidos.
- `403` para un usuario autenticado sin permisos.
- `404` para recursos inexistentes.
- `409` para duplicados.
- `503` cuando Georef no está disponible.

El middleware global transforma excepciones conocidas en `ProblemDetails`. Los errores inesperados se registran sin contraseñas, tokens ni cuerpos sensibles.

CORS no autentica. Solo indica qué orígenes de navegador pueden llamar a la API. Los orígenes se configuran fuera del código.

## 5. Georef y HttpClient

La API externa se consume mediante un cliente HTTP tipado:

```text
GeographyController
  → IGeographyService
  → GeorefClient
  → API oficial Georef /direcciones
```

Ventajas de `IHttpClientFactory`:

- administra correctamente la reutilización de conexiones;
- centraliza URL base, headers y políticas;
- facilita pruebas con un handler falso;
- evita crear `new HttpClient()` en cada petición.

La búsqueda limita provincia y municipio a Santa Fe y Granadero Baigorria. El frontend nunca llama directamente a Georef.

## 6. Resiliencia

Las políticas se aplican en este orden:

```text
Circuit breaker → Retry → Timeout → Georef
```

- Timeout: cada intento puede tardar como máximo 5 segundos.
- Retry: después del primer fallo se permiten tres reintentos, esperando 200 ms, 500 ms y 1 segundo.
- Circuit breaker: luego de cinco operaciones fallidas abre el circuito durante 30 segundos.
- Se consideran transitorios los errores de red, `408`, `429` y `5xx`.

El retry ayuda ante fallos breves. El circuit breaker evita insistir contra un servicio que ya sabemos que está caído. El timeout limita cuánto puede bloquear cada intento.

Si Georef no encuentra la dirección, el endpoint devuelve `404`. Si está caído, devuelve `503`. Al crear una incidencia, cualquiera de esos problemas no impide el alta: se guarda la dirección manual con `locationVerified: false`.

## 7. Persistencia, migraciones y Azure

- La migración `InitialCreate` reconstruye todo el esquema.
- Al iniciar, la API aplica migraciones pendientes.
- Antes de migrar una base existente, crea una copia.
- Conserva los cinco respaldos más recientes.
- En Azure, SQLite se ubica en `/home/data/MuniTrack.db`.
- El App Service debe usar una sola instancia.

SQLite es correcto para este proyecto académico de bajo tráfico. No es la opción indicada para múltiples instancias o alta concurrencia; en ese caso se migraría a Azure SQL o PostgreSQL.

`/health` comprueba que la API puede conectarse a SQLite. Georef no forma parte de la salud general porque una caída externa no debe retirar toda la aplicación del servicio.

## 8. CI/CD

Integración continua significa verificar cada cambio automáticamente:

```text
restore → build Release → tests → publish artifact
```

Despliegue continuo agrega:

```text
artefacto aprobado → Azure App Service → GET /health
```

Los pull requests no despliegan. Solo `master` despliega cuando compilación y pruebas pasan. Los secretos viven en Azure App Service y la conexión con Azure se limita al Resource Group.

## 9. Cómo probar

### Suite automática

```powershell
dotnet restore MuniTrack-API.sln
dotnet build MuniTrack-API.sln --configuration Release /warnaserror
dotnet test MuniTrack-API.sln --configuration Release --no-build
dotnet publish MuniTrack-API/00-MuniTrackAPI.csproj --configuration Release --no-build
```

### Prueba manual mínima

1. Configurar User Secrets.
2. Iniciar la API y abrir Swagger.
3. Iniciar sesión como SysAdmin.
4. Copiar el token en `Authorize`.
5. Crear área, operador, ciudadano e incidencia.
6. Confirmar que un duplicado devuelve `409`.
7. Dar de baja un registro y confirmar que ya no aparece.
8. Iniciar sesión como OperatorBasic y confirmar que crear operadores devuelve `403`.
9. Iniciar sesión como Citizen y confirmar que solo accede a `/me`.
10. Detener la conectividad a Georef y comprobar el guardado manual de una incidencia.

## 10. Conocimientos que debés tener para rendir

### C# y .NET

- Clases, interfaces, records, enums y modificadores de acceso.
- Inyección de dependencias y ciclos de vida Singleton/Scoped.
- `Task`, `async/await` y `CancellationToken`.
- LINQ y expresiones lambda.
- Nullable reference types.
- Options pattern y configuración por ambientes.

### Arquitectura

- Responsabilidad de Domain, Application, Infrastructure y API.
- Regla de dependencias de Clean Architecture.
- Inversión de dependencias.
- Diferencia entre entidad, DTO, servicio y repositorio.
- Por qué el controlador debe ser delgado.

### Base de datos

- Entity Framework Core y `DbContext`.
- Relaciones uno-a-muchos y claves foráneas.
- Migraciones.
- Índices únicos.
- Tracking y `AsNoTracking`.
- Filtros globales y baja lógica.
- Límites de SQLite.

### Seguridad

- Diferencia entre autenticación y autorización.
- Hash frente a cifrado.
- BCrypt y salt.
- Estructura y firma de un JWT.
- Claims, roles, policies, `401` y `403`.
- User Secrets y variables de entorno.
- CORS y por qué no reemplaza la autorización.

### HTTP y APIs

- Verbos GET, POST, PUT y DELETE.
- Códigos HTTP usados por el proyecto.
- JSON `camelCase` y serialización de enums.
- `ProblemDetails`.
- `IHttpClientFactory` y clientes tipados.
- Servicios externos, timeout, retry y circuit breaker.

### Calidad y DevOps

- Prueba unitaria, de infraestructura y de integración.
- Mocks frente a una base SQLite real en memoria o temporal.
- `WebApplicationFactory`.
- Build Release y tratamiento de warnings como errores.
- CI, CD, artefacto, service connection y health check.
- Logs, Application Insights y datos que nunca deben registrarse.

## 11. Preguntas posibles del coloquio

**¿Por qué usar interfaces para los repositorios?**  
Para que Application dependa de una abstracción y no de Entity Framework. Así puede probarse con mocks y cambiarse la persistencia sin reescribir los casos de uso.

**¿Por qué no devolver entidades?**  
Porque contienen detalles internos y relaciones que no forman parte del contrato público. Un DTO evita filtrar hashes, ciclos de serialización y acoplamiento con la base.

**¿Qué diferencia hay entre 401 y 403?**  
401 significa que no se pudo autenticar una identidad válida. 403 significa que la identidad es válida, pero no tiene permiso para esa acción.

**¿Por qué un JWT vence?**  
Porque si se roba, su utilidad queda limitada en el tiempo. La firma garantiza integridad, no vuelve secreto el contenido.

**¿Por qué BCrypt y no SHA-256?**  
BCrypt está diseñado para contraseñas, incorpora salt y un costo de trabajo que encarece ataques de fuerza bruta.

**¿Qué problema resuelve un circuit breaker?**  
Evita seguir enviando solicitudes a una dependencia que falla repetidamente, reduciendo latencia y uso de recursos mientras se recupera.

**¿Por qué no se reintenta un 400 o un 404?**  
Porque no suelen ser fallos transitorios. Repetir exactamente la misma solicitud no corrige datos inválidos ni crea un recurso inexistente.

**¿Por qué Georef no está en `/health`?**  
Porque MuniTrack todavía puede trabajar y guardar una dirección manual. Marcar toda la API como caída sería incorrecto.

**¿Qué hace la baja lógica?**  
Marca un registro como eliminado sin borrarlo físicamente. Conserva trazabilidad y relaciones históricas.

**¿Qué limitación tiene SQLite en Azure?**  
No permite escalar horizontalmente de forma segura para escrituras concurrentes. Por eso se usa una instancia y una ruta persistente; una solución de mayor escala usaría un motor servidor.

**¿Qué garantiza el pipeline?**  
Que no se despliega una revisión que no restaura, compila o supera las pruebas. Después del despliegue, `/health` comprueba el funcionamiento básico.
