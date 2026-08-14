---
id: pe-prompt-anatomy-v1
title: Anatomía de un prompt efectivo
category: prompt-engineering
version: 1.0.0
status: approved
intended_use: rag
---

# Anatomía de un prompt efectivo

Un prompt efectivo comunica el resultado que se necesita, la información disponible y las condiciones que deben respetarse.

## Objetivo

Describe el resultado principal con un verbo concreto. Debe indicar qué se analizará, creará, comparará o transformará.

## Contexto

Incluye hechos que condicionan la respuesta: tecnología, versión, entorno, audiencia, problema observado, volumen y decisiones ya tomadas.

## Información de entrada

Contiene el material que debe analizarse: código, texto, datos, requisitos, errores o ejemplos. Debe separarse claramente de las instrucciones.

## Restricciones

Indican límites técnicos, funcionales, legales o de estilo. Una restricción debe ser explícita y verificable.

## Tareas

Divide el trabajo en acciones concretas cuando el objetivo contiene varias operaciones. Deben ordenarse y evitar duplicidades.

## Formato de salida

Define cómo se organizará la respuesta: secciones, tabla, JSON, código o lista de pasos. Debe facilitar el uso posterior del resultado.

## Criterios de aceptación

Expresan las condiciones con las que se evaluará la respuesta. Deben poder comprobarse y evitar calificativos vagos.
