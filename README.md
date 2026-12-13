# EcoRAEE UAC

Aplicativo web para la **gestión y sensibilización del manejo de Residuos de Aparatos Eléctricos y Electrónicos (RAEE)** en la Universidad Andina del Cusco — Escuela Profesional de Ingeniería de Sistemas.

Proyecto de **Responsabilidad Social Universitaria** — Unidad 03 · Arquitectura Orientada a Servicios.

## Tecnologías

- ASP.NET Core **.NET 8** (MVC)
- Entity Framework Core 8 + **Pomelo** (MySQL)
- MySQL
- Bootstrap 5 + Bootstrap Icons
- HTML5, CSS3, JavaScript

## Módulos

1. **Campañas Ambientales** — nombre, fecha, lugar, responsable, descripción.
2. **Participantes** — estudiantes, docentes responsables y ciudadanos beneficiarios.
3. **Material Educativo** — infografías, videos, documentos PDF y noticias.
4. **Recolección RAEE** — tipo de residuo, cantidad (kg), lugar y fecha.
5. **Reportes e Indicadores** — participación, kg recolectados e impacto social.

## Requisitos

- .NET SDK 8 o superior
- MySQL Server en `localhost:3306`

## Puesta en marcha

1. Crear la base de datos y el usuario (una sola vez), ejecutando como root:

   ```sql
   -- Ver database/01_crear_base_y_usuario.sql
   ```

2. Verificar la cadena de conexión en `src/EcoRAEE.Web/appsettings.json`
   (por defecto: base `ecoraee_uac`, usuario `ecoraee`).

3. Ejecutar la aplicación:

   ```bash
   cd src/EcoRAEE.Web
   dotnet run
   ```

   Al iniciar, la app aplica automáticamente la migración `InitialCreate`
   (crea las tablas) y carga datos de ejemplo.

4. Abrir el navegador en la URL que indique la consola (p. ej. `https://localhost:xxxx`).

## Estructura

```
EcoRAEE_UAC/
├─ EcoRAEE_UAC.slnx            # Solución (abrir en Visual Studio)
├─ database/                   # Scripts SQL
├─ src/EcoRAEE.Web/
│  ├─ Controllers/             # Campanias, Participantes, Materiales, Recolecciones, Reportes
│  ├─ Models/                  # Entidades y ViewModels
│  ├─ Data/                    # DbContext, migraciones y datos de ejemplo
│  ├─ Views/                   # Vistas Razor (Bootstrap 5)
│  └─ wwwroot/                 # CSS, JS, librerías
```
