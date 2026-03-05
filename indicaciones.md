# Desarrollo de Software Multiplataforma

## Programación Estructurada - Examen segundo parcial

# "FoodCampus" - Sistema de Delivery Universitario

## 1. Visión General y Objetivo

Desarrollar "FoodCampus", una aplicación de consola orientada a estudiantes, construida en .NET 10 y C# 14. El sistema manejará un catálogo de restaurantes y un registro de pedidos (Maestro-Detalle).

Como parte de la evaluación de tu proceso cognitivo, debes grabar un **screencast (video de tu pantalla)** mostrando todo tu flujo de trabajo, desde la ingeniería de prompts con la Inteligencia Artificial hasta la implementación manual, depuración de errores y ejecución de la aplicación.

---

## 2. Restricciones de Arquitectura y Estructura

El proyecto debe adherirse estrictamente a los principios de **Clean Architecture**.

La raíz de tu repositorio debe contener exactamente estas tres carpetas:

**/db-scripts**
Archivos `.sql` para la creación de tablas (DDL) y la inserción de datos semilla (DML).

**/prompts**
Archivos de texto (`.md` o `.txt`) con los **prompts exactos** que utilizaste para generar el código.

**/src**
El código fuente de tu solución .NET, dividido de forma **innegociable** en 4 proyectos:

**Domain**
Entidades puras y reglas de negocio.
(Cero dependencias externas).

**Application**
Casos de uso, interfaces y DTOs.
(Referencia solo a Domain).

**Infrastructure**
Contexto de Entity Framework Core 10, repositorios y persistencia.
(Referencia a Application).

**API (Consola)**
Menú interactivo y configuración de Inyección de Dependencias.
**Estrictamente prohibido referenciar a Infrastructure directamente en esta capa; solo interactúa con Application.**

---

## 3. Modelo de Datos y Limitaciones de Infraestructura

Tu base de datos SQL Server estará alojada en el plan gratuito de **Somee.com**, el cual impone un límite estricto de:

* **30 MB para datos**
* **30 MB para registros (logs)**

### Catálogo

**Restaurante**

* Id
* Nombre (obligatorio)
* Especialidad
* HorarioApertura
* HorarioCierre

### Maestro

**Pedido**

* IdPedido
* IdUsuario
* FechaHora
* CostoEnvio (no negativo)

### Detalle

**DetallePedido**

* IdDetalle
* IdPedido
* IdPlatillo
* Cantidad (estrictamente mayor a 0)
* Subtotal

### Restricción de infraestructura

Tu script dummy en **/db-scripts** debe limitar la inserción de datos a un máximo de **15 restaurantes** y unos pocos pedidos históricos para evitar colapsar la cuota de la base de datos.

---

## 4. Requisitos de Código (Características de C# 14 obligatorias)

Debes demostrar tu habilidad para instruir a la IA a utilizar las características modernas del lenguaje **C# 14**, o bien refactorizar el código generado para incluirlas:

### Palabra clave `field`

Utiliza esta nueva característica dentro de los descriptores de acceso (`set`) de tus entidades de dominio para validar las reglas de negocio de manera limpia.

Ejemplo: evitar que **Cantidad sea menor a 1** sin usar campos de respaldo privados explícitos.

---

### Miembros de extensión (Extension members)

Implementa **propiedades de extensión** para cálculos derivados.

Por ejemplo:
Crear una propiedad estática que determine si un restaurante está **actualmente abierto** basándose en sus campos de horario.

---

### Genéricos no vinculados (Unbound generics)

Al configurar tu **inyección de dependencias** o sistema de registro (**logs**) en tu proyecto de Consola, debes utilizar la sintaxis no vinculada con el operador `nameof`.

Ejemplo:

```
nameof(IRepository<>)
```

---

## 5. Interfaz de Usuario y Resiliencia del Sistema

El menú de la consola debe permitir:

* Registrar un restaurante
* Consultar restaurantes
* Registrar un pedido maestro con detalles
* Consultar pedidos por usuario

### Restricción de robustez

La aplicación **no debe cerrarse abruptamente** por:

* Excepciones de formato (ej. el usuario teclea letras en lugar de números)
* Fallas de conexión (tiempos de espera en Somee)

Implementa flujos seguros como:

```
TryParse()
```

y captura las excepciones imprimiendo **mensajes amigables en rojo**.

---

## 6. Ingeniería de Prompts (Evaluación Principal)

Tu carpeta **/prompts** debe contener **un prompt estructurado** (con contexto, instrucciones claras y restricciones arquitectónicas) para cada uno de los siguientes elementos:

1. Script SQL para la creación de tablas.
2. Script SQL para la generación de información dummy (con la restricción de registros de Somee).
3. Objetos de negocio de Dominio (exigiendo el uso de `field`).
4. Clases/Modelos de **Dapper** para Base de Datos.
5. Mappers / Transformadores de Objetos.
6. Interfaces de Repositorios y sus implementaciones.
7. Casos de uso (prohibiendo referencias a UI y persistencia de datos).
8. Menú de la capa de presentación (exigiendo inyección de dependencias y captura defensiva de errores).

---

## 7. Entregables Finales

1. **Enlace a tu repositorio de código fuente** con la estructura de carpetas exacta.

2. **Enlace a tu video (Screencast)** grabado donde se observe:

* tu proceso de desarrollo
* revisión de código de IA
* pruebas funcionales de la consola interactuando con Somee.

---