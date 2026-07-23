---
id: pe-prompt-anatomy-v1
title: Anatomía de un prompt efectivo
project: prompt-coach
category: prompt-engineering
document_type: guideline
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - prompt
  - estructura
  - objetivo
  - contexto
  - restricciones
  - formato
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Anatomía de un prompt efectivo

Un prompt efectivo comunica qué resultado se necesita, con qué información debe trabajar el modelo y qué condiciones debe respetar. No existe una estructura única obligatoria, pero las siguientes secciones cubren la mayoría de solicitudes técnicas y profesionales.

## Rol

Define la perspectiva o especialidad desde la que debe responder el modelo. Debe usarse cuando aporta criterios relevantes para la tarea.

Ejemplo: `Actúa como especialista sénior en rendimiento de SQL Server.`

Un rol no sustituye el contexto ni convierte automáticamente una respuesta en correcta.

## Objetivo

Describe el resultado principal que se desea obtener. Debe usar un verbo concreto y señalar el objeto de trabajo.

Ejemplo: `Analiza el procedimiento almacenado y propón cambios que reduzcan su tiempo de ejecución sin alterar su resultado funcional.`

## Contexto

Incluye hechos que condicionan la solución: tecnología, versión, entorno, audiencia, problema observado, volumen, antecedentes y decisiones ya tomadas.

## Información de entrada

Contiene el material que debe analizarse o transformarse: código, texto, datos, esquema, logs, requisitos o ejemplos. Debe delimitarse claramente para no confundirlo con instrucciones.

## Restricciones

Indican límites técnicos, funcionales, legales, temporales o de estilo. Una restricción debe ser explícita y comprobable.

Ejemplos:

- Mantener compatibilidad con .NET 8.
- No modificar el contrato público de la API.
- No crear tablas nuevas.
- No incluir dependencias adicionales.

## Tareas

Divide el trabajo en acciones concretas cuando el objetivo contiene varias operaciones. Deben ordenarse de forma lógica y evitar duplicidades.

## Formato de salida

Define cómo debe organizarse la respuesta: secciones, tabla, JSON, código, lista de pasos o extensión aproximada. El formato debe facilitar el uso posterior del resultado.

## Criterios de aceptación

Expresan las condiciones con las que se evaluará la respuesta. Deben ser verificables y no limitarse a calificativos subjetivos como “bueno” o “profesional”.

## Regla de composición

Solo deben incluirse secciones que aporten información. Una plantilla completa no obliga a rellenar todos sus apartados. La claridad tiene prioridad sobre la longitud.
