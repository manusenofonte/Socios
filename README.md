# 🤖 Asistente Virtual - Club Atlético Independiente de Dolores

Sistema de gestión de consultas automatizadas (Chatbot) desarrollado para el **CAI Dolores**. El proyecto integra un chatbot inteligente capaz de responder dudas sobre cuotas, trámites y actividades del club, consultando una base de datos en tiempo real.

## 🛠️ Stack Tecnológico

* **Frontend:** Angular 17+ (TypeScript, SCSS)
* **Backend:** .NET 8 Web API (C#)
* **Base de Datos:** SQL Server 
* **ORM:** Entity Framework Core
* **Estilos:** CSS3 / Flexbox

## 🚀 Funcionalidades Principales

* **Búsqueda Inteligente:** Lógica implementada en el Backend para detectar palabras clave (Keywords) en las preguntas de los socios.
* **UX Fluida:** Interfaz de chat con indicadores de carga (spinner) y retardo artificial de respuesta para simular interacción humana.
* **Arquitectura Monorepo:** Estructura organizada que contiene tanto el cliente (Angular) como el servidor (API) en un único repositorio.
* **Base de Datos Dinámica:** Gestión de FAQs escalable directamente desde tablas de SQL Server.

## 📋 Estructura del Proyecto

```text
/
├── SociosDev.API/          # Backend en .NET 8
│   ├── Controllers/        # Lógica de los endpoints (FaqController)
│   ├── Database/           # Script .sql para recrear la base de datos
│   └── appsettings.json    # Configuración de conexión a SQL
└── socios-frontend/        # Interfaz de usuario en Angular
    ├── src/app/            # Componentes del chat y servicios
    └── ...
