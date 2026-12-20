
# Agenda telefónica

## Datos académicos

- **Institución:** Universidad Estatal Amazónica
- **Materia:** Estructura de Datos
- **Paralelo:** D
- **Estudiante:** Josue Batallas
- **Actividad:** Informe experimental – Práctica N.º 1

## Descripción del proyecto

Para realizar esta práctica decidí desarrollar una agenda telefónica utilizando el lenguaje de programación C# y Visual Studio Code, con la finalidad de aplicar los conocimientos adquiridos en la materia de Estructura de Datos.

El programa permite registrar y consultar información de diferentes contactos, como nombres, números telefónicos, correos electrónicos, edades, categorías y contactos favoritos.

## Funciones del programa

- Registrar contactos.
- Visualizar los contactos registrados.
- Buscar contactos por su nombre.
- Generar reportes por categorías y contactos favoritos.
- Validar los datos ingresados.
- Salir del programa.

## Estructuras de datos utilizadas

- **Vector:** permite almacenar hasta 100 contactos.
- **Matriz:** permite organizar la información del reporte.
- **Struct:** permite agrupar los datos de cada contacto.
- **Clases:** permiten organizar el código y aplicar la encapsulación.

## Organización de los archivos

| Archivo | Función |
|---|---|
| Contacto.cs | Define los datos de cada contacto. |
| Agenda.cs | Administra los contactos y genera los reportes. |
| MenuAgenda.cs | Controla el menú y la validación de datos. |
| Program.cs | Inicia la ejecución del programa. |
| AgendaTelefonica.csproj | Contiene la configuración del proyecto. |

## Requisitos

- .NET SDK 10.0.
- Visual Studio Code (opcional).

## Cómo ejecutar el programa

1. Descargar o clonar el repositorio.
2. Abrir la carpeta del proyecto en Visual Studio Code.
3. Abrir la terminal dentro de la carpeta.
4. Ejecutar el siguiente comando:

```bash
dotnet run
```

5. Seleccionar una de las opciones del menú.

## Limitaciones y posibles mejoras

Durante las pruebas realizadas pude comprobar que los contactos se almacenan temporalmente en la memoria, por lo que la información se pierde al cerrar el programa.

Como una posible mejora a futuro, considero que se podría implementar el almacenamiento mediante archivos o una base de datos, además de incorporar nuevas funciones para modificar y eliminar contactos.

## Conclusión

Mediante este proyecto pude comprender la importancia de las estructuras de datos dentro de la programación y cómo estas permiten organizar la información para resolver problemas de la vida cotidiana.
