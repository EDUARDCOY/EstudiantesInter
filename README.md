# Aplicacion Estudiantes

Solucion empresarial con arquitectura por capas, backend en ASP.NET Core 8, frontend en Angular + Angular Material y base de datos MySQL.

## Stack tecnologico

- Backend: ASP.NET Core 8 Web API, EF Core, AutoMapper, FluentValidation, Swagger
- Frontend: Angular 17 (standalone), Angular Material, Reactive Forms, Interceptors, manejo centralizado de errores
- Base de datos: MySQL 8+

## Estructura del proyecto

- backend
  - src/Estudiantes.API
  - src/Estudiantes.Application
  - src/Estudiantes.Domain
  - src/Estudiantes.Infrastructure
- frontend
  - estudiantes-web
- database
  - 01_estudiantes_schema_seed.sql

## Reglas de negocio implementadas

- CRUD completo de estudiantes.
- Cada estudiante puede inscribir maximo 3 materias.
- Cada materia vale 3 creditos.
- Existen 10 materias y 5 profesores (2 materias por profesor).
- Un estudiante no puede inscribir dos materias del mismo profesor.
- Validaciones en frontend y backend.
- Consulta de companeros por materia solo para clases compartidas.
- Login JWT para consultas y gestion interna.
- Registro de estudiante publico (sin autenticacion).

## Configuracion de base de datos

- Host: localhost
- Puerto: 3306
- Usuario: root
- Password: vacia
- Base de datos: estudiantes

Cadena configurada en:

- backend/src/Estudiantes.API/appsettings.json
- backend/src/Estudiantes.API/appsettings.Development.json

## Paso 1: crear esquema y seeds en MySQL

Ejecuta el script:

- database/01_estudiantes_schema_seed.sql

Ejemplo con consola MySQL:

```sql
SOURCE D:/Trabajo/Pruebas/Interrapidisimo/Aplicacion_estudiantes/database/01_estudiantes_schema_seed.sql;
```

## Paso 2: ejecutar backend

```powershell
cd backend/src/Estudiantes.API
dotnet restore
dotnet run
```

Swagger:

- https://localhost:5001/swagger
- http://localhost:5000/swagger

## Paso 3: ejecutar frontend

```powershell
cd frontend/estudiantes-web
npm install
npm start
```

Aplicacion Angular:

- http://localhost:3000

## Acceso al sistema (JWT)

- Pantalla de login: /login
- Usuario inicial (se crea automaticamente al arrancar backend si no existe):
  - Usuario: admin
  - Contrasena: Admin123\*

Flujo:

- Registro de estudiante (ruta /estudiantes/nuevo): publico.
- El registro publico crea tambien el usuario del estudiante con rol Estudiante.
- Contrasena temporal por defecto para estudiantes: Estudiante123\*
- Consultas y gestion de estudiantes/materias: requieren login.

## Endpoints principales

Auth:

- POST /api/auth/login

Catalogo:

- GET /api/catalogo/programas
- GET /api/catalogo/profesores
- GET /api/catalogo/materias

Estudiantes:

- GET /api/estudiantes (requiere JWT)
- GET /api/estudiantes/{id} (requiere JWT)
- POST /api/estudiantes (publico para registro)
- PUT /api/estudiantes/{id} (requiere JWT)
- DELETE /api/estudiantes/{id} (requiere JWT)
- GET /api/estudiantes/{id}/companeros (requiere JWT)

## Notas operativas

- Backend expuesto por defecto en http://localhost:5000 y https://localhost:5001.
- Frontend Angular expuesto por defecto en http://localhost:3000.
- CORS habilitado para origenes localhost en desarrollo.
- Manejo global de excepciones en middleware.
- Respuestas HTTP RESTful con codigos correctos.
- Node 24 funciona, pero Angular CLI 17 recomienda Node LTS compatible.

## Calidad y arquitectura

- Separacion por capas: API, Application, Domain, Infrastructure.
- Repository pattern y DI.
- Servicios desacoplados de controladores.
- DTOs, validaciones y mapeos centralizados.
- Codigo preparado para crecimiento modular.
