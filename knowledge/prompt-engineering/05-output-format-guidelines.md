---
id: pe-output-format-guidelines-v1
title: Reglas para definir el formato de salida
project: prompt-coach
category: prompt-engineering
document_type: guideline
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - formato
  - salida-estructurada
  - json
  - secciones
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Reglas para definir el formato de salida

El formato de salida determina cómo debe organizarse la respuesta. Debe elegirse según el uso posterior del resultado.

## Formatos frecuentes

- Secciones Markdown para análisis explicativos.
- Tabla para comparaciones homogéneas.
- Lista numerada para procedimientos ordenados.
- Código completo cuando el resultado debe ejecutarse o integrarse.
- JSON cuando otra parte del sistema consumirá la respuesta.
- Lista de verificación para revisiones y validaciones.

## Contrato de salida

Cuando la respuesta será procesada por código, el formato debe funcionar como un contrato. Debe definir:

- nombres de campos;
- tipos esperados;
- campos obligatorios y opcionales;
- valores permitidos;
- comportamiento cuando falta información;
- prohibición de texto fuera de la estructura, cuando corresponda.

## Selección del formato

El formato debe responder a estas preguntas:

1. ¿Quién consumirá la respuesta?
2. ¿Se leerá manualmente o será procesada por software?
3. ¿Debe compararse con otras respuestas?
4. ¿Necesita copiarse, ejecutarse o almacenarse?
5. ¿Qué nivel de detalle es útil?

## Formatos deficientes

`Dame una respuesta ordenada` es ambiguo. Una especificación adecuada sería:

`Organiza la respuesta en Diagnóstico, Problemas encontrados, Código propuesto, Riesgos y Plan de pruebas.`

## Salida estructurada

Solicitar JSON no garantiza que la respuesta sea válida. La aplicación debe validar el resultado contra un esquema y manejar errores de parseo o campos ausentes.
