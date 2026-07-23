---
id: pe-transformations-v1
title: Ejemplos de transformación de solicitudes
project: prompt-coach
category: prompt-engineering
document_type: example-catalog
version: 1.0.0
language: es
status: approved
origin: class-01
intended_use: rag
tags:
  - ejemplos
  - transformacion
  - antes-despues
  - prompt-final
sources:
  - id: microsoft-sk-prompts
    url: https://learn.microsoft.com/en-us/semantic-kernel/concepts/prompts/
---

# Ejemplos de transformación de solicitudes

## Optimización de SQL

### Solicitud inicial

`Ayúdame a mejorar este stored procedure.`

### Información necesaria

- Motor y versión de base de datos.
- Código del procedimiento.
- Problema observado y métricas.
- Volumen y frecuencia de ejecución.
- Restricciones de cambios.
- Resultado funcional que debe mantenerse.
- Formato de respuesta esperado.

### Prompt transformado

```text
Actúa como especialista sénior en rendimiento de SQL Server.

## Objetivo
Analiza el procedimiento almacenado proporcionado y propón cambios que reduzcan su tiempo de ejecución sin alterar el resultado funcional.

## Entorno
- Motor: SQL Server 2022
- Volumen aproximado: 15 millones de filas
- Frecuencia: 300 ejecuciones por hora

## Restricciones
- No crear tablas nuevas.
- Se permite proponer índices.
- Mantener el conjunto y significado de los resultados.

## Entrada
[PROCEDIMIENTO_ALMACENADO]
...
[/PROCEDIMIENTO_ALMACENADO]

## Tareas
1. Identifica los principales problemas.
2. Explica el impacto de cada problema.
3. Propón una versión optimizada.
4. Sugiere índices y justifica su orden.
5. Define un plan de comparación.

## Formato de salida
- Diagnóstico
- Cambios propuestos
- Código
- Índices
- Riesgos
- Plan de pruebas
```

## Refactorización de C#

### Solicitud inicial

`Haz este servicio más limpio.`

### Prompt transformado

```text
Actúa como desarrollador sénior de .NET.

## Objetivo
Refactoriza el servicio proporcionado para reducir duplicación y mejorar mantenibilidad, conservando su comportamiento funcional.

## Contexto
- Plataforma: .NET 8
- Aplicación: ASP.NET Core
- Pruebas existentes: unitarias con xUnit

## Restricciones
- No modificar las interfaces públicas.
- No agregar paquetes externos.
- Mantener compatibilidad con las pruebas actuales.

## Entrada
[CÓDIGO_CSHARP]
...
[/CÓDIGO_CSHARP]

## Tareas
1. Identifica problemas de diseño y legibilidad.
2. Propón la refactorización.
3. Entrega el código completo modificado.
4. Explica los cambios y riesgos.
5. Sugiere pruebas adicionales.
```

## Regla de uso de ejemplos

Los ejemplos muestran patrones de estructura, no valores que deban copiarse automáticamente. Los datos concretos solo pueden incluirse cuando provienen del usuario o de una fuente confiable asociada a la sesión.
