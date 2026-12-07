# Semana 5 Tarea 1

Aplicación web para la gestión de productos, con autenticación por cookies, protección CSRF, API en .NET y frontend en Angular.

## Tecnologías

- .NET 11, ASP.NET Core y Entity Framework Core
- PostgreSQL 18
- Angular 22 con formularios reactivos
- xUnit y Vitest
- Docker Compose y Postman

## Estructura

```
Semana-5Tarea1/
├── backend/
│   ├── src/
│   │   ├── Productos.Api/
│   │   ├── Productos.Aplicacion/
│   │   ├── Productos.Dominio/
│   │   └── Productos.Infraestructura/
│   └── tests/
│       └── Productos.Pruebas/
├── frontend/
│   └── src/
│       └── app/
├── postman/
│   ├── Semana-5-Tarea-1.postman_collection.json
│   └── Semana-5-Tarea-1.postman_environment.json
├── docker-compose.yml
├── Productos.slnx
└── .env.example
```

## Requisitos

- .NET SDK 11
- Node.js 20 o superior
- Docker Desktop
- PostgreSQL 18 mediante Docker

## Configuración

### 1. Base de datos

```powershell
Copy-Item .env.example .env
```

Editar `.env` y definir una contraseña para `BASE_DATOS_CONTRASENA`.

```powershell
docker compose up -d
```

La base de datos queda en `localhost:5433` con la base y el usuario definidos en `.env`.

### 2. Backend

Desde `backend/src/Productos.Api`:

```powershell
dotnet user-secrets init
dotnet user-secrets set "CadenasConexion:Productos" "Host=localhost;Port=5433;Database=productos;Username=productos;Password=TU_CONTRASENA"
dotnet user-secrets set "Semilla:Administrador:NombreUsuario" "admin"
dotnet user-secrets set "Semilla:Administrador:Contrasena" "TU_CONTRASENA_ADMIN"
dotnet user-secrets set "Semilla:Consulta:NombreUsuario" "consulta"
dotnet user-secrets set "Semilla:Consulta:Contrasena" "TU_CONTRASENA_CONSULTA"
```

Aplicar las migraciones:

```powershell
dotnet ef database update --project backend/src/Productos.Infraestructura --startup-project backend/src/Productos.Api
```

Ejecutar el API:

```powershell
dotnet run --project backend/src/Productos.Api
```

El API queda en `http://localhost:5080` y la conexión se verifica en `http://localhost:5080/api/salud`.

### 3. Frontend

```powershell
cd frontend
npm install
npm start
```

La aplicación queda en `http://localhost:4200`. El proxy de desarrollo envía `/api` al backend en `http://localhost:5080`.

## Variables de entorno

| Variable | Uso |
| --- | --- |
| `BASE_DATOS_NOMBRE` | Nombre de la base creada por Docker |
| `BASE_DATOS_USUARIO` | Usuario de PostgreSQL |
| `BASE_DATOS_CONTRASENA` | Contraseña de PostgreSQL |
| `BASE_DATOS_PUERTO` | Puerto publicado de PostgreSQL |
| `API_PUERTO` | Puerto de referencia del API |
| `ANGULAR_PUERTO` | Puerto de referencia del frontend |
| `CadenasConexion__Productos` | Cadena de conexión alternativa a user-secrets |
| `Semilla__Administrador__NombreUsuario` | Usuario administrador inicial |
| `Semilla__Administrador__Contrasena` | Contraseña del administrador inicial |
| `Semilla__Consulta__NombreUsuario` | Usuario de consulta inicial |
| `Semilla__Consulta__Contrasena` | Contraseña del usuario de consulta |

`.env` se usa para Docker Compose y está ignorado por git. El API toma la cadena de conexión desde user-secrets o desde `CadenasConexion__Productos`.

## Endpoints

| Método | Ruta | Acceso |
| --- | --- | --- |
| GET | `/api/salud` | Público |
| GET | `/api/autenticacion/csrf` | Público |
| POST | `/api/autenticacion/iniciar-sesion` | Público |
| GET | `/api/autenticacion/sesion` | Sesión |
| POST | `/api/autenticacion/cerrar-sesion` | Sesión |
| GET | `/api/productos` | Sesión |
| GET | `/api/productos/{id}` | Sesión |
| POST | `/api/productos` | Administrador |
| PUT | `/api/productos/{id}` | Administrador |
| DELETE | `/api/productos/{id}` | Administrador |

Respuestas: `200` para consultas y actualizaciones, `201` al crear, `204` al eliminar o cerrar sesión, `400` para datos inválidos o códigos duplicados, `401` sin sesión o con credenciales inválidas, `403` sin permisos y `404` cuando el recurso no existe.

## Seguridad

- Cookie de sesión `sesion-productos`: `HttpOnly`, `SameSite=Lax` y `Secure` en producción.
- Cookie antiforgery `xsrf-productos`: `HttpOnly` y `SameSite=Strict`.
- El token CSRF se envía en el encabezado `X-XSRF-TOKEN` para `POST`, `PUT`, `PATCH` y `DELETE`.
- La sesión se regenera en cada inicio de sesión y se invalida al cerrar sesión.
- Las contraseñas se almacenan con hash BCrypt.
- El inicio de sesión está limitado a 5 intentos por minuto.
- No hay contraseñas ni secretos en el código.

## Pruebas

Backend:

```powershell
dotnet test Productos.slnx
```

Frontend:

```powershell
cd frontend
npm test -- --watch=false
```

Compilaciones:

```powershell
dotnet build Productos.slnx
cd frontend
npm run build
```

## Colección Postman

1. Importar los archivos de `postman/`.
2. Seleccionar el entorno `Semana 5 Tarea 1 - Local`.
3. Completar `contrasenaAdmin` y `contrasenaConsulta`.
4. Ejecutar la colección en orden con cookies limpias.

La colección comprueba el acceso sin sesión, el login, la sesión, el listado, la creación, consulta, actualización y eliminación de productos, el cierre de sesión, credenciales inválidas y el acceso denegado por rol.

## Notas de producción

- Publicar el frontend compilado detrás de HTTPS.
- Mantener las cookies con `Secure` en producción.
- No subir `.env`, user-secrets ni contraseñas al repositorio.
