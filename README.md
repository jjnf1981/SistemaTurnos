# Sistema de Turnos de Pacientes de una Clínica

## Descripción
Aplicación de consola desarrollada en C# (.NET) para la gestión de turnos de pacientes de una clínica. Permite registrar turnos, visualizarlos, consultar por especialidad y mostrar la disponibilidad por día y horario mediante una matriz bidimensional.

## Estructura del proyecto
* `Program.cs`: Menú principal y control del flujo del programa.
* `Paciente.cs`: Clase encapsulada que representa los datos de un paciente.
* `GestionTurnos.cs`: Clase que administra el vector de turnos, la matriz de disponibilidad y las validaciones.
* `Horario.cs`: Estructura (`struct`) que agrupa día y franja horaria.

## Requisitos previos
* Tener instalado el SDK de .NET (versión 6.0 o superior).
* Opcional: Visual Studio Code con la extensión de C#.

## Cómo ejecutar el programa
1. Abrir una terminal en la carpeta raíz del proyecto.
2. Ejecutar el siguiente comando:

    dotnet run

3. El programa mostrará un menú en consola con las opciones:
   - 1. Registrar turno
   - 2. Visualizar turnos
   - 3. Consultar por especialidad
   - 4. Mostrar reporte de resumen
   - 5. Salir

## Autor
Joe Jairo Nieto Flores

## Nota sobre el uso de IA
Para el desarrollo de este proyecto se utilizó el agente ChatGPT (OpenAI) como apoyo en la generación de la estructura base del código, bajo supervisión, prueba y comprensión del estudiante.