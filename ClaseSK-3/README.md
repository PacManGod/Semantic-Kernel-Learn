# ClaseSK-3: flujo con plantillas YAML
Este ejemplo amplía ClaseSK-2. En lugar de usar un único prompt en el código,
organiza el comportamiento de Prompt Coach en archivos YAML fáciles de leer y
modificar.

## ¿Qué hace?
Después de recibir una solicitud, el programa ejecuta cuatro pasos:

1. **Analizar**: identifica el objetivo, el contexto y la información faltante.
2. **Preguntar**: genera preguntas que ayudan a completar la solicitud.
3. **Componer**: crea un prompt final usando el contexto adicional.
4. **Evaluar**: revisa la calidad del prompt generado.

## Ejecutar
Desde la raíz del repositorio:

```powershell
$env:AI__ApiKey = "tu-clave-de-api"
dotnet run --project .\ClaseSK-3\ClaseSK-3.csproj
```

Cuando el programa pida `Contexto adicional:`, escribe los datos que puedas
aportar o `sin datos` si no los tienes.

## Plantillas de prompt
Las plantillas están en `Prompts/PromptCoach/`.

- `AnalyzeRequest.yaml`: analiza la solicitud original.
- `GenerateQuestions.yaml`: propone preguntas de seguimiento.
- `ComposeFinalPrompt.yaml`: compone el prompt final.
- `EvaluatePrompt.yaml`: evalúa el resultado.

Cada archivo YAML define sus variables de entrada y sus propios
`execution_settings`, como la temperatura y el máximo de tokens. Así cada paso
puede tener una configuración adecuada a su objetivo.

Al iniciar, el programa valida que las cuatro plantillas existan y que no haya
nombres duplicados. También carga plantillas YAML ubicadas en subcarpetas.

## Archivos importantes
- `Program.cs`: coordina los cuatro pasos y la interacción de consola.
- `PromptFunctionCatalog.cs`: busca, carga y valida las plantillas YAML.
- `Prompts/PromptCoach/`: contiene las funciones de prompt.
- `appsettings.json`: proveedor y modelo usados por defecto.
- `appsettings.Local.json`: configuración opcional de tu equipo, ignorada por
  Git.

## Cómo extenderlo
Puedes crear una nueva plantilla `.yaml` dentro de `Prompts/PromptCoach` o una
subcarpeta. Si agregas un paso nuevo al flujo, actualiza también `Program.cs`
para invocarlo. Conserva los nombres de las cuatro plantillas actuales porque
son obligatorios.

Consulta la [guía de inicio](../docs/guia-de-inicio.md) para la configuración y
solución de errores frecuentes.
