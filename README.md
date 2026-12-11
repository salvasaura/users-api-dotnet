# UserApi
![CI](https://github.com/salvasaura/users-api-dotnet/actions/workflows/compilar.yml/badge.svg)

API REST de gestión de usuarios (CRUD) construida con **.NET 10** y **ASP.NET Core**. Empezó como un ejercicio cronometrado de 30 minutos y la estoy evolucionando paso a paso: primero en memoria, y después con tests, CI y persistencia con Entity Framework Core.

## Stack

- .NET 10, C# y ASP.NET Core (controllers)
- Almacenamiento en memoria con `ConcurrentDictionary` (seguro ante peticiones concurrentes)
- Documentación y pruebas de la API con OpenAPI + [Scalar](https://scalar.com/)
- Health check en `/health`

## Cómo ejecutarlo

Requisitos: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/salvasaura/users-api-dotnet.git
cd users-api-dotnet
dotnet run --project src/UserApi
```

En entorno de desarrollo, la interfaz de Scalar está disponible en `/scalar` (según la versión del paquete, también puede estar en `/scalar/v1`), sobre el puerto que indique la consola al arrancar.

## Endpoints

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| `GET` | `/api/users` | Lista los usuarios | `200` |
| `GET` | `/api/users/{id}` | Obtiene un usuario por id | `200`, `404` |
| `POST` | `/api/users` | Crea un usuario | `201` (cabecera `Location`), `400` |
| `PUT` | `/api/users/{id}` | Actualiza edad y email | `204`, `400`, `404` |
| `DELETE` | `/api/users/{id}` | Elimina un usuario | `204`, `404` |
| `GET` | `/health` | Estado de la aplicación | `200` |

### Modelo y validaciones

| Campo | Reglas |
|---|---|
| `name` | Obligatorio, máximo 100 caracteres |
| `age` | Entre 0 y 120 |
| `email` | N caracteres seguidos de @ M cararacteres "." y de 1 a 3 caracteres  |

Los errores de validación se devuelven con un `400` y los detalles en formato `ProblemDetails`.

Ejemplo de creación:

```http
POST /api/users
Content-Type: application/json

{
  "name": "User",
  "age": 18,
  "email": "user@mail.com"
}
```

## Decisiones de diseño

- **Async de extremo a extremo con `CancellationToken`.** Aunque ahora el almacenamiento es en memoria, el contrato ya es asíncrono para que pasar a EF Core no obligue a cambiar controllers ni interfaces.
- **Concurrencia.** El estado vive en un Singleton, así que se usa `ConcurrentDictionary` e `Interlocked.Increment` para generar los ids sin condiciones de carrera.
- **DTOs separados de la entidad.** La API expone `UserResponse` y recibe `CreateUserRequest` / `UpdateUserRequest`, de modo que la entidad `User` puede cambiar sin romper el contrato.
- **Estructura por capas.** Controllers, DTOs, mapeos, modelos y repositorio, cada uno en su carpeta, con el acceso a datos detrás de una interfaz.

## Licencia

Distribuido bajo licencia MIT. Consulta el archivo `LICENSE` para más información.