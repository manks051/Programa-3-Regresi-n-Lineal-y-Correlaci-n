# Programa 3: Regresión Lineal Simple y Correlación (PSP1)

Aplicación de consola desarrollada en **C# (.NET 10.0)** bajo el marco metodológico **Personal Software Process (PSP1)** para el programa **Análisis y Desarrollo de Software (Ficha 3171695 - SENA)**.

## Descripción

Dado un conjunto de $n$ pares ordenados $(x_i, y_i)$ almacenados en una lista enlazada propia (reutilizada del Programa 1), el sistema calcula mediante mínimos cuadrados ordinarios:

- **Intercepto ($\beta_0$)** y **pendiente ($\beta_1$)** de la recta de regresión lineal.
- **Coeficiente de correlación lineal ($r$)** y **coeficiente de determinación ($r^2$)**.
- **Proyección estimada ($y_k = \beta_0 + \beta_1 \cdot x_k$)** para un valor de entrada $x_k$ (con valor estándar $x_k = 386$).

## Requisitos

- **.NET 10.0 SDK** o superior.
- **Visual Studio 2022 / 2026** o terminal con `dotnet CLI`.

## Estructura del Proyecto (Arquitectura POO)

```text
Programa 3 Regresión Lineal y Correlación/
├── Models/
│   ├── ParDatos.cs                 # Nodo/modelo para almacenar cada par (X, Y)
│   ├── ListaEnlazadaPares.cs       # Lista enlazada propia reutilizada del Programa 1
│   └── ResultadoRegresion.cs       # Encapsula β0, β1, r, r², xk y yk
├── Services/
│   ├── LectorParesDatos.cs         # Lectura y validación desde archivo (.txt/.csv) o teclado
│   └── CalculadoraRegresion.cs     # Lógica matemática de regresión lineal y correlación
├── Data/                           # Archivos de prueba basados en la Tabla 8.3 (PSP)
└── Program.cs                      # Menú principal e interacción por consola
