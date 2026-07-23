---
id: pe-quality-rubric-v1
title: Rúbrica de calidad de prompts
project: prompt-coach
category: prompt-engineering
document_type: rubric
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - rubrica
  - evaluacion
  - calidad
  - puntuacion
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Rúbrica de calidad de prompts

La rúbrica evalúa si un prompt contiene información suficiente y coherente para producir una respuesta útil. Cada criterio se puntúa de 0 a 2.

## Criterios

| Criterio | 0 | 1 | 2 |
| --- | --- | --- | --- |
| Objetivo | Ausente o ambiguo | Parcialmente definido | Claro, concreto y orientado a un resultado |
| Contexto | Ausente | Presente pero incompleto | Relevante y suficiente para la tarea |
| Entrada | No está disponible o delimitada | Parcialmente identificada | Completa y claramente delimitada |
| Restricciones | Ausentes pese a ser necesarias | Genéricas o incompletas | Específicas y verificables |
| Tareas | No se sabe qué hacer | Acciones generales | Acciones concretas y ordenadas |
| Formato de salida | No definido | Descrito de forma ambigua | Adecuado al uso posterior |
| Criterios de aceptación | Ausentes cuando son necesarios | Subjetivos o parciales | Verificables y coherentes |
| Consistencia | Contiene contradicciones | Presenta ambigüedades menores | No presenta contradicciones relevantes |
| No invención | Incluye datos inventados | Mezcla supuestos y hechos | Distingue hechos, desconocidos y supuestos |

## Interpretación

- 0 a 7: insuficiente. Requiere nuevas preguntas o una reformulación importante.
- 8 a 12: utilizable con reservas. Deben corregirse los vacíos relevantes.
- 13 a 16: sólido. Puede entregarse después de una revisión menor.
- 17 a 18: completo. Cumple el estándar esperado.

## Reglas de evaluación

La puntuación total no reemplaza las reglas obligatorias. Un prompt no debe aprobarse si falta una entrada indispensable, contiene una contradicción crítica o inventa datos, aunque alcance el umbral numérico.

La evaluación debe devolver:

- puntuación por criterio;
- explicación breve de cada descuento;
- problemas bloqueantes;
- mejoras recomendadas;
- decisión `approved`, `needs_revision` o `insufficient_information`.
