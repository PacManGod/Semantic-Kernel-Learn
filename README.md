# Semantic-Kernel-Learn
Repositorio de ejemplos y material de estudio para aprender a usar Semantic Kernel.

## Estructura

- `knowledge/`: guías y material de referencia sobre ingeniería de prompts.
- `ClaseSK-2/`: aplicación de consola **Prompt Coach**, que analiza solicitudes y
  señala la información necesaria para construir un prompt preciso.

## Ejecutar Prompt Coach

### Requisitos

- .NET SDK 10.
- Una clave de API compatible con el conector de OpenAI configurado en el
  proyecto.

### Configuración

El archivo `ClaseSK-2/appsettings.json` contiene el proveedor y el modelo. La
clave de API se obtiene preferentemente desde la variable de entorno
`AI__ApiKey`, para evitar guardarla en archivos versionados.

En PowerShell, configúrala para la sesión actual:

```powershell
$env:AI__ApiKey = "tu-clave-de-api"
```

También puedes crear `ClaseSK-2/appsettings.Local.json` para datos locales; no
debe contener secretos que se vayan a confirmar en Git.

### Comandos

```powershell
dotnet restore .\ClaseSK-2\ClaseSK-2.csproj
dotnet run --project .\ClaseSK-2\ClaseSK-2.csproj
```
