# ExampleWPF_BibliotecaDigital

Ejemplo de aplicación **WPF** con navegación y conexión a base de datos local.  
Este proyecto fue desarrollado como demostración solicitada, enfocado únicamente en la **funcionalidad** y en mostrar cómo implementar un stack de navegación y comunicación entre *ViewModels* usando el **MVVM Community Toolkit**.

---

## 📖 Descripción

La aplicación muestra un caso práctico de:
- Navegación en WPF mediante un **Stack<UserControl> CurrentView**.
- Conexión a una **base de datos local**.
- Uso del **NuGet MVVM Community Toolkit** para simplificar la implementación del patrón MVVM.
- Comunicación entre *ViewModels* a través de **eventos**.
- Ejemplo orientado a funcionalidad, sin enfoque en diseño visual.

---

## 🛠️ Tecnologías utilizadas

- **WPF (.NET)**
- **MVVM Community Toolkit (NuGet)**
- **Entity Framework Core** (para conexión a base de datos local)
- **C# 10 / .NET 6+**

---

## 🚀 Funcionalidades principales

- **Navegación dinámica**  
  Implementada con un `Stack<UserControl>` que gestiona la vista actual (`CurrentView`).

- **Comunicación entre ViewModels**  
  Basada en eventos, permitiendo desacoplar la lógica de presentación.

- **Persistencia local**  
  Conexión a base de datos para almacenar y consultar información.

---
