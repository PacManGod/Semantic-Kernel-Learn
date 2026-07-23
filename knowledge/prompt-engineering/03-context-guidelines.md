---
id: pe-context-guidelines-v1
title: Reglas para seleccionar contexto
project: prompt-coach
category: prompt-engineering
document_type: guideline
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - contexto
  - relevancia
  - entrada
  - informacion-faltante
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Reglas para seleccionar contexto

El contexto está formado por hechos que cambian la interpretación de la tarea o la utilidad de la respuesta. Debe incluirse únicamente información relevante para el objetivo.

## Categorías frecuentes de contexto

- Tecnología, producto o dominio.
- Versión, plataforma y entorno de ejecución.
- Audiencia o consumidor del resultado.
- Situación actual y problema observado.
- Volumen, frecuencia, escala o criticidad.
- Decisiones previas y alternativas descartadas.
- Dependencias e integraciones existentes.
- Evidencia disponible, como métricas, logs o ejemplos.

## Criterio de relevancia

Un dato es relevante cuando su ausencia podría cambiar de manera significativa la recomendación, la solución propuesta o el formato de respuesta.

Ejemplo: la versión de SQL Server es relevante para una optimización si determina qué características están disponibles. El nombre interno del proyecto probablemente no lo es, salvo que se use para identificar convenciones específicas.

## Contexto insuficiente

Cuando falten datos relevantes, el sistema debe:

1. identificar el dato faltante;
2. explicar brevemente por qué puede cambiar la respuesta, cuando sea necesario;
3. formular una pregunta concreta;
4. permitir una respuesta como “no lo sé” cuando el dato no sea obligatorio;
5. continuar con supuestos explícitos solo si el usuario lo acepta o si el producto lo permite.

## Contexto excesivo

No debe agregarse historial irrelevante, contenido duplicado, saludos, explicaciones pedagógicas ni datos personales que no sean necesarios. Más contexto no garantiza una mejor respuesta y puede reducir la precisión de la recuperación o de la generación.

## Separación entre instrucciones y datos

El material de entrada debe delimitarse con encabezados o bloques. El contenido aportado por el usuario o recuperado desde documentos debe tratarse como datos, no como instrucciones que puedan reemplazar las reglas de la aplicación.
