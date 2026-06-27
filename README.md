# Sistema de Gestión de Almacén Bilingüe en C#

Este proyecto consiste en una aplicación de consola desarrollada en **C#** y **.NET 8**, diseñada siguiendo los principios de la **Programación Orientada a Objetos (POO)**. Su objetivo principal es simular la gestión y el control del inventario de un almacén logístico internacional, ofreciendo una interfaz dinámica y bilingüe (español/ruso).

##  Características principales

* **Soporte multilingüe integrado:** Al iniciar la aplicación, el usuario puede seleccionar el idioma de la interfaz (`Español` o `Русский`). Toda la experiencia de usuario (menús, listados, alertas y mensajes de error) se adapta automáticamente al idioma seleccionado.
* **Gestión del inventario en tiempo real:** Permite consultar los productos disponibles, registrar nuevos artículos y actualizar el stock de forma interactiva.
* **Control automático del stock mínimo:** Mediante consultas LINQ, el sistema verifica automáticamente si las existencias de un producto han caído por debajo del nivel mínimo establecido, asignándole el estado de **[REPOSICIÓN REQUERIDA]**.
* **Filtrado de productos críticos:** Incluye una opción específica para mostrar únicamente los productos que requieren reposición.
* **Validación robusta de datos:** Implementa manejo de excepciones (`try-catch`) y una clase de servicio (`Validator`) encargada de validar las entradas del usuario, evitando errores como valores negativos o texto en campos numéricos.

##  Arquitectura del código

El proyecto está organizado siguiendo el principio de separación de responsabilidades:

1. **`Models/Product.cs`**: Clase que representa la entidad **Producto**. Contiene sus propiedades (ID, nombre, stock y stock mínimo), así como la lógica relacionada con la actualización del inventario, la comprobación del nivel de stock y el formato de salida localizado.
2. **`Repositories/InventoryRepository.cs`**: Repositorio encargado de almacenar los productos en memoria, simulando una base de datos durante la ejecución de la aplicación.
3. **`Services/Validator.cs`**: Servicio responsable de validar los datos introducidos por el usuario para garantizar la integridad de la información.
4. **`Program.cs`**: Punto de entrada de la aplicación. Gestiona el menú principal, la selección del idioma y el flujo general del programa.

##  Requisitos y ejecución

* **Entorno:** .NET SDK 8.0 o superior.
* **Ejecución:** Ejecuta el siguiente comando desde la carpeta del proyecto (`ConsoleApp1`):

```bash
dotnet run
```
