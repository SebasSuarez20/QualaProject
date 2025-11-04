# Backend - Sistema Administrativo (ASP.NET Core 6.0)

## Descripción General

Este backend es una API construida con **ASP.NET Core 6.0** siguiendo la arquitectura **DDD (Domain Driven Design)**, diseñada para soportar posibles microservicios en un entorno productivo. La API centraliza la lógica de negocio, manejo de datos y auditoría, facilitando escalabilidad, mantenibilidad y trazabilidad de operaciones.

Cuenta con módulos específicos para la gestión de usuarios, sucursales y monedas, con roles y permisos, además de funcionalidades como manejo de imágenes, auditoría y criptografía.

---

## Estructura del Proyecto

### 1. Controllers
- Punto de entrada de la API.
- Gestiona las rutas HTTP y retorna respuestas al cliente.
- Cada controller está **autorizado por roles**, evitando que usuarios sin permisos accedan a recursos sensibles.
- Cada controller está vinculado a un servicio específico, respetando la separación de responsabilidades.

### 2. Extensions
- Centraliza configuraciones globales:
  - Inyección de dependencias.
  - Integración de **CORS**.
  - Configuración de **JWT**.
  - Middleware global.

### 3. Domain
- **Common**: clases globales o abstractas, siguiendo principios SOLID.
- **DTOs**: objetos de transferencia que permiten una respuesta tipada y controlada al cliente.
- **Entities**: modelos base de la base de datos.
- **Response**: clase genérica `<T>` para estructurar respuestas consistentes.
- **Services**: lógica de negocio implementada mediante interfaces que dependen de repositorios.
- Soporte de **Automapper** para conversión de objetos.
- Arquitectura pensada para manejar cada modelo como un servicio independiente, con su repositorio, modelo, interfaz y controller.

### 4. Infrastructure
- Repositorios implementados con **Dapper**, utilizando procedimientos almacenados (SP).
- Manejo de excepciones, incluyendo **SqlException**.
- Soporte de multi-result en SPs, ideal para paginación y consultas complejas.
- Implementación de **Unit of Work** para manejo de transacciones.
- Uso de **Herencia, Abstracción y Encapsulamiento**.
- Patrones de diseño: **Builder** (por ejemplo, para manejo de archivos), **Strategy** (para manejo dinámico de nombres de SP).
- Auditoría para registrar acciones de usuarios (IP, usuario, acción y descripción).

### 5. Shared
- Capa de utilidades globales y estáticas.
  - **HandlerEncrypt**: manejo de SHA256 y AES para cifrado de datos.
  - **HandlerFilesDirectory**: manejo de archivos y directorios usando **Builder Pattern**.
  - **HandlerToken**: creación y manejo de JWT, recuperación de claims y roles.

---

## Funcionalidades Clave

1. **Gestión de Usuarios**
   - Creación, actualización y eliminación de usuarios.
   - Asignación de roles y permisos.
   - Auditoría de accesos y operaciones.

2. **Gestión de Sucursales**
   - Creación y edición de sucursales.
   - Visualización de sucursales asociadas a usuarios.
   - Soporte para multi-moneda con TRM (obtenido mediante scraping en el frontend).

3. **Gestión de Monedas**
   - Consulta de monedas disponibles.
   - Integración con la TRM para visualización de tasas de cambio.

4. **Manejo de Archivos e Imágenes**
   - Creación de directorios y almacenamiento de archivos estáticos.
   - Preparado para posible deploy a cloud storage en el futuro.

5. **Seguridad y Autenticación**
   - JWT para manejo de usuarios y roles.
   - Criptografía AES y SHA256 para protección de datos sensibles.
   - Guards de seguridad y verificación de token para rutas protegidas.

6. **Auditoría**
   - Registro de acciones críticas del usuario.
   - Captura de IP, acción realizada y descripción.

---

## Beneficios de la Arquitectura

- Centralización de la lógica de negocio y acceso a datos.
- Tipado fuerte y validación de DTOs para integridad.
- Escalabilidad y fácil mantenimiento para futuras funcionalidades o microservicios.
- Trazabilidad completa de acciones de usuario.
- Reutilización de servicios globales y patrones de diseño sólidos.

---
