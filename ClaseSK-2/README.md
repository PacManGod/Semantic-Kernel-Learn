# ClaseSK-2: análisis inicial
Este es el primer ejemplo de Prompt Coach. Su objetivo es enseñarte cómo enviar
un prompt desde una aplicación de consola con Semantic Kernel.

## ¿Qué hace?
Recibe una solicitud del usuario y devuelve:

- el objetivo que entiende;
- el dominio probable;
- la información que ya tiene;
- la información que falta;
- preguntas para continuar;
- una indicación de si ya es posible crear el prompt final.

No intenta resolver el problema original. Su trabajo es identificar qué hace
falta para formular una mejor solicitud.

## Ejecutar
Desde la raíz del repositorio:

```powershell
$env:AI__ApiKey = "tu-clave-de-api"
dotnet run --project .\ClaseSK-2\ClaseSK-2.csproj
```

Escribe una solicitud cuando aparezca `Usuario:`. Para finalizar, escribe
`salir`.

## Archivos importantes
- `Program.cs`: configuración de Semantic Kernel, prompt del sistema y ciclo de
  consola.
- `appsettings.json`: proveedor y modelo usados por defecto.
- `appsettings.Local.json`: configuración opcional solo para tu equipo. No se
  incluye en Git.

## Siguiente paso
Pasa a [ClaseSK-3](../ClaseSK-3/README.md) para separar el proceso en varias
plantillas YAML.
