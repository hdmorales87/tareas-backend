# Tareas Backend - .NET 10 API

Aplicación backend para gestión de tareas construida con ASP.NET Core 10 y Entity Framework Core.

## 📋 Requisitos previos

- **Visual Studio 2026** Community o superior
- **.NET 10 SDK**
- **Docker Desktop** instalado
- **PowerShell 7+** (opcional, pero recomendado)

---

## 🚀 Inicio rápido

### 1. Levantar SQL Server en Docker

```powershell
docker-compose up -d sqlserver
```

Esto iniciará SQL Server 2022 Express en el puerto `1433`.

### 2. Ejecutar la aplicación

Desde Visual Studio:
- Presiona **F5** o `Ctrl+Shift+B` para ejecutar
- La API estará disponible en `http://localhost:5095` o `https://localhost:7168`

### 3. Probar la API

```
GET http://localhost:5095/api/Tarea
```

---

## 🗄️ Gestión de la Base de Datos

### Crear una nueva migración

```powershell
dotnet ef migrations add NombreDeMiMigracion
```

**Ejemplo:**
```powershell
dotnet ef migrations add AgregarDescripcionTarea
```

### Aplicar migraciones a la BD

```powershell
dotnet ef database update
```

### Ver historial de migraciones

```powershell
dotnet ef migrations list
```

### Deshacer la última migración

```powershell
dotnet ef migrations remove
```

### Revertir la BD a una migración anterior

```powershell
dotnet ef database update NombreMigracionAnterior
```

---

## 🐳 Docker - Configuración

### Levantar todos los contenedores (API + SQL Server)

```powershell
docker-compose up -d
```

### Ver estado de los contenedores

```powershell
docker-compose ps
```

### Detener los contenedores

```powershell
docker-compose down
```

### Eliminar datos persistentes

```powershell
docker-compose down -v
```

### Conectarse a SQL Server desde Docker

- **Servidor:** `localhost,1433`
- **Usuario:** `sa`
- **Contraseña:** `YourSecurePassword123!`
- **Base de datos:** `TareasDb`

Puedes usar **SQL Server Management Studio (SSMS)** o **Azure Data Studio**.

---

## 📁 Estructura del Proyecto

```
tareas-backend/
├── Models/                    # Modelos de datos
│   └── Tarea.cs
├── Controllers/              # Controladores de la API
│   └── TareaController.cs
├── Context/                  # DbContext de Entity Framework
│   └── ApplicationDbContext.cs
├── Migrations/               # Migraciones de la BD
│   ├── 20260513170809_InitialCreate.cs
│   ├── 20260513170809_InitialCreate.Designer.cs
│   └── ApplicationDbContextModelSnapshot.cs
├── Program.cs                # Configuración principal
├── appsettings.json          # Configuración (dev)
├── appsettings.Production.json # Configuración (producción)
├── Dockerfile                # Build de la aplicación
├── docker-compose.yml        # Orquestación de contenedores
└── README.md                 # Este archivo
```

---

## ⚙️ Configuración de Conexión

### Desarrollo (Docker)

En `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DevConnection": "Server=localhost,1433;Database=TareasDb;User Id=sa;Password=YourSecurePassword123!;TrustServerCertificate=true;"
  }
}
```

### Producción

En `appsettings.Production.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sqlserver,1433;Database=TareasDb;User Id=sa;Password=YourSecurePassword123!;TrustServerCertificate=true;"
  }
}
```

---

## 🔧 Inyección de Dependencias

El `DbContext` está configurado en `Program.cs`:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DevConnection")));
```

### Usar en un controlador

```csharp
public class TareaController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TareaController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var tareas = await _context.Tareas.ToListAsync();
        return Ok(tareas);
    }
}
```

---

## 📦 Paquetes NuGet instalados

- `Microsoft.EntityFrameworkCore` v10.0.0
- `Microsoft.EntityFrameworkCore.SqlServer` v10.0.0
- `Microsoft.EntityFrameworkCore.Tools` v10.0.0

---

## 🔐 Notas de Seguridad

⚠️ **IMPORTANTE:**

- La contraseña `YourSecurePassword123!` es solo para desarrollo
- **En producción**, cambiar la contraseña en `docker-compose.yml` y `appsettings.Production.json`
- Usar **Azure Key Vault** o **GitHub Secrets** para gestionar credenciales
- No commitear credenciales en el control de versiones

---

## 🐛 Troubleshooting

### Error: "No se puede conectar a SQL Server"

1. Verifica que Docker está corriendo:
   ```powershell
   docker ps
   ```

2. Levanta el contenedor:
   ```powershell
   docker-compose up -d sqlserver
   ```

3. Espera 15-20 segundos a que SQL Server esté listo

### Error: "Migration not found"

Asegúrate de que estás en el directorio raíz del proyecto:
```powershell
cd C:\Users\berna\Documents\vuejs\tareas-backend\
dotnet ef migrations list
```

### Error: "Database lock timeout"

Si hay un lock en la BD, intenta:
```powershell
docker-compose restart sqlserver
```

---

## 📚 Enlaces útiles

- [Entity Framework Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [SQL Server in Docker](https://learn.microsoft.com/en-us/sql/linux/quickstart-install-connect-docker)
- [Docker Compose Documentation](https://docs.docker.com/compose/)

---

## 📝 Licencia

Este proyecto está bajo la licencia MIT.

---

## 👤 Autor

Proyecto de desarrollo personal - Tareas Backend
