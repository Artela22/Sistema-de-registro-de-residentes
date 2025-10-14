# 🧰 SISTEMA DE REGISTRO DE RESIDENTES LITE  
### Guía de instalación y herramientas requeridas

Este documento detalla **todas las herramientas, SDKs, dependencias y configuraciones** necesarias para ejecutar, compilar y mantener el proyecto **Sistema_Registro_Residentes_Lite** en cualquier entorno Windows 10/11.

---

## 📦 1. REQUISITOS PRINCIPALES

| Herramienta | Versión recomendada | Descripción | Enlace de descarga |
|--------------|---------------------|--------------|--------------------|
| **Visual Studio 2022** | 17.10+ (Community o superior) | IDE principal para desarrollo WPF y .NET | [https://visualstudio.microsoft.com/es/downloads/](https://visualstudio.microsoft.com/es/downloads/) |
| **.NET SDK 8.0** | 8.0.100 o superior | Framework principal para compilación y ejecución | [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) |
| **SQL Server Express** *(opcional)* | 2019+ | Motor de base de datos local (si no se usa SQLite) | [https://www.microsoft.com/es-es/sql-server/sql-server-downloads](https://www.microsoft.com/es-es/sql-server/sql-server-downloads) |
| **SQLite** | Integrado en EF Core | Base de datos local alternativa (sin servidor) | — |
| **Git** | Última versión estable | Control de versiones y conexión con GitHub | [https://git-scm.com/downloads](https://git-scm.com/downloads) |
| **Entity Framework Core CLI** | 8.0+ | Herramienta para migraciones y actualización de BD | Incluido con .NET SDK |
| **QuestPDF** | 2025.1.0 | Generación de reportes PDF (módulo 4) | NuGet |
| **ClosedXML** | 0.102.0 | Exportación a Excel (módulo 5) | NuGet |

---

## 🧱 2. ESTRUCTURA GENERAL DEL PROYECTO

```
Sistema_Registro_Residentes_Lite/
├─ Core/              → Entidades, servicios base, interfaces
├─ Infrastructure/     → EF Core, repositorios, AppDbContext
├─ Presentation/       → Interfaz WPF (MVVM)
├─ Docs/               → Manuales, QA, README, CHANGELOG
└─ backups/            → Archivos Excel generados
```

---

## ⚙️ 3. INSTALACIÓN Y CONFIGURACIÓN

### 🔹 Paso 1 — Clonar el repositorio

```bash
git clone https://github.com/Artela22/Sistema_Registro_Residentes_Lite.git
cd Sistema_Registro_Residentes_Lite
```

---

### 🔹 Paso 2 — Restaurar dependencias

```bash
dotnet restore
```

---

### 🔹 Paso 3 — Verificar versión del SDK

```bash
dotnet --version
```
Debe devolver **8.0.x** o superior.

Si no, descarga el SDK desde:  
➡️ [https://dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

---

### 🔹 Paso 4 — Instalar Entity Framework Core Tools (si no está)

```bash
dotnet tool install --global dotnet-ef
```

Verifica la instalación:
```bash
dotnet ef --version
```

---

### 🔹 Paso 5 — Crear o actualizar la base de datos

El archivo `Infrastructure/Config/DatabaseConfig.json` controla la conexión.  
Por defecto usa **SQL Server Express**:

```json
{
  "DatabaseSettings": {
    "ConnectionString": "Server=localhost\\SQLEXPRESS;Database=ResidentesTabogaDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

#### Opción A — SQL Server Express
Ejecuta:
```bash
dotnet ef database update --project Infrastructure --startup-project Presentation
```

#### Opción B — SQLite (sin servidor)
Edita `DatabaseConfig.json`:
```json
{
  "DatabaseSettings": {
    "ConnectionString": "Data Source=ResidentesLite.db"
  }
}
```

Y ejecuta el mismo comando:
```bash
dotnet ef database update --project Infrastructure --startup-project Presentation
```

---

### 🔹 Paso 6 — Compilar y ejecutar la aplicación

```bash
dotnet build
dotnet run --project Presentation
```

O desde Visual Studio:
- Abre `Sistema_Registro_Residentes_Lite.sln`
- Establece `Presentation` como **proyecto de inicio**
- Pulsa **F5 (Ejecutar)**

---

## 🧾 4. DEPENDENCIAS NuGet

El proyecto instala automáticamente las siguientes librerías al ejecutar `dotnet restore`:

| Paquete | Proyecto | Propósito |
|----------|-----------|-----------|
| **Microsoft.EntityFrameworkCore** | Infrastructure | ORM principal |
| **Microsoft.EntityFrameworkCore.SqlServer** | Infrastructure | Proveedor para SQL Server |
| **Microsoft.EntityFrameworkCore.Sqlite** | Infrastructure | Proveedor alternativo local |
| **Microsoft.EntityFrameworkCore.Tools** | Infrastructure | Migraciones EF |
| **QuestPDF** | Presentation | Generación de reportes PDF |
| **ClosedXML** | Presentation | Exportación de datos a Excel |
| **System.Configuration.ConfigurationManager** | Infrastructure | Lectura de config JSON |

---

## 🔐 5. CREDENCIALES DE PRUEBA

| Usuario | Contraseña | Rol |
|----------|-------------|------|
| Admin | admin123 | ADMIN |
| Guardia | guard123 | GUARDIA |

---

## 🧠 6. COMANDOS DE REFERENCIA RÁPIDA

| Acción | Comando |
|--------|----------|
| Compilar proyecto | `dotnet build` |
| Restaurar dependencias | `dotnet restore` |
| Crear migración | `dotnet ef migrations add NombreMigracion --project Infrastructure --startup-project Presentation` |
| Actualizar base de datos | `dotnet ef database update --project Infrastructure --startup-project Presentation` |
| Ejecutar aplicación | `dotnet run --project Presentation` |
| Ver versión de EF | `dotnet ef --version` |

---

## 💡 7. RECOMENDACIONES

- Ejecutar Visual Studio como **Administrador** para evitar errores de conexión con SQL.
- Si se usa SQLite, no requiere instalación adicional.
- Mantener el archivo `DatabaseConfig.json` sincronizado entre entornos.
- Para backups automáticos, la carpeta `/backups` debe tener permisos de escritura.

---

## 🧾 8. AUTOR Y MANTENIMIENTO

**Autor:** Valentín Sáez  
**QA, Documentación y CI/CD:** Antonio Estrada  
**Repositorio:** [https://github.com/Artela22/Sistema_Registro_Residentes_Lite](https://github.com/Artela22/Sistema_Registro_Residentes_Lite)

---

**© 2025 - Sistema de Registro de Residentes Lite**  
Proyecto educativo y de gestión institucional.
