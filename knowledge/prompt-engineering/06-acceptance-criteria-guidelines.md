---
id: pe-acceptance-criteria-v1
title: Reglas para definir criterios de aceptación
project: prompt-coach
category: prompt-engineering
document_type: guideline
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - criterios-de-aceptacion
  - evaluacion
  - verificable
  - calidad
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Reglas para definir criterios de aceptación

Los criterios de aceptación permiten determinar si una respuesta cumple el objetivo. Deben describir resultados observables o comprobables.

## Características

Un criterio de aceptación debe ser:

- relevante para el objetivo;
- específico;
- verificable;
- compatible con las restricciones;
- independiente de preferencias no declaradas.

## Ejemplos

Criterio débil:

`La solución debe ser buena y limpia.`

Criterios verificables:

- Mantener el comportamiento funcional descrito en los casos de prueba.
- No modificar las rutas ni los códigos de estado del contrato HTTP.
- Explicar cada cambio propuesto y su impacto.
- Incluir un plan para comparar la implementación actual con la propuesta.
- Señalar cualquier supuesto que no pueda validarse con la información disponible.

## Derivación

Los criterios pueden derivarse de:

- el objetivo;
- las restricciones;
- el formato de salida;
- los riesgos principales;
- la audiencia;
- la forma en que se utilizará el resultado.

## Criterios ausentes

No todas las solicitudes necesitan una sección explícita de criterios de aceptación. Debe incluirse cuando ayude a reducir ambigüedad o permita evaluar objetivamente la respuesta.

## Conflictos

Un criterio que contradiga una restricción debe corregirse antes de generar el prompt final. El sistema debe señalar el conflicto en lugar de producir una solicitud internamente inconsistente.
