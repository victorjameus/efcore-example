# EF Core Example

Proyecto con buenas prácticas para manejar Entity Framework Core.

## Descripción

Implementación de las mejores prácticas para Entity Framework Core en .NET, incluyendo configuración óptima del DbContext, patrón Repository, migraciones Code-First y patrones empresariales recomendados por Microsoft.

## Tecnologías

- .NET 8.0
- Entity Framework Core 8.x
- SQL Server

## Instalación

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/victorjameus/efcore-example.git
   cd efcore-example
   ```

2. Restaurar paquetes:
   ```bash
   dotnet restore
   ```

3. Configurar la cadena de conexión en `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(server);Database=(localdb);Trusted_Connection=True;TrustServerCertificate=True"
     }
   }
   ```

4. Ejecutar migraciones:
   ```bash
   dotnet ef migrations add Init --project ".\Example.EFCore.Infrastructure\Example.EFCore.Infrastructure.csproj" --startup-project ".\Example.EFCore.Api\Example.EFCore.Api.csproj"
   dotnet ef database update --project ".\Example.EFCore.Infrastructure\Example.EFCore.Infrastructure.csproj" --startup-project ".\Example.EFCore.Api\Example.EFCore.Api.csproj"
   ```

5. Ejecutar la aplicación:
   ```bash
   dotnet run
   ```

## Uso

El proyecto incluye implementaciones de:

- **Configuración de DbContext**: Inyección de dependencias, connection strings, y configuración de providers con opciones optimizadas
- **Patrón Repository**: Abstracción de la capa de acceso a datos con interfaces genéricas y específicas para operaciones CRUD
- **Buenas prácticas de EF Core**: Lazy loading, change tracking, query optimization y manejo eficiente de memoria
- **Trabajo con migraciones**: Code-First approach con data seeding, versionado de esquemas y deployment strategies

## Query de ejemplo

```sql
SELECT
        pr.Id,
        pr.Nombre,
        pr.Descripcion,
	    pa.Id,
        pa.Nombre,
        st.Cantidad,
        st.Precio
    FROM
        Productos pr
        INNER JOIN Pasillos pa ON pr.PasilloId = pa.Id
        INNER JOIN Stocks st ON st.ProductoId = pr.Id
    ORDER BY
        pa.Nombre ASC
```

## Comandos útiles

**Crear migración:**
```bash
dotnet ef migrations add NombreMigracion --project ".\Example.EFCore.Infrastructure\Example.EFCore.Infrastructure.csproj" --startup-project ".\Example.EFCore.Api\Example.EFCore.Api.csproj"
```

**Actualizar base de datos:**
```bash
dotnet ef database update --project ".\Example.EFCore.Infrastructure\Example.EFCore.Infrastructure.csproj" --startup-project ".\Example.EFCore.Api\Example.EFCore.Api.csproj"
```



## Licencia

MIT
