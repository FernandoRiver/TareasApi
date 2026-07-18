# TareasApi

API REST desarrollada en **ASP.NET Core (.NET 8)** con **Entity Framework Core** y **SQL Server**, para la gestión de tareas.

## Requisitos previos

- .NET SDK 8.0
- SQL Server (LocalDB)

## Configuración

1. **Crea la base de datos.** El script `DataBase_files/DB_Tareas.sql` incluye todo lo necesario: creación de la base `Tareas`, tablas (`Users`, `Prioridad`, `Estatus`, `Task`, `TaskHistory`), llaves foráneas, índices, datos iniciales (catálogos de Prioridad y Estatus, usuario de prueba), el trigger de historial de cambios de estatus y el stored procedure `sp_GetPendingTasks` (tareas pendientes y vencidas por usuario).

   Solo abre el archivo en SQL Server Management Studio (SSMS), conectado a tu instancia de SQL Server, y ejecútalo completo (`F5` o botón "Execute"). No requiere pasos adicionales.

   Opcionalmente, `DataBase_files/Pruebas.sql` contiene inserts de prueba para la tabla `Task`, útiles para probar los endpoints (filtros, paginación) sin tener que crear tareas manualmente.

2. Configura la cadena de conexión en `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "ConnectionString": "Server=TU_SERVIDOR;Database=Tareas;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```
   > Ajusta `Server` según tu entorno.

3. La API quedará disponible en algo como:
   ```
   https://localhost:XXXX
   ```
   y la documentación interactiva (Swagger) en:
   ```
   https://localhost:XXXX/swagger
   ```

## Estructura del proyecto

```
TareasApi/
├── Controllers/
│   ├── TaskController.cs       # CRUD de tareas
│   └── ReportsController.cs    # Reporte de tareas pendientes
├── DB/
│   └── AppDbContext.cs         # DbContext de Entity Framework
├── Models/
│   ├── Entity/                 # Entidades (Task, Users, Prioridad, Estatus, TaskHistory)
│   └── Dto/                    # DTOs (AddTareaDto, UpdateTareaDto, TareasPendientesDto)
├── DataBase_files/
│   ├── DB_Tareas.sql           # Script de creación de la base de datos
│   └── Pruebas.sql             # Inserts de prueba para la tabla Task
├── Program.cs                  # Configuración de la app
└── appsettings.json
```

## Endpoints

### CRUD de tareas (`/tasks`)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/tasks` | Lista tareas |
| GET | `/tasks/{id}` | Obtiene una tarea por ID |
| POST | `/tasks` | Crea una nueva tarea |
| PUT | `/tasks/{id}` | Actualiza una tarea existente |
| DELETE | `/tasks/{id}` | Elimina (soft delete) una tarea |

**Filtros disponibles en `GET /tasks`** (query string, todos opcionales):

| Parámetro | Tipo | Descripción |
|---|---|---|
| `prioridadId` | int | Filtra por prioridad |
| `estatusId` | int | Filtra por estatus |
| `usuarioId` | int | Filtra por usuario responsable |
| `fechaInicial` | date | Fecha límite desde |
| `fechaFinal` | date | Fecha límite hasta |
| `page` | int | Número de página (default: 1) |
| `pageSize` | int | Registros por página (default: 20) |

Ejemplo:
```
GET /tasks?prioridadId=2&page=1&pageSize=20
```

### Reportes (`/reports`)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/reports/pending-tasks` | Resumen de tareas pendientes y vencidas, agrupado por usuario |

Ejemplo de respuesta:
```json
[
  {
    "usuario": "Fer",
    "tareasPendientes": 3,
    "tareasVencidas": 1
  }
]
```

## Validaciones

- El título es obligatorio.
- La descripción admite máximo 500 caracteres.
- No se permite una fecha límite anterior al día actual.
- No se permiten dos tareas con el mismo título para el mismo usuario.
- El usuario responsable, la prioridad y el estatus deben existir en sus catálogos correspondientes.

## Manejo de errores

| Código | Cuándo se devuelve |
|---|---|
| `200 OK` | Operación exitosa (GET, PUT, DELETE) |
| `201 Created` | Tarea creada exitosamente (POST) |
| `400 Bad Request` | Datos inválidos (validaciones fallidas) |
| `404 Not Found` | El recurso solicitado no existe |
| `500 Internal Server Error` | Error inesperado del servidor (manejado por middleware global) |

## Notas

- El borrado de tareas es lógico (soft delete): se marca `Eliminado = true` en vez de eliminar el registro, y un query filter global (`HasQueryFilter`) excluye automáticamente las tareas eliminadas de todas las consultas, incluido el reporte de `/reports/pending-tasks`.
- El cambio de estatus de una tarea (`EstatusId`) dispara el trigger `TRG_Tarea_CambioEstatus`, que registra automáticamente el cambio en `TaskHistory` (estatus anterior y nuevo).
- Ejemplo de request para crear una tarea:
  ```json
  POST /tasks
  {
    "titulo": "Revisar reporte mensual",
    "descripcion": "Validar cifras antes de enviarlo",
    "prioridadId": 1,
    "usuarioResponsableId": 1,
    "fechaInicio": "2026-07-17",
    "fechaLimite": "2026-07-25"
  }
  ```
- Ejemplo de request para actualizar una tarea (`PUT /tasks/{id}`):
   ```json
   PUT /tasks/1
   {
      "titulo": "Revisar reporte mensual",
      "descripcion": "Validar cifras antes de enviarlo, incluir comparativo con mes anterior",
      "prioridadId": 2,
      "usuarioResponsableId": 1,
      "fechaInicio": "2026-07-17",
      "fechaLimite": "2026-07-28",
      "fechaFinalizacion": "2026-07-25",
      "estatusId": 3
   }
   ```