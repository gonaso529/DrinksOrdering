
import { Injectable, inject } from '@angular/core';
import {
  HttpClient,
  HttpHeaders
} from '@angular/common/http';

import { Observable, catchError, map, throwError } from 'rxjs';

import { environment } from '../../environments/environment';

import {
  ApiResponse,
  Category,
  CreateOrderRequest,
  MenuData,
  Product,
  TabDto
} from './models';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  private readonly http = inject(HttpClient);

  private readonly base = environment.apiUrl.replace(/\/$/, '');

  // --------------------------------------------------
  // HEADERS
  // --------------------------------------------------

  private headers(sessionToken?: string): HttpHeaders {

    let headers = new HttpHeaders({
      'Content-Type': 'application/json'
    });

    if (sessionToken) {
      headers = headers.set(
        'X-Session-Token',
        sessionToken
      );
    }

    const jwt = localStorage.getItem('drinksordering.jwt');

    if (jwt) {
      headers = headers.set(
        'Authorization',
        `Bearer ${jwt}`
      );
    }

    return headers;
  }

  // --------------------------------------------------
  // NORMALIZAR RESPUESTAS
  // --------------------------------------------------

  private unwrap<T>(value: T | ApiResponse<T>): T {

    if (
      value &&
      typeof value === 'object' &&
      'data' in value
    ) {
      const wrapped = value as ApiResponse<T>;

      if (wrapped.success === false) {
        throw new Error(
          wrapped.message || 'La API rechazó la operación.'
        );
      }

      return wrapped.data as T;
    }

    return value as T;
  }

  // --------------------------------------------------
  // CREAR SESIÓN
  // --------------------------------------------------

  createSession(establishmentId: number): Observable<unknown> {

    return this.http.post(
      `${this.base}/sessions/CreateToken`,
      {},
      {
        params: {
          establishmentId
        }
      }
    );
  }

  // --------------------------------------------------
  // OBTENER MENÚ
  // --------------------------------------------------

  getMenu(establishmentId: number): Observable<MenuData> {

    return this.http.get<unknown>(
      `${this.base}/menu/GetMenu/${establishmentId}`,
      {
        headers: this.headers()
      }
    ).pipe(
      map(raw => this.unwrap<unknown>(raw)),
      map(raw => this.normalizeMenu(raw))
    );
  }

  // --------------------------------------------------
  // NORMALIZAR MENÚ
  // --------------------------------------------------

  private normalizeMenu(raw: unknown): MenuData {

    if (!Array.isArray(raw)) {
      console.error(
        'Formato de menú inesperado:',
        raw
      );

      return {
        categories: [],
        products: []
      };
    }

    const categories: Category[] = raw.map(
      (item: unknown, index: number) => {

        const category = item as Record<string, unknown>;

        return {
          id: Number(
            category['id'] ?? category['Id'] ?? index + 1
          ),

          name: String(
            category['name'] ?? category['Name'] ?? 'Categoría'
          ),

          sortOrder: Number(
            category['sortOrder'] ?? category['SortOrder'] ?? index
          ),

          isVisible: Boolean (
            category['isVisible'] ?? category ['IsVisible'] ?? index
          )
        };
      }
    );

    const products: Product[] = raw.flatMap(
      (item: unknown, index: number) => {

        const category = item as Record<string, unknown>;

        const categoryId = Number(
          category['id'] ?? category['Id'] ?? index + 1
        );

        const categoryProducts = Array.isArray(
          category['products']
        )
          ? category['products']
          : Array.isArray(category['Products'])
            ? category['Products']
            : [];

        return categoryProducts.map(
          (product: unknown) => {

            const p = product as Record<string, unknown>;

            return {
              id: Number(
                p['id'] ?? p['Id'] ?? 0
              ),

              categoryId: Number(
                p['categoryId'] ??
                p['CategoryId'] ??
                categoryId
              ),

              name: String(
                p['name'] ?? p['Name'] ?? 'Producto'
              ),

              description: String(
                p['description'] ??
                p['Description'] ??
                ''
              ),

              imageUrl:
                (p['imageUrl'] ??
                p['ImageUrl'] ??
                undefined) as string | undefined,

              price: Number(
                p['price'] ?? p['Price'] ?? 0
              ),

              isAvailable:
                (p['isAvailable'] ??
                p['IsAvailable'] ??
                true) === true
            };
          }
        );
      }
    );

    return {
      categories,
      products
    };
  }

  // --------------------------------------------------
  // CREAR PEDIDO
  // --------------------------------------------------

  createOrder(body: CreateOrderRequest): Observable<unknown> {

    return this.http.post<unknown>(
      `${this.base}/orders/CreateOrder`,
      body,
      {
        headers: this.headers(body.sessionToken)
      }
    );
  }

  // --------------------------------------------------
  // CONSULTAR PEDIDO
  // --------------------------------------------------

  getOrder(
    publicId: string,
    sessionToken: string
  ): Observable<unknown> {

    return this.http.get<unknown>(
      `${this.base}/orders/GetOrderByPublicId/${encodeURIComponent(publicId)}`,
      {
        headers: this.headers(sessionToken)
      }
    );
  }

  getTabs(establishmentId: number): Observable<TabDto[]> {
  if (establishmentId <= 0) {
    return throwError(() => new Error('El establecimiento indicado no es válido.'));
  }

  return this.http
    .get<ApiResponse<TabDto[]>>(
      `${this.base}/tabs/GetTabs/${establishmentId}`,
      {
        headers: this.headers(),
      }
    )
    .pipe(
      map((raw) => this.unwrap<TabDto[]>(raw)),
      catchError((err) => {
        const message =
          err?.error?.message ??
          err?.message ??
          'No se pudieron obtener los tabs.';
        return throwError(() => new Error(message));
      })
    );
}
}

