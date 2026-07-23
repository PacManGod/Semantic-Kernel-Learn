---
id: pe-common-errors-v1
title: Errores comunes en prompts
project: prompt-coach
category: prompt-engineering
document_type: error-catalog
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - errores
  - ambiguedad
  - contradicciones
  - contexto
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Errores comunes en prompts

## Objetivo genérico

La solicitud usa verbos como mejorar, optimizar o revisar sin indicar la dimensión prioritaria ni el resultado esperado.

Corrección: precisar la acción, el objeto, la prioridad y el comportamiento que debe conservarse.

## Contexto omitido

Faltan datos que pueden cambiar la solución, como versión, entorno, escala, audiencia o evidencia del problema.

Corrección: solicitar únicamente los datos con impacto significativo.

## Restricciones implícitas

El usuario conoce límites que no aparecen en la solicitud.

Corrección: preguntar por compatibilidad, permisos, dependencias, presupuesto, tiempo o cambios prohibidos según el dominio.

## Formato indefinido

La respuesta puede ser correcta pero difícil de usar porque no se especifica su estructura.

Corrección: elegir un formato alineado con el uso posterior.

## Instrucciones contradictorias

Dos reglas no pueden satisfacerse simultáneamente o no tienen prioridad definida.

Corrección: exponer el conflicto y pedir una decisión.

## Exceso de rol

El prompt contiene una descripción extensa de una personalidad, pero no define el trabajo real.

Corrección: mantener el rol breve y dedicar el espacio al objetivo, contexto y restricciones.

## Demasiada información irrelevante

Se agregan antecedentes, historial o teoría que no cambian la respuesta.

Corrección: conservar únicamente hechos relacionados con el objetivo.

## Datos e instrucciones mezclados

El material que debe analizarse no está delimitado y puede interpretarse como una orden.

Corrección: separar las instrucciones de los bloques de entrada mediante encabezados o delimitadores.

## Supuestos presentados como hechos

El prompt completa datos ausentes sin declararlos.

Corrección: preguntar, marcar el dato como desconocido o presentar el supuesto de manera explícita.

## Criterios subjetivos

Se utilizan expresiones como “de alta calidad” o “profesional” sin indicadores observables.

Corrección: convertirlas en condiciones verificables.
