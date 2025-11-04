# Frontend - Sistema Administrativo

## Descripción General

El frontend del sistema se desarrolló con **Angular v17** y utiliza **ng-zorro v18** para la interfaz de usuario. Está diseñado con una arquitectura modular y tipado fuerte para facilitar el mantenimiento, la escalabilidad y la integración con el backend.

## Estructura de Carpetas

- **components**: Contiene componentes globales reutilizables que pueden ser utilizados en futuras expansiones del sistema.  
- **directivas**: Maneja la lógica de validación de roles, determinando qué opciones del sistema puede visualizar cada usuario.  
- **guards**: Controla el acceso a rutas específicas y asegura la correcta navegación según permisos de usuario.  
- **shared**: Contiene módulos compartidos y lazy loading para optimizar la carga de páginas. Cada página tiene su propio módulo.  
- **interceptor**: Middleware que integra el token de autenticación según la ruta activa.  
- **models**: Define los tipos de datos y respuestas provenientes del backend, facilitando la manipulación de información con tipado fuerte.  
- **pages**: Componentes estáticos del sistema, estructurados por página, con manejo de tipado fuerte y **RXJS** para manejo de observables y formateo de datos.  
- **services**: Servicios con responsabilidades específicas:
  - **Alerta global**: Gestión de notificaciones y alertas con **ng-zorro v18**.  
  - **Cifrado**: Manejo de cifrado local con **AES** y llaves predefinidas.  
  - **Inactividad**: Cierra sesión automáticamente después de un tiempo de inactividad.  
  - **Token**: Verifica la existencia de tokens para la navegación y se reutiliza en guards.  
  - **HTTP**: Servicios para peticiones HTTP, con manejo de observables y tipado fuerte.  
  - **SharedInformation**: Manejo de información compartida entre componentes, con observables para sincronización de datos.  

## Características Clave

- **Lazy Loading**: Todas las rutas utilizan lazy loading para optimizar la carga de módulos y mejorar el rendimiento.  
- **Tipado Fuerte y RXJS**: Uso de tipado TypeScript y observables para manejar datos, permitiendo operaciones reactivas y reutilizables.  
- **Environment**: Configuración de entornos (local, test, producción) para simplificar la integración con diferentes servidores backend.  

## Beneficios

- Arquitectura modular y escalable, fácil de mantener y extender.  
- Control de acceso basado en roles, con seguridad en rutas y componentes.  
- Manejo centralizado de servicios reutilizables, mejorando la consistencia de la aplicación.  
- Optimización de la carga mediante lazy loading y uso eficiente de observables.  
