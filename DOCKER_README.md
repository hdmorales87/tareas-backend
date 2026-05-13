# Tareas Backend - Docker Setup

## Requisitos previos
- Docker instalado
- Docker Compose instalado

## Cómo ejecutar con Docker

### 1. Levantar los contenedores
```powershell
docker-compose up -d
```

Esto iniciará:
- **SQL Server 2022** en puerto `1433`
- **Aplicación ASP.NET Core** en puerto `8080`

### 2. Crear las migraciones (primera vez)
```powershell
# Desde la raíz del proyecto
dotnet ef migrations add InitialCreate
dotnet ef database update
```

O si prefieres ejecutarlas dentro del contenedor después de que esté corriendo.

### 3. Acceder a la aplicación
```
http://localhost:8080/
http://localhost:8080/api/Tarea
```

### 4. Acceder a SQL Server
- **Servidor:** `localhost,1433` o `127.0.0.1,1433`
- **Usuario:** `sa`
- **Contraseña:** `YourSecurePassword123!`

Puedes usar **SQL Server Management Studio (SSMS)** o **Azure Data Studio**.

## Detener los contenedores
```powershell
docker-compose down
```

## Detener y eliminar datos de la base de datos
```powershell
docker-compose down -v
```

## Variables de entorno importantes

En `docker-compose.yml` puedes modificar:
- `SA_PASSWORD`: Contraseña de SQL Server (⚠️ Cámbiala en producción)
- `ASPNETCORE_URLS`: Puerto donde se ejecuta la app
- `ConnectionStrings__DefaultConnection`: Cadena de conexión a SQL Server

## Estructura de Docker

- **Dockerfile**: Build multi-stage de la aplicación ASP.NET Core
- **docker-compose.yml**: Orquestación de SQL Server + aplicación
- **.dockerignore**: Archivos a ignorar en la imagen Docker

## Notas de seguridad

⚠️ **IMPORTANTE PARA PRODUCCIÓN:**
- Cambiar la contraseña de `SA_PASSWORD` en `docker-compose.yml`
- Usar variables de entorno o secrets manager para las credenciales
- No commitear contraseñas en el control de versiones

## Troubleshooting

### La aplicación no se conecta a SQL Server
1. Verifica que ambos contenedores estén corriendo: `docker-compose ps`
2. Comprueba los logs: `docker-compose logs tareas-backend`
3. Asegúrate de que SQL Server está listo antes de iniciar la app (healthcheck automático)

### No puedo conectarme a SQL Server desde SSMS
- Usa `localhost,1433` como servidor
- Verifica que el puerto 1433 no esté ocupado
- Revisa que el contenedor sqlserver esté corriendo: `docker ps`
