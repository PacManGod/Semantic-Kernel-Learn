---
id: pe-constraints-guidelines-v1
title: Reglas para identificar restricciones
project: prompt-coach
category: prompt-engineering
document_type: guideline
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - restricciones
  - limites
  - compatibilidad
  - prioridades
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Reglas para identificar restricciones

Una restricción establece un límite que la respuesta debe respetar. Las restricciones reducen soluciones inviables y permiten evaluar el resultado.

## Tipos de restricciones

### Técnicas

Versiones, plataformas, bibliotecas permitidas, límites de memoria, contratos de API, compatibilidad y arquitectura existente.

### Funcionales

Comportamientos que deben mantenerse, reglas de negocio, resultados esperados y casos que no pueden alterarse.

### Operativas

Tiempo disponible, presupuesto, permisos, infraestructura, frecuencia de ejecución y capacidad del equipo.

### Seguridad y privacidad

Datos que no deben exponerse, operaciones prohibidas, requisitos de autenticación, políticas de acceso y tratamiento de información sensible.

### Formato y comunicación

Idioma, extensión, tono, estructura, audiencia y nivel de detalle.

## Propiedades de una restricción útil

Debe ser específica, relevante y verificable. La frase `sin cambiar nada importante` no es una restricción verificable. Una versión adecuada sería `mantén el contrato público de los endpoints y el esquema de las respuestas HTTP`.

## Conflictos entre restricciones

Si dos restricciones son incompatibles, el sistema debe señalarlas y solicitar una prioridad. No debe ocultar el conflicto ni seleccionar silenciosamente una condición.

Ejemplo:

- Entregar una explicación exhaustiva.
- Limitar la respuesta a cinco líneas.

La solución requiere priorizar brevedad o exhaustividad, o redefinir el formato.

## Restricciones desconocidas

El sistema no debe crear restricciones basándose únicamente en prácticas comunes. Puede sugerirlas como opciones, pero debe distinguir una sugerencia de una condición confirmada por el usuario.
