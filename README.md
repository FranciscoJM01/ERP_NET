# ERP UNICAH (.NET 10)

Sistema de gestión empresarial (**ERP UNICAH**) desarrollado en **ASP.NET Core MVC (.NET 10)** con **Entity Framework Core**, **SQLite**, **ASP.NET Core Identity** y generación de facturas en PDF con **QuestPDF**.

- **Autor / GitHub:** [FranciscoJM01](https://github.com/FranciscoJM01)

---

## Credenciales de acceso

Para ingresar al sistema utiliza la cuenta administradora configurada en la base de datos:

- **Correo:** `admin@gmail.com`
- **Contraseña:** `admin`
- **Rol:** `Administrador`

> **Nota:** Al crear nuevos usuarios o cambiar contraseñas desde el sistema, la política configurada en `Program.cs` requiere al menos 12 caracteres, mayúscula, minúscula, número y símbolo.

---

## Requisitos e instalación

1. Tener instalado el **.NET 10 SDK**.
2. Clonar el repositorio:
   ```bash
   git clone https://github.com/FranciscoJM01/ERP_NET.git
   cd ERP_NET/ErpUnicah
   ```
3. Ejecutar la aplicación:
   ```bash
   dotnet run
   ```
4. Abrir en el navegador:
   - **HTTP:** `http://localhost:5097`
   - **HTTPS:** `https://localhost:7198`

---

## Módulos del sistema

### 1. Panel Principal (Dashboard)
Vista ejecutiva inicial con métricas en tiempo real del negocio:
- Alertas operativas de productos agotados, stock bajo mínimo y compras en borrador pendientes de recibir.
- Tarjetas KPI de ventas del mes (con variación porcentual vs. mes anterior), compras recibidas, balance neto, valor total del inventario en HNL, stock por revisar y compras pendientes.
- Gráfico comparativo de los últimos 6 meses (**Ventas vs. Compras recibidas** en lempiras).
- Top 5 de productos más vendidos, distribución de ventas por método de pago y por sucursal, actividad reciente y centro de acceso rápido a todos los módulos.

### 2. Ventas y Facturación
Permite registrar ventas multi-producto y multi-moneda:
- Selección de cliente activo, moneda, tipo de cambio, método de pago y sucursal.
- Cálculo automático en tiempo real de precios convertidos, impuestos por producto, subtotales y total a facturar.
- Validación y descuento atómico de existencias en inventario al confirmar la venta.
- Generación y descarga de **facturas en PDF** mediante `QuestPDF`.

### 3. Compras
Control del abastecimiento y órdenes a proveedores:
- Flujo por estados: **Borrador**, **Recibida** y **Cancelada**.
- Permite editar borradores, aplicar descuentos por línea y calcular impuestos por producto.
- El inventario aumenta únicamente cuando la compra se marca como **Recibida**.

### 4. Inventario (Productos)
Administración del catálogo de productos:
- Código único, nombre, precio base en HNL, impuesto asignado, existencia actual y existencia mínima.
- Indicadores de estado (**Óptimo**, **Bajo mínimo**, **Agotado**), valorización total del inventario y filtros rápidos.
- Protección contra eliminación si el producto ya tiene movimientos en compras o ventas.

### 5. Clientes
Gestión de la cartera de clientes:
- Registro de nombre, teléfono, correo electrónico, dirección, edad, sexo y estado (`Activo`/`Inactivo`).
- Búsqueda instantánea, filtro por estado y protección para no eliminar clientes con facturas asociadas.

### 6. Proveedores
Administración de proveedores comerciales:
- Registro de RTN único, nombre, categoría, sitio web, correo, teléfono, dirección y estado.
- Protección de integridad para evitar eliminar proveedores con compras registradas.

### 7. Empleados
Control de personal de la empresa:
- Registro de identidad única, nombre, dirección, correo, teléfono, sexo, fecha de nacimiento, estado y fotografía (`JPG`, `PNG` o `WebP`).
- Validaciones para evitar eliminar empleados vinculados a cuentas de usuario o compras.

### 8. Sucursales
Gestión de sedes operativas:
- Código único, nombre, dirección, teléfono, correo y estado (`Activa`/`Inactiva`).
- Cada compra y venta queda asociada a una sucursal específica y sus datos aparecen en la factura PDF.

### 9. Impuestos
Configuración de tasas impositivas aplicables a los productos:
- Incluye por defecto **IVA general (15%)**, **Impuesto alcohol (18%)** y **Exento (0%)**.
- Permite crear, editar o desactivar tasas sin afectar comprobantes históricos.

### 10. Monedas
Soporte multimoneda para operaciones de compra y venta:
- Incluye por defecto **HNL (Lempira hondureño)** como moneda base y **USD (Dólar estadounidense)**.
- Las operaciones capturan el tipo de cambio vigente respecto a HNL.

### 11. Métodos de Pago
Catálogo de formas de pago aceptadas:
- Incluye por defecto **Efectivo**, **Tarjeta** y **Transferencia**.
- Se utiliza en los registros de compras y ventas y se refleja en las métricas del dashboard.

### 12. Cuenta, Usuarios y Roles
Seguridad y control de acceso con **ASP.NET Core Identity**:
- Inicio de sesión obligatorio, bloqueo temporal tras intentos fallidos y cambio de contraseña.
- Módulo **Usuarios** (exclusivo para el rol `Administrador`) para crear cuentas vinculadas a empleados, asignar roles (`Administrador` / `Usuario`), activar/desactivar accesos y restablecer contraseñas.

---

## Tecnologías utilizadas

- **Framework:** ASP.NET Core MVC (.NET 10)
- **ORM y Base de Datos:** Entity Framework Core 10 + SQLite (`erp.db`)
- **Autenticación:** ASP.NET Core Identity
- **Reportes PDF:** QuestPDF
- **Frontend:** Razor Views, Bootstrap 5, CSS personalizado y JavaScript
