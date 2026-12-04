# Sistema Web de Pago Digital con Código de Verificación

Aplicación web académica para simular pagos entre un **Cliente** y un **Conductor**. El conductor genera un código de seis dígitos para un cobro y el cliente lo usa para revisar los datos y pagar con su saldo ficticio.

> El sistema opera con colones ficticios. Utiliza datos de prueba y evita ingresar información bancaria o de tarjetas.

## Funciones por rol

| Cliente | Conductor |
| --- | --- |
| Consulta su saldo y recarga entre ₡1 y ₡500 000 por operación, con hasta dos decimales. | Crea cobros con monto y descripción. El código es de un solo uso y vence a los cinco minutos. |
| Consulta el código, revisa el conductor, la descripción y el monto, y confirma el pago. | Cancela cobros pendientes y vigentes, y valida la recepción de cobros pagados. |
| Revisa sus recargas, pagos y movimientos. | Consulta el panel, filtra reportes por fecha y exporta el detalle de pagos en CSV. |

## Tecnologías y requisitos

- **SDK de .NET 10** para compilar y ejecutar el proyecto.
- **SQL Server**. Para desarrollo local en Windows puedes usar [SQL Server Express LocalDB](https://learn.microsoft.com/es-es/sql/database-engine/configure-windows/sql-server-express-localdb).
- **Git** para clonar el repositorio.
- **ASP.NET Core MVC**, vistas Razor y Bootstrap para la interfaz, **ASP.NET Core Identity** para las cuentas y los roles, y **Entity Framework Core 10** para el acceso a la base de datos.

## Instalación y ejecución en Windows

### 1. Clonar el repositorio y restaurar los paquetes

Abre PowerShell y ejecuta estos comandos. El segundo comando te deja en la carpeta que contiene el archivo `.csproj`.

```powershell
git clone https://github.com/Luislpzrvr/SistemaPagoDigital.git
Set-Location .\SistemaPagoDigital\SistemaPagoDigital
dotnet restore
```

### 2. Configurar la conexión

Para SQL Server Express LocalDB, define la variable de entorno en la misma ventana de PowerShell que usarás para aplicar las migraciones y ejecutar el proyecto.

```powershell
$env:ConnectionStrings__SqlServer = 'Server=(localdb)\MSSQLLocalDB;Database=SistemaPagoDigital;Integrated Security=True;TrustServerCertificate=True'
```

Si usas otra instancia de SQL Server, reemplaza el valor por la cadena de conexión de esa instancia. Guarda las credenciales en variables de entorno o en User Secrets y mantenlas fuera del repositorio.

Como alternativa para conservar la configuración local entre sesiones, abre otra ventana de PowerShell en la carpeta del proyecto y ejecuta los comandos de [User Secrets](https://learn.microsoft.com/es-es/aspnet/core/security/app-secrets?view=aspnetcore-10.0). Usa esa misma ventana para el paso siguiente.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:SqlServer" "Server=(localdb)\MSSQLLocalDB;Database=SistemaPagoDigital;Integrated Security=True;TrustServerCertificate=True"
```

### 3. Aplicar las migraciones

Si todavía no tienes `dotnet-ef`, instala la versión que corresponde a Entity Framework Core del proyecto. Si ya lo tienes, puedes consultar la versión con `dotnet ef --version`. [Documentación de la CLI de EF Core](https://learn.microsoft.com/es-es/ef/core/cli/dotnet)

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

Crea o actualiza la base de datos mediante las migraciones incluidas en el repositorio.

```powershell
dotnet ef database update
```

### 4. Iniciar la aplicación

```powershell
dotnet run --launch-profile http
```

Abre [SistemaPagoDigital en localhost](http://localhost:5065) cuando el servidor indique que está escuchando.

## Cuentas de prueba

En la página de inicio, pulsa **Registrarse** y crea una cuenta para cada rol. Los roles ya estarán disponibles al iniciar la aplicación. Puedes usar los siguientes datos ficticios y elegir una contraseña que cumpla las validaciones del formulario.

| Nombre | Correo de ejemplo | Rol |
| --- | --- | --- |
| Cliente de Prueba | cliente@example.test | Cliente |
| Conductor de Prueba | conductor@example.test | Conductor |

## Demostración rápida

1. Como **Cliente**, abre **Recargas → Nueva Recarga** y recarga ₡10 000.
2. Como **Conductor**, abre **Cobros → Nuevo cobro**, crea un cobro de ₡3 500 y copia el código que aparece en **Mis cobros**.
3. Como **Cliente**, abre **Pagos → Realizar Pago**, consulta el código y confirma el pago. Verifica que **Mi Cuenta** muestre ₡6 500.
4. Como **Conductor**, vuelve a **Cobros**, pulsa **Actualizar estados** y selecciona **Validar** en el cobro **Pagado**.
5. Abre **Reportes**, comprueba el pago validado y pulsa **Exportar CSV**.

Puedes usar una ventana privada para mantener abierta la sesión de un rol mientras pruebas el otro. Para instrucciones con capturas, consulta el manual de usuario en Word que acompaña al proyecto.

## Autor

**Luis Guillermo López Rovira** · ISB-16 Programación III · Universidad Internacional San Isidro Labrador
