# DrinksOrdering – Frontend cliente

Frontend de cliente en Angular standalone para consumir la API DrinksOrdering (.NET 8).

## Requisitos

- Node.js compatible con Angular 22.
- npm.
- API DrinksOrdering levantada y accesible desde el navegador.

## Instalación y ejecución

```bash
npm install
npm start
```

Abrir http://localhost:4200

## Configuración de la API

Editar `src/environments/environment.ts`:

```ts
apiUrl: 'https://localhost:57771/api',
establishmentId: 1,
currency: 'ARS'
```

La pantalla también permite recibir el establecimiento desde el QR:

`http://localhost:4200/?establishmentId=1`

## Endpoints usados (según el Swagger entregado)

- `POST /api/sessions/CreateToken` – crea la sesión de cliente.
- `GET /api/menu/GetMenu/{establishmentId}` – obtiene categorías y productos.
- `POST /api/orders/CreateOrder` – crea el pedido.
- `GET /api/orders/GetOrderByPublicId/{publicId}` – consulta el pedido y envía `X-Session-Token`.

El body de `CreateOrder` respeta el esquema del Swagger:
`establishmentId`, `sessionToken`, `clientRequestId`, `notes`, `items[]` con `productId`, `quantity` y `optionIds`.

## Notas importantes para probar

1. El Swagger no documenta el esquema de respuesta de `CreateToken` ni el de `GetMenu`. El cliente contempla variantes habituales (`sessionToken`, `token`, `Token`; `categories`/`Categories` y `products`/`Products`).
2. Si el token de sesión tiene otro nombre en la respuesta, ajustar `extractToken()` en `src/app/app.component.ts`.
3. Si el menú usa otra estructura, ajustar `normalizeMenu()` en `src/app/core/api.service.ts`.
4. La API debe habilitar CORS para `http://localhost:4200`.
5. Si se usa HTTPS local, confiar el certificado de desarrollo de ASP.NET Core. Si el navegador marca el certificado como no confiable, abrir primero la URL base de la API y aceptar/confiar el certificado.
6. La pantalla es para el cliente final; no incluye administración ni login de empleados.
7. El precio y los productos que se muestran provienen del menú. El backend debe volver a validar precios, disponibilidad y cantidades al crear el pedido.

## Flujo de uso

Al iniciar, crea una sesión, consulta el menú, permite armar el carrito y envía el pedido. Si la API devuelve `publicId`, permite consultar su estado.
