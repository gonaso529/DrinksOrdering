# DrinksOrdering API (MVP)

Backend inicial para carta digital y pedidos por un QR único. Cada navegador crea una sesión una vez y puede enviar múltiples pedidos asociados a esa sesión.

## Requisitos
- .NET 8 SDK
- SQL Server (local o remoto)

## Configuración
1. Editar `appsettings.json` y ajustar `ConnectionStrings:DefaultConnection`.
2. Instalar la herramienta EF si no está instalada: `dotnet tool install --global dotnet-ef`.
3. Desde esta carpeta ejecutar:

```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Swagger estará disponible en la URL indicada por la consola, normalmente `/swagger` en Development.

## Endpoints iniciales
- `GET /api/menu` - carta pública.
- `POST /api/sessions` - crea sesión para el navegador del cliente.
- `POST /api/orders` - confirma un pedido.
- `GET /api/orders/{id}` - detalle del pedido.
- `GET /api/orders/session/{token}` - pedidos de una sesión.
- `POST /api/admin/categories` - alta de categoría.
- `POST /api/admin/products` - alta de bebida.
- `GET /api/admin/orders/pending` - pedidos pendientes.
- `PATCH /api/admin/orders/{id}/status` - actualizar estado.

## Ejemplo de pedido
```json
{
  "sessionToken": "GUID_DEVUELTO_POR_POST_SESSIONS",
  "items": [
    { "productId": 1, "quantity": 2, "optionIds": [1, 3] }
  ]
}
```

## Importante antes de producción
Este es un primer entregable funcional de estructura/API, no una versión lista para exponer públicamente. Los endpoints `/api/admin` todavía no tienen autenticación: hay que incorporar Identity/JWT y autorización antes de desplegar. También falta completar ABM (edición/baja), CRUD de grupos/opciones, SignalR y el servicio de impresión. El número correlativo visible y la estrategia de concurrencia deben cerrarse antes de producción. No se incluyeron migraciones generadas porque requieren ejecutar `dotnet ef` con el SDK instalado.
