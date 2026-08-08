# Guía de inicio
Esta guía explica cómo ejecutar los ejemplos de Prompt Coach por primera vez.
No necesitas conocer Semantic Kernel para seguir estos pasos.

## 1. Requisitos
- Instala el SDK de .NET 10.
- Ten una clave de API compatible con OpenAI.
- Abre PowerShell en la carpeta raíz del repositorio.

Comprueba que .NET está disponible:

```powershell
dotnet --version
```

## 2. Configura la clave de API
La forma más segura para una prueba local es usar una variable de entorno.
Ejecuta este comando en la misma terminal donde ejecutarás el proyecto:

```powershell
$env:AI__ApiKey = "tu-clave-de-api"
```

La clave solo existe mientras esa terminal esté abierta. No la copies en
`appsettings.json` ni la confirmes en Git.

Los ejemplos ya incluyen el proveedor y el modelo en su archivo
`appsettings.json`. Si necesitas cambiarlos solo en tu equipo, crea
`appsettings.Local.json` dentro de la clase correspondiente. Ese archivo está
ignorado por Git.

## 3. Ejecuta el primer ejemplo
`ClaseSK-2` recibe una solicitud y muestra qué información hace falta para
crear un buen prompt.

```powershell
dotnet run --project .\ClaseSK-2\ClaseSK-2.csproj
```

Cuando aparezca `Usuario:`, prueba con:

```text
Necesito una página web para mi negocio.
```

El programa indica el objetivo inferido, la información disponible y los datos
que deberías aclarar. Escribe `salir` para cerrar el programa.

## 4. Ejecuta el flujo completo
`ClaseSK-3` usa cuatro plantillas para convertir una solicitud en un prompt
final evaluado.

```powershell
dotnet run --project .\ClaseSK-3\ClaseSK-3.csproj
```

El flujo es:

1. Analiza tu solicitud.
2. Propone preguntas de seguimiento.
3. Te pide el contexto adicional que tengas.
4. Construye y evalúa un prompt final.

Puedes responder `sin datos` cuando no tengas información adicional. Para
detalles de cada paso, consulta [ClaseSK-3](../ClaseSK-3/README.md).

## Errores frecuentes
### Falta la clave de API
Define `AI__ApiKey` en PowerShell antes de ejecutar el proyecto:

```powershell
$env:AI__ApiKey = "tu-clave-de-api"
```

### Falta el modelo
Revisa que `AI:Modelo` exista en `appsettings.json` o
`appsettings.Local.json`.

### No se encuentra el SDK
Instala el SDK de .NET 10 y abre una terminal nueva. Después vuelve a ejecutar
`dotnet --version`.

### Quiero detener la aplicación
Escribe `salir` en la consola o usa `Ctrl+C`.
