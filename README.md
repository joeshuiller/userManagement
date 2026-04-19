# 🚀 Gestión de Usuarios API - Arquitectura Limpia

![.NET Version](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Docker](https://img.shields.io/badge/Docker-Enabled-2496ED?logo=docker)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927?logo=microsoft-sql-server)
![Architecture](https://img.shields.io/badge/Architecture-Clean_Architecture-brightgreen)

## 📖 Descripción General
Este proyecto implementa una API RESTful robusta y escalable para la gestión de usuarios, construida en **.NET 10**. Sigue estrictamente los principios de **Clean Architecture** (Arquitectura Limpia) promoviendo la separación de responsabilidades, alta mantenibilidad y facilitando fuertemente el desarrollo de pruebas *Unitarias* (TDD) y *de Integración*.

## 🏗️ Arquitectura del Proyecto

El código fuente está estructurado de manera modular y completamente desacoplada. Se utiliza el enfoque estándar de Domain-Driven Design (DDD enfocado) e interfaces para aislar la lógica del negocio de sus dependencias externas.

```text
📁 GestionUsuarios/
├── 📁 App.Domain/          # Núcleo: Entidades de Negocio e Interfaces de Repositorios, totalmente agnóstico de frameworks.
├── 📁 App.Application/     # Casos de Uso, Servicios de Aplicación, DTOs y validaciones (FluentValidation).
├── 📁 App.Infrastructure/  # Capa de Acceso a Datos (Data Access Layer), implementaciones (ADO.NET/Dapper) -> SQL Server.
├── 📁 App.Api/             # Capa de Presentación (Controllers, Middlewares, Dependency Injection, Swagger).
└── 📁 App.Tests/           # Pruebas Unitarias y de Integración.
```

### ✨ Patrones y Buenas Prácticas Aplicados
- **Clean Architecture & Inyección de Dependencias**: Bajo acoplamiento entre la infraestructura y dominios.
- **Patrón Repositorio**: Capa de abstracción superior para el acceso a datos.
- **Validaciones Limpias**: Integración y resolución abstracta con *FluentValidation* a nivel inyección.
- **Manejo Global de Excepciones**: Uso de interceptores pipeline modernos en .NET (`IExceptionHandler` y `ProblemDetails`) brindando salidas estandarizadas (RFC 7807 HTTP Problem Details).
- **Rendimiento Optimo**: Desacople usando **Procedimientos Almacenados (Stored Procedures)** `(sp_GetUsuarios, sp_CreateUsuario)`, logrando compilar primero en el motor de base de datos de MSSQL entregando mejor rendimiento que un ORM tradicional en modo tracking.

## 🛠️ Tecnologías y Herramientas

- **Framework Core**: .NET 10
- **Base de Datos**: Microsoft SQL Server 2022 (vía Docker)
- **Documentación REST**: Swagger / OpenAPI (`Swashbuckle.AspNetCore`)
- **Pipeline Middleware**: FluentValidation
- **Contenedores**: Docker & Docker Compose para empaquetado de DB y Servicios

## 🚀 Guía de Inicio Local (Getting Started)

### Requisitos Previos
- [.NET SDK 10.0+](https://dotnet.microsoft.com/)
- [Docker](https://www.docker.com/) instalado en el host local.

### 1. Iniciar la Base de Datos (SQL Server en Contenedor)

El proyecto incluye la orquestación para iniciar la base de datos limpiamente y montando un volumen auto gestionado para persistencia de la información. El motor al arrancar ejecutará el script [**`init.sql`**](./init.sql) para inicializar automáticamente el schema, procedimientos almacenados y estructura limpia.

Ejecutar desde el directorio base:
```bash
docker-compose up -d
```
*Nota: Al terminar, tendrás el servicio de SQL Server expuesto internamente en tu puerto `1433`. Puedes verificar su estado corriendo `docker ps`.*

### 2. Ejecutar la Aplicación API Back-end

Con la base de datos montada exitosamente, compila y ejecuta el host API de presentación.

```bash
dotnet restore
dotnet build
dotnet run --project App.Api
```

### 3. Explorar y Testear los Endpoints (Swagger UI)

Si el entorno (`ASPNETCORE_ENVIRONMENT`) está configurado como *Development*, la consola expondrá automáticamente un panel de Swagger. Ingresa desde cualquier navegador moderno:

👉 `http://localhost:<PUERTO>/swagger`

## 🧪 Estrategia de Pruebas (Test-Driven & Integration)

El proyecto contiene un apartado de pruebas extremadamente resiliente agrupado en `App.Tests`, que abarca una **cobertura total de la arquitectura (100% Core coverage, 24/24 pruebas exitosas)**. 

El ecosistema de pruebas funciona con **`xUnit`**, **`Moq`** (para falsificación de dependencias) y **`FluentAssertions`** (para aserciones altamente legibles).

### Desglose por Capas (Arquitectura Limpia)
- **Dominio (`UsuarioTests.cs`)**: Verifica puras reglas de negocio intrínsecas a las entidades (Business rules) y comportamientos puros sin librerías de terceros.
- **Aplicación (`UsuarioServiceTests.cs` y ValidatorTests)**: Falsifica la base de datos (`Mock<IUsuarioRepository>`) para probar que las transformaciones (DTOs) y validaciones funcionen aisladamente garantizando inmutabilidad local.
- **Infraestructura (`UsuarioRepositoryTests.cs`)**: **Test de Integración directo en base de datos**. Al correr la suite, detecta si SQL Server está sirviendo localmente (vía *Docker*), si la DB está virgen entonces pre-carga dinámicamente tu `init.sql` estructurando las tablas necesarias antes de ejecutar peticiones `Dapper` de inserción/lectura directas.
- **Presentación (`ProgramTests.cs` y Controllers)**: Implementa `WebApplicationFactory` levantando el ambiente de servidor API ASP.NET localmente simulando peticiones HTTP formales hacia `/api/users`. Adicional prueba el pipeline de **GlobalExceptionMiddleware**.

### Ejecución de Pruebas
Para correr la suite eficientemente desde consola:
```bash
dotnet test
```

### 📊 Reportes de Cobertura (Code Coverage)
El proyecto usa *Coverlet* excluyendo inteligentemente dependencias precompiladas u auto-generadas mediante el archivo nativo `.runsettings`.
Para generar un reporte de cobertura real:

1. Ejecuta los tests extrayendo la telemetría `XPlat Code Coverage`:
   ```bash
   dotnet test --collect:"XPlat Code Coverage" --settings .runsettings
   ```
2. Compila el reporte HTML con `ReportGenerator`:
   ```bash
   reportgenerator -reports:"TestResults/*/coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:Html
   ```
*(Abre `coveragereport/index.html` en tu navegador para auditar línea por línea la fidelidad del test).*

## 📝 Operaciones Adicionales
- Para derribar los contenedores limpiamente sin borrar los datos internos:
  ```bash
  docker-compose stop
  ```
- Para borrar completamente contenedores y VOLÚMENES de base de datos creados en la red Docker del proyecto:
  ```bash
  docker-compose down -v
  ```

---
*Arquitectura diseñada para alta tolerancia, performance y escalabilidad empresarial continuada.* 🚀
