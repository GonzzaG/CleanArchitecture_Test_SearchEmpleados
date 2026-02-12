# README | Configuración del Proyecto

## Requisitos

## Configuración de la conexión a la base de datos SQL Server

El proyecto utiliza **Entity Framework Core** y lee la conexión desde el archivo `appsettings.json` mediante una variable de entorno:

"ConnectionStrings": {
  "StrConnection": "Server=${DB_TESTLENOX_SERVER};Database=TestLenoxBD;Trusted_Connection=True;TrustServerCertificate=True;"
}

**Nota:** `TrustServerCertificate=True` evita errores de certificado SSL si el servidor SQL no es de confianza.

### Definir la variable de entorno

Abrir PMC / Package Manager Console y ejecutar:

$env:DB_TESTLENOX_SERVER = "NOMBRE_DE_TU_SERVIDOR"

**Nota:** Esta variable solo existe en la sesión actual de Package Manager Console. Si se cierra, habrá que volver a definirla.

## Crear la base y aplicar migraciones

1. Abrir PowerShell en la carpeta del proyecto.  
2. Cambiar **temporalmente el proyecto de inicio** o el proyecto predeterminado de migraciones a **Infraestructure** (donde está el DbContext).  
3. Ejecutar:

dotnet ef database update

- EF Core creará la base `TestLenoxBD` si no existe y aplicará todas las migraciones.  
- Si la base ya existe, solo aplicará las migraciones pendientes.  
- Una vez aplicadas, no hace falta volver a cambiar el proyecto de inicio para el uso normal de la API.
