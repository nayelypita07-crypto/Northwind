# NorthwindWeb

Aplicación web de gestión empresarial basada en la base de datos clásica Northwind, desarrollada con ASP.NET Core MVC (.NET 10) y PostgreSQL.

## Tecnologías

- **ASP.NET Core MVC** (.NET 10)
- **Entity Framework Core** con PostgreSQL (Npgsql)
- **ASP.NET Core Identity** — autenticación y gestión de usuarios
- **MFA (TOTP)** — autenticación multifactor con Google/Microsoft Authenticator
- **Google OAuth 2.0** — inicio de sesión federado
- **MailKit / MimeKit** — envío de correos SMTP
- **QRCoder** — generación de códigos QR para configuración MFA
- **Bootstrap 5** — interfaz responsiva

## Funcionalidades

- CRUD de Clientes, Pedidos y Productos
- Registro e inicio de sesión con cuenta local o Google
- Confirmación de cuenta por correo electrónico
- Autenticación de dos factores (MFA) con TOTP
- Códigos de recuperación para acceso de emergencia
- Notificación automática por correo al registrar un pedido
- Roles: Administrador, Vendedor, Cliente y Consulta (autorización basada en roles)
- Panel /Admin para asignar y retirar roles (solo Administrador)
- Publicación local en IIS (ver informe técnico)
- Seed automático del usuario administrador al iniciar en Development

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/)
- Cuenta de Gmail con verificación en dos pasos activada
- Proyecto OAuth 2.0 en [Google Cloud Console](https://console.cloud.google.com/)

## Configuración

Este proyecto usa **User Secrets** para las credenciales sensibles. Ningún secreto se almacena en el repositorio.

Desde la carpeta del proyecto, ejecuta:

```powershell
# Cadenas de conexión PostgreSQL
dotnet user-secrets set "ConnectionStrings:NorthwindConnection" "Host=localhost;Port=5432;Database=northwind;Username=<usuario>;Password=<clave>"
dotnet user-secrets set "ConnectionStrings:NorthwindIdentity"   "Host=localhost;Port=5432;Database=northwind;Username=<usuario>;Password=<clave>"

# Usuario administrador bootstrap
dotnet user-secrets set "BootstrapAdmin:Email"    "<correo-admin>"
dotnet user-secrets set "BootstrapAdmin:Password" "<contraseña-admin>"

# Usuario vendedor demo
dotnet user-secrets set "DemoSeller:Email" "<correo-vendedor>"
dotnet user-secrets set "DemoSeller:Password" "<clave-vendedor>"
dotnet user-secrets set "DemoCliente:Email" "<correo-cliente>"
dotnet user-secrets set "DemoCliente:Password" "<clave-cliente>"
dotnet user-secrets set "DemoConsulta:Email" "<correo-consulta>"
dotnet user-secrets set "DemoConsulta:Password" "<clave-consulta>"

# Google OAuth 2.0
dotnet user-secrets set "Authentication:Google:ClientId"     "<client-id>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<client-secret>"

# SMTP Gmail
dotnet user-secrets set "Email:SmtpHost"            "smtp.gmail.com"
dotnet user-secrets set "Email:SmtpPort"            "587"
dotnet user-secrets set "Email:Username"            "<tucorreo@gmail.com>"
dotnet user-secrets set "Email:Password"            "<contraseña-de-aplicacion>"
dotnet user-secrets set "Email:FromName"            "Northwind System"
dotnet user-secrets set "Email:NotificationAddress" "<destino-notificaciones@gmail.com>"
```

Consulta `SECRETS_TEMPLATE.md` para instrucciones detalladas sobre cómo obtener la contraseña de aplicación de Gmail y configurar las URIs de redirección de Google.

## URIs de redirección (Google Cloud Console)

```
https://localhost:7015/signin-google
http://localhost:5227/signin-google
```

## Iniciar la aplicación

```powershell
dotnet run --launch-profile https
```

La app queda disponible en **https://localhost:7015**

## Estructura del proyecto

```
NorthwindWeb/
├── Controllers/        # MVC Controllers (Customers, Orders, Products)
├── Models/             # Modelos de la base de datos Northwind
├── Views/              # Vistas Razor
├── Data/               # DbContexts y Migrations
├── Services/           # SmtpEmailSender, OrderNotificationService, EmailTemplateService
├── Security/           # IdentitySeed (seed inicial de roles y admin)
├── Areas/Identity/     # Páginas de Identity (Login, Register, MFA, etc.)
├── appsettings.json    # Configuración base (sin secretos)
└── SECRETS_TEMPLATE.md # Guía de configuración de secrets
```

## Universidad de las Fuerzas Armadas ESPE
Ingeniería en Tecnologías de la Información
