# Gestor de Pasantías Empresariales (SGPE)

![C#](https://img.shields.io/badge/C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-Express-CC2927)
![JWT](https://img.shields.io/badge/Seguridad-JWT-008000)
![Estado](https://img.shields.io/badge/Estado-Funcional-success)

## Descripción del proyecto

El Gestor de Pasantías Empresariales (SGPE) es una aplicación
web orientada a la administración de estudiantes, pasantías
y supervisores empresariales.

El sistema permite centralizar la información mediante una
interfaz administrativa, una API REST y una base de datos
relacional, incorporando mecanismos de autenticación y
control de acceso.

## Objetivo general

Facilitar la gestión organizada, eficiente y segura de la
información relacionada con las pasantías empresariales.

## Características principales

- Registro, consulta, actualización y eliminación de estudiantes.
- Gestión de pasantías empresariales.
- Gestión de supervisores.
- Búsqueda y filtrado de registros.
- Administración de estados activos e inactivos.
- Dashboard con estadísticas dinámicas.
- Inicio y cierre de sesión.
- Autenticación mediante tokens JWT.
- Validación de formularios.
- Control de acceso a módulos administrativos.
- Comunicación entre frontend y backend mediante API REST.

## Tecnologías utilizadas

| Tecnología | Propósito |
|---|---|
| C# | Lenguaje de programación |
| .NET 8 | Plataforma de desarrollo |
| ASP.NET Core Web API | Backend y servicios REST |
| Blazor WebAssembly | Interfaz de usuario |
| Entity Framework Core | Acceso a datos |
| SQL Server Express | Base de datos |
| JWT | Autenticación |
| Swagger | Documentación y pruebas de la API |
| HTML y CSS | Diseño de la interfaz |
| Git y GitHub | Control de versiones |
| Visual Studio | Entorno de desarrollo |

## Arquitectura del sistema

El proyecto utiliza una arquitectura por capas que separa
las responsabilidades de cada componente.

| Capa | Responsabilidad |
|---|---|
| Frontend | Interfaz e interacción con el usuario |
| Web API | Controladores, seguridad y endpoints |
| Application | Servicios, DTOs y lógica de negocio |
| Domain | Entidades, abstracciones e interfaces |
| Infrastructure | Repositorios y persistencia de datos |

El almacenamiento se realiza mediante SQL Server.

## Programación orientada a objetos

El sistema aplica los siguientes principios:

- Abstracción mediante BaseEntity y Person.
- Herencia mediante las entidades Student y Supervisor.
- Encapsulamiento de propiedades sensibles de User.
- Polimorfismo mediante la sobrescritura de GetRole().
- Sobrecarga de métodos y constructores.
- Interfaces para contratos de repositorios y servicios.
- Inyección de dependencias.

## Entidades principales

| Entidad | Descripción |
|---|---|
| BaseEntity | Clase abstracta para estados de entidades |
| Person | Clase abstracta para datos personales |
| Student | Información de estudiantes |
| Internship | Información de pasantías |
| Supervisor | Información de supervisores |
| User | Usuarios y autenticación |

Un estudiante puede estar asociado con varias pasantías.

## Base de datos

El sistema utiliza SQL Server Express y Entity Framework Core
para administrar la persistencia de la información.

Tablas principales:

- Students
- Internships
- Supervisors
- Users

La estructura de la base de datos se administra mediante
migraciones de Entity Framework Core.

## Seguridad

El sistema incorpora:

- Autenticación mediante JWT.
- Contraseñas almacenadas mediante hash.
- Autorización por rol de administrador.
- Protección de endpoints.
- Comunicaciones mediante HTTPS.
- Expiración de tokens configurada en 30 minutos.
- Limitación de cinco solicitudes de inicio de sesión por minuto por IP.
- Configuración sensible mediante .NET User Secrets.
- Almacenamiento temporal del token en memoria del frontend.

Las claves JWT, contraseñas y tokens reales no deben
publicarse en el repositorio.

## Requisitos de instalación

- Visual Studio con desarrollo ASP.NET y web.
- SDK de .NET 8.
- SQL Server Express.
- SQL Server Management Studio.
- Git.
- Navegador web compatible con WebAssembly.

## Instalación del proyecto

Clonar el repositorio:

```bash
git clone https://github.com/Toribio360/GestordePasantiasEmpresariales.git
cd GestordePasantiasEmpresariales
git switch feature/proyecto-final
cd GestordePasantíasEmpresariales
```

Restaurar las dependencias:

```powershell
dotnet restore
```

Compilar la solución:

```powershell
dotnet build -c Release
```

## Configuración local

Desde la carpeta que contiene la solución:

```powershell
$api = ".\GestordePasantíasEmpresariales"
$infra = ".\GestordePasantiasEmpresariales.Infrastructure"
```

Configurar la conexión a SQL Server mediante User Secrets:

```powershell
$connection = Read-Host "Cadena de conexion de SQL Server"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connection --project "$api"
```

Inicializar User Secrets si el proyecto todavía no dispone
de un identificador:

```powershell
dotnet user-secrets init --project "$api"
```

Generar una clave JWT local:

```powershell
$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
$rng.Dispose()

dotnet user-secrets set "Jwt:Key" $key --project "$api"
dotnet user-secrets set "Jwt:Issuer" "SGPE.API" --project "$api"
dotnet user-secrets set "Jwt:Audience" "SGPE.Frontend" --project "$api"
dotnet user-secrets set "Jwt:ExpirationMinutes" "30" --project "$api"

Remove-Variable key,bytes
```

## Migraciones de base de datos

Instalar la herramienta de Entity Framework Core si no
se encuentra disponible:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.34
```

Aplicar las migraciones:

```powershell
dotnet ef database update --project "$infra" --startup-project "$api" --context ApplicationDbContext
```

## Configuración del administrador

Para una instalación nueva, configurar el administrador inicial:

```powershell
dotnet user-secrets set "Admin:Name" "Administrador SGPE" --project "$api"
dotnet user-secrets set "Admin:Email" "admin@sgpe.local" --project "$api"

$secure = Read-Host "Contraseña inicial de al menos 12 caracteres" -AsSecureString
$credential = New-Object System.Net.NetworkCredential("", $secure)
dotnet user-secrets set "Admin:Password" $credential.Password --project "$api"

Remove-Variable secure,credential
```

El administrador se crea al iniciar la API en el entorno
Development, siempre que no exista previamente.

Después de confirmar su creación, eliminar la contraseña
temporal de User Secrets:

```powershell
dotnet user-secrets remove "Admin:Password" --project "$api"
```

## Ejecución del sistema

### Backend

```powershell
dotnet run --project .\GestordePasantíasEmpresariales --launch-profile https
```

### Frontend

En una segunda terminal:

```powershell
dotnet run --project .\GestordePasantiasEmpresariales.Frontend --launch-profile https
```

| Componente | Dirección local |
|---|---|
| Web API | https://localhost:7079 |
| Swagger | https://localhost:7079/swagger |
| Frontend | https://localhost:7287 |
| Login | https://localhost:7287/login |

También es posible ejecutar ambos proyectos simultáneamente
desde Visual Studio mediante Multiple Startup Projects.

## Endpoints principales

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /api/Auth/login | Iniciar sesión |
| GET | /api/Auth/verify | Verificar autenticación |
| GET | /api/Student | Consultar estudiantes |
| GET | /api/Student/{id} | Consultar estudiante |
| POST | /api/Student | Registrar estudiante |
| PUT | /api/Student/{id} | Actualizar estudiante |
| DELETE | /api/Student/{id} | Eliminar estudiante |
| GET | /api/Internship | Consultar pasantías |
| GET | /api/Internship/{id} | Consultar pasantía |
| POST | /api/Internship | Registrar pasantía |
| PUT | /api/Internship/{id} | Actualizar pasantía |
| DELETE | /api/Internship/{id} | Eliminar pasantía |
| GET | /api/Supervisor | Consultar supervisores |
| GET | /api/Supervisor/{id} | Consultar supervisor |
| POST | /api/Supervisor | Registrar supervisor |
| PUT | /api/Supervisor/{id} | Actualizar supervisor |
| DELETE | /api/Supervisor/{id} | Eliminar supervisor |

Los endpoints administrativos requieren autenticación JWT
y autorización mediante el rol Administrador.

## Pruebas realizadas

Se completaron 34 verificaciones funcionales manuales:

| Categoría | Pruebas satisfactorias |
|---|---:|
| Autenticación y seguridad del backend | 9 |
| Autenticación e interfaz del frontend | 13 |
| Operaciones CRUD | 12 |
| Total | 34 |

La compilación de la solución en configuración Release
se completó satisfactoriamente.

Pruebas adicionales pendientes de documentar:

- Expiración efectiva del token JWT.
- Limitación de intentos de inicio de sesión.
- Verificación de integridad del respaldo.
- Evaluación de rendimiento y compatibilidad.

## Documentación

La carpeta docs está destinada a almacenar:

- Diagrama UML de clases.
- Diagrama de arquitectura.
- Capturas de pantalla del sistema.

## Control de versiones

El desarrollo se administra mediante Git y GitHub.

- feature/proyecto-final: versión integrada del sistema.
- feature/seguridad-autenticacion: implementación de seguridad.

## Autor

**Enmanuel José Toribio Núñez**

Proyecto académico de desarrollo de software.

GitHub: https://github.com/Toribio360

---

Gestor de Pasantías Empresariales - SGPE
