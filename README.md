# Sistema Web de Pago Digital con Código de Verificación

## Descripción

Aplicación web desarrollada en ASP.NET Core MVC para la gestión de pagos digitales mediante códigos de verificación.

El sistema permite:

- Registro e inicio de sesión.
- Gestión de cuentas.
- Recargas de saldo.
- Generación de cobros.
- Pagos mediante código.
- Historial de movimientos.
- Dashboard.
- Reportes.

---

## Tecnologías Utilizadas

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Bootstrap 5
- C#

---

## Requisitos

- .NET 8 SDK
- SQL Server Express o superior
- Visual Studio 2022

---

## Instalación

### Clonar repositorio

```bash
git clone https://github.com/Luislpzrvr/SistemaPagoDigital.git
```

### Restaurar paquetes

```bash
dotnet restore
```

### Aplicar migraciones

```bash
dotnet ef database update
```

### Ejecutar aplicación

```bash
dotnet run
```

---

## Configuración

Editar el archivo:

```json
appsettings.json
```

Configurar:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "TU_CONEXION_SQL_SERVER"
  }
}
```

---

## Usuarios de Prueba

### Cliente

```text
cliente@test.com
123456
```

### Conductor

```text
conductor@test.com
123456
```

---

## Funcionalidades

### Cliente

- Consulta saldo.
- Recarga saldo.
- Paga mediante código.
- Consulta movimientos.
- Dashboard.

### Conductor

- Genera cobros.
- Administra códigos.
- Valida pagos.
- Consulta reportes.

---

## Integrantes

- Luis Guillermo López Rovira


---

## Licencia

Proyecto académico desarrollado para fines educativos.
