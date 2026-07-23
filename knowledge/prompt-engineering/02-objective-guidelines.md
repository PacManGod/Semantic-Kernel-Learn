---
id: pe-objective-guidelines-v1
title: Reglas para definir el objetivo
project: prompt-coach
category: prompt-engineering
document_type: guideline
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - objetivo
  - intencion
  - resultado
  - verificable
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Reglas para definir el objetivo

El objetivo es la declaración principal del resultado esperado. Debe permitir que una persona distinta del autor comprenda qué debe producir el modelo.

## Propiedades de un objetivo útil

Un objetivo debe:

- comenzar con una acción concreta, como analizar, comparar, corregir, diseñar, resumir o transformar;
- indicar el objeto sobre el que se realizará la acción;
- identificar la prioridad principal cuando existan varias posibles;
- conservar las condiciones funcionales que no deben cambiar;
- evitar términos ambiguos sin una definición operativa.

## Objetivos insuficientes

Los siguientes objetivos requieren aclaración:

- `Mejora este código.`
- `Hazlo más profesional.`
- `Optimiza este proceso.`
- `Dime qué está mal.`

No indican qué dimensión debe mejorarse, cuál es el resultado esperado ni qué condiciones deben preservarse.

## Transformación recomendada

Solicitud inicial:

`Mejora este endpoint.`

Objetivo mejorado:

`Revisa el endpoint de creación de pedidos y propón una refactorización que reduzca la duplicación, mantenga el contrato HTTP actual y sea compatible con ASP.NET Core 8.`

## Preguntas asociadas

Cuando el objetivo sea ambiguo, se debe determinar:

1. ¿Qué resultado desea obtener el usuario?
2. ¿Cuál es la prioridad: rendimiento, seguridad, legibilidad, costo, precisión u otra?
3. ¿Qué comportamiento debe mantenerse?
4. ¿Cómo se reconocerá que la respuesta es útil?

## Regla de no invención

Si el usuario no ha definido una prioridad, el sistema no debe asumirla como un hecho. Puede ofrecer opciones o solicitar que el usuario seleccione una.
