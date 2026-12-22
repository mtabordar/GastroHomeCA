# GastroHome - Plan Funcional

## Visión General
Aplicación para gestionar productos, realizar listas de compras, hacer seguimiento de viajes de compra, monitorear historial de precios y recibir recomendaciones inteligentes.

---

## Estado Actual

### ✅ Implementados
- **Gestión de Productos:** Crear, editar y eliminar productos (nombre, categoría, código de barras, precio actual), con validación de códigos de barras duplicados
- **Historial de Precios:** Registro automático cada vez que se compra un producto (al agregar un artículo a un viaje de compra, con el precio pagado); visualización en el detalle del producto (`GET /api/PriceHistory/{productId}`)
- **Viajes de Compra:** Crear viajes con fecha y nota, agregar productos comprados con cantidad y precio pagado, totales por viaje, lista con resumen de gastos y detalle con artículos (`/api/ShoppingTrips`)
- **Historial de Compras:** Consulta de todas las compras registradas en viajes de compra con filtros por rango de fechas, producto y viaje (`GET /api/PurchaseHistory`); resumen con total gastado, conteos y frecuencia de compras por producto (`GET /api/PurchaseHistory/summary`); página de historial en el frontend (`/purchase-history`)
- **Recomendaciones Inteligentes:** Sugerencias basadas en patrones del historial de compras (`GET /api/Recommendations`): productos frecuentes, productos atrasados respecto a su intervalo habitual, tendencias de cantidad creciente, bajadas de precio y productos por agotarse; página en el frontend (`/recommendations`)
- **Listas de Compras:** Crear listas con nombre, agregar productos con cantidad y notas, marcar/desmarcar como comprados, progreso por lista (`/api/ShoppingLists`); páginas en el frontend (`/shopping-lists` y `/shopping-lists/:id`)
- **Gestión de Categorías:** CRUD de categorías predefinidas con nombre único (`/api/Categories`); página de gestión en el frontend (`/categories`); los formularios de producto seleccionan categoría desde la lista en lugar de texto libre; no se puede eliminar una categoría en uso por productos

### 🔲 En progreso
- (ninguno adicional)

### 🔲 Pendientes
- (ninguno adicional; ver "Funcionalidades Pendientes" de Productos y prioridades abajo)

### ❌ Removidas
- **Listas de Tareas:** Removidas del proyecto (commit e7e222e)
- **Autenticación:** API de usuarios y autenticación removidas (commit ee03bc2)
- **Control de Inventario:** Removido del alcance (cantidad disponible de productos)

---

## 1. Gestión de Productos

### Funcionalidades Actuales
- Agregar productos con nombre, categoría, código de barras y precio
- Editar productos existentes
- Eliminar productos
- Ver lista de todos los productos
- Ver detalle de un producto
- Organizar productos por categorías predefinidas (gestión en `/categories`; el crear/editar producto usa un selector de categorías)

### Funcionalidades Pendientes
- (ninguna)

---

## 2. Viajes de Compra ✅

### Descripción
Registrar cada visita a la tienda para llevar un control de qué se compró, cuándo y cuánto se gastó.

### Requisitos Funcionales (implementados)
- Crear viajes de compra con fecha y opciónal nota
- Agregar productos al viaje de compra
- Especificar cantidad comprada de cada producto
- Especificar precio pagado (puede diferir del precio registrado)
- Calcular total gastado por viaje
- Ver lista de viajes pasados con resumen de gastos
- Ver detalle de un viaje con todos los productos comprados

---

## 3. Historial de Compras ✅

### Descripción
Consultar y analizar todas las compras realizadas a lo largo del tiempo.

### Requisitos Funcionales (implementados)
- Ver historial completo de compras (`GET /api/PurchaseHistory`)
- Filtrar compras por rango de fechas (`from`, `to`)
- Filtrar compras por producto (`productId`)
- Filtrar compras por viaje de compra (`tripId`)
- Mostrar resumen (`GET /api/PurchaseHistory/summary`):
  - Productos más comprados (`topProducts`, ordenados por frecuencia)
  - Total gastado por período (`totalSpent`)
  - Frecuencia de compras por producto (`timesPurchased`, `totalQuantity`, `totalSpent`, `lastPurchasedDate`)
- Identificar patrones de compra (frecuencia y última fecha de compra por producto)

---

## 4. Recomendaciones Inteligentes ✅

### Descripción
Sugerir productos para comprar basándose en el historial y patrones del usuario.

### Requisitos Funcionales (implementados en `GET /api/Recommendations`)
- Sugerir productos por frecuencia de compra anterior (`frequentProducts`: mínimo 2 compras, top 10)
- Alertar cuando un producto no se ha comprado en más tiempo del habitual (`overdueProducts`: días desde la última compra ≥ 1.5× el intervalo promedio entre compras)
- Sugerir productos basándose en tendencias de cantidad (`quantityTrends`: promedio de las últimas 3 compras mayor que el promedio general, mínimo 4 compras)
- Notificar cuando el precio de un producto habitual ha bajado (`priceDrops`: precio actual del producto menor al último precio registrado en el historial de precios)
- Lista de "próximamente se acabará" basada en consumo (`runningOutSoon`: días desde la última compra entre 0.8× y 1.5× el intervalo promedio)
- Página de recomendaciones en el frontend (`/recommendations`) con enlace en la navegación

---

## 5. Mejoras a Funcionalidades Existentes

### Listas de Compras ✅

### Requisitos Funcionales (implementados)
- Crear listas de compras con nombre (`POST /api/ShoppingLists`)
- Agregar productos a la lista de compra con cantidad y notas (`POST /api/ShoppingLists/{id}/items`)
- Marcar/desmarcar productos como comprados (`PUT /api/ShoppingLists/items/{itemId}/purchased`)
- Lista de compras persistente entre viajes (`GET /api/ShoppingLists`, `GET /api/ShoppingLists/{id}`)
- Cantidad y notas por producto

### Autenticación ❌ (removida)
- La autenticación fue removida del proyecto; si se retoma en el futuro, incluir:
  - Perfiles de usuario con preferencias
  - Configuración de moneda y unidad de medida

---

## Prioridad de Desarrollo

| Prioridad | Feature | Justificación |
|-----------|---------|---------------|
| 1 | Listas de Compras | Base para viajes de compra |
| 2 | Viajes de Compra | Funcionalidad central de la app |
| 3 | Historial de Compras | Necesario para recomendaciones |
| 4 | Historial de Precios | Complementa historial de compras |
| 5 | Recomendaciones Inteligentes | Depende de historiales previos |
| 6 | Búsqueda por Código de Barras | Mejora UX pero no esencial |

---

*Última Actualización: Sesión Actual*
