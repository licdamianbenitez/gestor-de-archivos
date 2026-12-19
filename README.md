# Gestor de archivos y carpetas compartidas

Proyecto de portfolio inspirado en el parcial de Programación con Objetos de la UNAJ y en el código trabajado en la conversación **Programación Orientada a Objetos**. Es una versión ampliada, reconstruida desde los fragmentos de código conservados en el chat, no una copia de la entrega del parcial. Los datos son ficticios.

## Cómo ejecutarlo

Requiere el SDK de **.NET 8** y no usa paquetes externos. Abrí `GestorArchivos.sln` en un IDE con soporte para .NET 8 o ejecutá desde esta carpeta:

```bash
dotnet build GestorArchivos.sln
dotnet run --project GestorArchivos.csproj
dotnet run --project GestorArchivos.csproj -- --self-test
```

El código usa sintaxis compatible con C# 5 para que sea fácil de seguir. La solución de este ZIP apunta a .NET 8; no está preparada para abrir en SharpDevelop.

## Qué hace

- Carga diez archivos ficticios entre dos carpetas. Los nombres TXT/JPG son etiquetas de demostración y no restringen el formato.
- Permite guardar, agregar, consultar, listar, buscar por nombre completo y eliminar un archivo **del modelo en memoria**. No lee, escribe ni borra archivos reales ni conserva cambios al cerrar.
- Muestra la cantidad y el tamaño total de cada carpeta. El total se actualiza en la clase que posee la colección y no puede modificarse desde el menú.
- Evita duplicados por nombre **más extensión** dentro de cada carpeta, sin distinguir mayúsculas. Dos archivos con el mismo nombre y distintas extensiones son válidos.
- Usa `ValueError` y reintenta si se ingresa un tamaño inválido.
- Lista los TXT con una búsqueda recursiva desde `Program`. La recursión divide el rango de índices a la mitad y termina con una carpeta vacía o un archivo.
- Los permisos son una regla del simulador, no permisos de Windows. Las dos carpetas de la demo permiten escrituras; los casos de solo lectura están cubiertos por las pruebas.

### Recorrido sugerido

1. Elegí **2** para ver el resumen y **4** para mostrar los cuatro TXT.
2. Elegí **1**, seleccioná la primera carpeta y cargá `informe`, `150`, `txt`.
3. Elegí **8** y buscá `informe.txt`. Con **6** podés ver el archivo por su índice y con **7** eliminarlo.
4. Probá guardar ese nombre dos veces y verificá que el total no se incremente con el duplicado.

## Diseño

```mermaid
classDiagram
    Carpeta <|-- CarpetaCompartida
    Carpeta "1" o-- "0..*" Archivo
    Program ..> CarpetaCompartida
    Program ..> ValueError
    class Carpeta {
        +AgregarArchivo(Archivo) bool
        +EliminarArchivo(Archivo) bool
        +ExisteArchivo(string) bool
        +CantArchivos() int
        +VerArchivo(int) Archivo
    }
    class CarpetaCompartida {
        +PermisoAcceso
        +GuardarArchivo(Archivo) bool
    }
    class Archivo {
        +Nombre
        +Tamanio
        +Extension
    }
```

## English overview

A Spanish-language, in-memory C# console app for file and shared-folder metadata. It demonstrates inheritance, encapsulation, input validation, simulated write access, and recursive filtering. Run with .NET 8; the project does not read or modify the real file system. See the commands above for the built-in tests.
