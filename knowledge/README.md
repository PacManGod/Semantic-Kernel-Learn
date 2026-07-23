---
id: knowledge-readme
intended_use: documentation-only
ingest: false
---

# Knowledge

Esta carpeta contiene conocimiento operativo recuperable por Prompt Coach.

## Colección de Clase 1

1. `prompt-coach/01-operational-scope.md`
2. `prompt-engineering/01-prompt-anatomy.md`
3. `prompt-engineering/02-objective-guidelines.md`
4. `prompt-engineering/03-context-guidelines.md`
5. `prompt-engineering/04-constraints-guidelines.md`
6. `prompt-engineering/05-output-format-guidelines.md`
7. `prompt-engineering/06-acceptance-criteria-guidelines.md`
8. `prompt-engineering/07-prompt-quality-rubric.md`
9. `prompt-engineering/08-common-prompt-errors.md`
10. `prompt-engineering/examples/01-prompt-transformations.md`

## Política de ingestión

- Ingerir solamente documentos con `intended_use: rag` y `status: approved`.
- Excluir `README.md`, archivos de `docs/` y cualquier contenido de `archive/`.
- Conservar el `id` y la `version` como metadatos del vector.
- Usar el encabezado como límite natural de fragmentación.
- No combinar fragmentos de archivos con categorías diferentes.
- Registrar el hash del contenido para detectar cambios.

## Contenido que no se incluye

Los fundamentos generales sobre qué es un LLM, tokens, temperatura o dinámica académica permanecen en `docs/`. No son necesarios para que Prompt Coach construya prompts y producirían ruido en la recuperación del MVP.
