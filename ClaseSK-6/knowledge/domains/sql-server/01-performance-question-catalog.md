---
id: sql-server-performance-questions-v1
title: Preguntas para optimización de SQL Server
category: sql-server
version: 1.0.0
status: approved
intended_use: rag
---

# Preguntas para optimización de SQL Server

## Entorno

Conviene conocer el motor y la versión exacta. Algunas características y recomendaciones dependen de la versión de SQL Server y del nivel de compatibilidad de la base de datos.

## Problema observado

Se debe preguntar por el síntoma medible: tiempo de ejecución, CPU, lecturas lógicas, bloqueos, esperas, consumo de memoria o variación entre ejecuciones.

## Código y plan de ejecución

El procedimiento almacenado o la consulta son entradas principales. El plan de ejecución real ayuda a identificar estimaciones incorrectas, operaciones costosas y accesos a datos.

## Volumen y distribución

Se debe conocer el número aproximado de filas, el crecimiento esperado, la selectividad de los filtros y si existen valores muy frecuentes o atípicos.

## Índices

Debe confirmarse si se pueden crear, modificar o eliminar índices. También es útil conocer los índices existentes y su uso.

## Restricciones

Preguntar si se puede cambiar el contrato del procedimiento, crear objetos auxiliares, usar tablas temporales, modificar el esquema o cambiar el resultado funcional.

## Resultado esperado

El prompt puede solicitar diagnóstico, código propuesto, índices sugeridos, riesgos, plan de pruebas y forma de comparar antes y después.
