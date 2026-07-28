# Semantic-Kernel-Learn
Repositorio de ejemplos y material de estudio para aprender a usar Semantic Kernel.

## Estructura

- `knowledge/`: guías y material de referencia sobre ingeniería de prompts.
- `ClaseSK-2/`: aplicación de consola **Prompt Coach**, que analiza solicitudes y
  señala la información necesaria para construir un prompt preciso.
- `ClaseSK-3/`: evolución de Prompt Coach que organiza el flujo en cuatro
  funciones de prompt YAML: análisis, preguntas, composición y evaluación.

## Ejecutar los ejemplos de Prompt Coach

### Requisitos

- .NET SDK 10.
- Una clave de API compatible con el conector de OpenAI configurado en el
  proyecto.

### Configuración

Cada archivo `appsettings.json` contiene el proveedor y el modelo. La clave de
API se obtiene preferentemente desde la variable de entorno `AI__ApiKey`, para
evitar guardarla en archivos versionados.

En PowerShell, configúrala para la sesión actual:

```powershell
$env:AI__ApiKey = "tu-clave-de-api"
```

También puedes crear un archivo `appsettings.Local.json` dentro de cada clase
para datos locales; no debe contener secretos que se vayan a confirmar en Git.

### ClaseSK-2

```powershell
dotnet restore .\ClaseSK-2\ClaseSK-2.csproj
dotnet run --project .\ClaseSK-2\ClaseSK-2.csproj
```

### ClaseSK-3

`ClaseSK-3` carga las plantillas desde `Prompts/PromptCoach` y ejecuta el
siguiente flujo:

1. Analiza la solicitud inicial.
2. Genera preguntas de seguimiento.
3. Compone un prompt final con el contexto adicional proporcionado.
4. Evalúa el prompt contra una rúbrica de calidad.

```powershell
dotnet restore .\ClaseSK-3\ClaseSK-3.csproj
dotnet run --project .\ClaseSK-3\ClaseSK-3.csproj
```
