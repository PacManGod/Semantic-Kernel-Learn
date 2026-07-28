# Semantic-Kernel-Learn
Repositorio de ejemplos cortos para aprender a usar **Semantic Kernel** con
Prompt Coach. Prompt Coach transforma una solicitud poco clara en un prompt
mejor definido.

## ¿Por dónde empiezo?

1. Lee la [guía de inicio](docs/guia-de-inicio.md).
2. Ejecuta [ClaseSK-2](ClaseSK-2/README.md) para entender el análisis de una
   solicitud en un único prompt.
3. Continúa con [ClaseSK-3](ClaseSK-3/README.md), que divide el trabajo en
   varias plantillas YAML.
4. Consulta [knowledge/](knowledge/README.md) cuando quieras profundizar en
   ingeniería de prompts.

## Estructura

- `ClaseSK-2/`: ejemplo inicial. Analiza una solicitud e identifica la
  información que falta.
- `ClaseSK-3/`: ejemplo ampliado. Analiza, formula preguntas, compone un
  prompt final y lo evalúa.
- `knowledge/`: material de consulta sobre Prompt Coach e ingeniería de
  prompts.
- `docs/`: guías prácticas para usar el repositorio.

## Inicio rápido

Necesitas el SDK de .NET 10 y una clave de API compatible con OpenAI.

En PowerShell, define la clave solo para la terminal actual:

```powershell
$env:AI__ApiKey = "tu-clave-de-api"
dotnet run --project .\ClaseSK-2\ClaseSK-2.csproj
```

No escribas la clave en archivos que vayas a subir a Git. Para más detalles,
errores frecuentes y ejemplos de interacción, consulta la
[guía de inicio](docs/guia-de-inicio.md).
