# Configuración de User Secrets — NorthwindWeb

Este archivo es una **guía de referencia** (NO contiene secretos reales).
Los valores sensibles se almacenan en User Secrets locales y
**no deben subirse al repositorio**.

---

## Claves requeridas

| Clave | Descripción |
|---|---|
| `ConnectionStrings:NorthwindConnection` | Cadena de conexión PostgreSQL (datos Northwind) |
| `ConnectionStrings:NorthwindIdentity` | Cadena de conexión PostgreSQL (Identity/usuarios) |
| `BootstrapAdmin:Email` | Correo del usuario administrador creado al iniciar |
| `BootstrapAdmin:Password` | Contraseña del administrador bootstrap |
| `DemoSeller:Email` | Correo del usuario vendedor demo |
| `DemoSeller:Password` | Contraseña del vendedor demo |
| `DemoCliente:Email` | Correo del usuario demo con rol Cliente |
| `DemoCliente:Password` | Contraseña del usuario demo Cliente |
| `DemoConsulta:Email` | Correo del usuario demo con rol Consulta |
| `DemoConsulta:Password` | Contraseña del usuario demo Consulta |
| `Authentication:Google:ClientId` | Client ID de OAuth 2.0 en Google Cloud Console |
| `Authentication:Google:ClientSecret` | Client Secret de OAuth 2.0 en Google Cloud Console |
| `Email:SmtpHost` | Servidor SMTP (p. ej. `smtp.gmail.com`) |
| `Email:SmtpPort` | Puerto SMTP (p. ej. `587`) |
| `Email:Username` | Cuenta de correo remitente |
| `Email:Password` | Contraseña de aplicación de Gmail (16 caracteres) |
| `Email:FromName` | Nombre visible del remitente |
| `Email:NotificationAddress` | Dirección que recibe las notificaciones de pedidos |

---

## Comandos para configurar los secrets

Ejecute desde la raíz del proyecto (`NorthwindWeb/`):

```powershell
# Cadenas de conexión PostgreSQL
dotnet user-secrets set "ConnectionStrings:NorthwindConnection" "Host=localhost;Port=5432;Database=northwind;Username=<usuario>;Password=<clave>"
dotnet user-secrets set "ConnectionStrings:NorthwindIdentity"   "Host=localhost;Port=5432;Database=northwind;Username=<usuario>;Password=<clave>"

# Usuario administrador bootstrap
dotnet user-secrets set "BootstrapAdmin:Email"    "<correo-admin>"
dotnet user-secrets set "BootstrapAdmin:Password" "<contraseña-admin>"

# Usuarios demo por rol
dotnet user-secrets set "DemoSeller:Email" "<correo-vendedor>"
dotnet user-secrets set "DemoSeller:Password" "<clave-vendedor>"
dotnet user-secrets set "DemoCliente:Email" "<correo-cliente>"
dotnet user-secrets set "DemoCliente:Password" "<clave-cliente>"
dotnet user-secrets set "DemoConsulta:Email" "<correo-consulta>"
dotnet user-secrets set "DemoConsulta:Password" "<clave-consulta>"

# Google OAuth 2.0
dotnet user-secrets set "Authentication:Google:ClientId"     "<client-id>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<client-secret>"

# SMTP (Gmail)
dotnet user-secrets set "Email:SmtpHost"            "smtp.gmail.com"
dotnet user-secrets set "Email:SmtpPort"            "587"
dotnet user-secrets set "Email:Username"            "<tucorreo@gmail.com>"
dotnet user-secrets set "Email:Password"            "<contraseña-de-aplicacion-16-chars>"
dotnet user-secrets set "Email:FromName"            "Northwind System"
dotnet user-secrets set "Email:NotificationAddress" "<destino-notificaciones@gmail.com>"
```

---

## Cómo obtener una Contraseña de Aplicación de Gmail

Gmail no permite usar la contraseña normal de la cuenta desde aplicaciones externas.
Se requiere una **Contraseña de aplicación**:

1. Ir a: <https://myaccount.google.com/security>
2. Activar **Verificación en dos pasos** si no está activa.
3. Buscar **"Contraseñas de aplicaciones"** (en el mismo menú de seguridad).
4. Seleccionar **"Otra (nombre personalizado)"** → escribir `NorthwindWeb`.
5. Copiar la contraseña de **16 caracteres** generada (formato: `xxxx xxxx xxxx xxxx`).
6. Usarla como valor de `Email:Password`.

---

## Cómo agregar las URIs de redirección en Google Cloud Console

Para que el inicio de sesión con Google funcione, las siguientes URIs
deben estar registradas en la consola:

1. Ir a: <https://console.cloud.google.com/>
2. Seleccionar el proyecto → **APIs y servicios → Credenciales**.
3. Hacer clic en el cliente OAuth creado → **Editar**.
4. En **"URIs de redireccionamiento autorizados"**, agregar:

```
https://localhost:7015/signin-google
http://localhost:5227/signin-google
```

5. Guardar.

> Si Google OAuth no está configurado, la aplicación inicia normalmente
> y el botón de inicio de sesión con Google simplemente no aparece.

---

## Usuarios creados al iniciar en Development

Al iniciar en Development, el seed crea los 4 roles y un usuario por rol (Administrador, Vendedor, Cliente y Consulta) con los correos y contraseñas definidos en User Secrets. En producción (IIS) el seed no se ejecuta y los secretos se entregan mediante variables de entorno (por ejemplo `ConnectionStrings__NorthwindConnection` y `ConnectionStrings__NorthwindIdentity`).

---

## Verificar la configuración

```powershell
dotnet user-secrets list
```

## Iniciar la aplicación

```powershell
dotnet run --launch-profile https
# La app queda disponible en https://localhost:7015
```

En producción (IIS), los User Secrets no se cargan: usar variables de entorno de la máquina o Azure Key Vault.
