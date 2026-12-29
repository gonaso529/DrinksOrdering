import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ApiService } from './core/api.service';
import { CartItem, Category, MenuData, Product } from './core/models';
import { environment } from '../environments/environment';
import { DialogComponent } from '../app/dialog/dialog.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, CurrencyPipe],
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {
  protected readonly Math = Math;
  private readonly api = inject(ApiService);
  establishmentId = signal(environment.establishmentId);
  categories = signal<Category[]>([]);
  products = signal<Product[]>([]);
  cart = signal<CartItem[]>([]);
  selectedCategory = signal<number | 'all'>('all');
  sessionToken = signal('');
  busy = signal(false);
  loading = signal(true);
  error = signal('');
  notice = signal('');
  notes = signal('');
  search = signal('');
  orderPublicId = signal('');
  orderResult = signal<unknown>(null);
  activeTab = signal<'menu' | 'cart' | 'tracking'>('menu');
  selectedProduct = signal<Product | null>(null);
  detailQuantity = signal(1);

  readonly steps = ['Recibido', 'Confirmado', 'Preparando', 'Listo', 'Entregado'];
  status = computed(() => {
    const o = this.orderResult() as { orderStatus?: number } | null;
    return o?.orderStatus ?? 1;
  });

  visibleProducts = computed(() => {
  const products = this.products();
  const categoryId = this.selectedCategory();
  const searchText = this.search().toLowerCase().trim();

  return products.filter(product => {

    const matchesCategory =
      categoryId === 'all' || product.categoryId === categoryId;

    const matchesSearch =
      !searchText ||
      product.name.toLowerCase().includes(searchText) ||
      (product.description ?? '').toLowerCase().includes(searchText);

    return matchesCategory && matchesSearch;
  });
});
  cartCount = computed(() => this.cart().reduce((sum, x) => sum + x.quantity, 0));
  total = computed(() => this.cart().reduce((sum, x) => sum + x.product.price * x.quantity, 0));

  ngOnInit(): void {
    const params = new URLSearchParams(window.location.search);
    const id = Number(params.get('establishmentId'));
    if (Number.isInteger(id) && id > 0) this.establishmentId.set(id);
    this.start();
    // Actualiza el estado del pedido mientras se mira el seguimiento.
    setInterval(() => {
      if (this.activeTab() === 'tracking' && !this.busy() && this.status() < 5) this.refreshOrder(true);
    }, 10000);
  }

  start(): void {
    this.loading.set(true);
    this.error.set('');
    this.api.createSession(this.establishmentId()).subscribe({
      next: raw => {
        const token = this.extractToken(raw);
        if (!token) {
          this.error.set('La API creó la sesión pero no pude identificar el token en su respuesta. Revisá la respuesta de POST /api/sessions/CreateToken.');
          this.loading.set(false);
          return;
        }
        this.sessionToken.set(token);
        this.loadMenu();
      },
      error: e => { this.showError(e, 'No se pudo crear la sesión.'); this.loading.set(false); }
    });
  }

  loadMenu(): void {
  this.loading.set(true);
  this.error.set('');
  this.notice.set('');

  this.api.getMenu(this.establishmentId()).subscribe({
    next: menu => {

      const categories = [...(menu.categories ?? [])].sort(
        (a, b) => (a.sortOrder ?? 0) - (b.sortOrder ?? 0)
      );

      // Cargar todas las categorías
      this.categories.set(categories);

      // Cargar TODOS los productos
      this.products.set(menu.products ?? []);

      // Inicialmente no filtrar por categoría
      this.selectedCategory.set('all');

      this.loading.set(false);

      if (!menu.products?.length) {
        this.notice.set(
          'El menú no contiene productos para este establecimiento.'
        );
      }

      console.log('MENÚ RECIBIDO:', menu);
      console.log('CATEGORÍAS:', this.categories());
      console.log('TOTAL PRODUCTOS:', this.products().length);
      console.log('PRODUCTOS VISIBLES:', this.visibleProducts());
    },

    error: e => {
      this.showError(e, 'No se pudo cargar el menú.');
      this.loading.set(false);
    }
  });
}

  openProduct(product: Product): void { this.selectedProduct.set(product); this.detailQuantity.set(1); }

  closeProduct(): void { this.selectedProduct.set(null); }

  addSelectedProduct(): void {
  const product = this.selectedProduct();

  if (!product || !product.isAvailable) return;

  const quantity = Math.max(1, Math.floor(this.detailQuantity()));

  for (let i = 0; i < quantity; i++) {
    this.add(product);
  }

  this.selectedProduct.set(null);
}

  // openProduct(product: Product): void { this.selectedProduct.set(product); this.detailQuantity.set(1); }

  // closeProduct(): void { this.selectedProduct.set(null); }

  // addSelectedProduct(): void {
  //   const product = this.selectedProduct();
  //   if (!product) return;
  //   for (let i = 0; i < this.detailQuantity(); i++) this.add(product);
  //   this.selectedProduct.set(null);
  // }

  add(product: Product): void {
    if(!product.isAvailable) return;
    this.cart.update(items => {
      const found = items.find(x => x.product.id === product.id);
      return found
        ? items.map(x => x.product.id === product.id ? { ...x, quantity: x.quantity + 1 } : x)
        : [...items, { product, quantity: 1 }];
    });
    this.notice.set(`${product.name} agregado al pedido.`);
  }

  changeQuantity(productId: number, delta: number): void {
    this.cart.update(items => items
      .map(x => x.product.id === productId ? { ...x, quantity: x.quantity + delta } : x)
      .filter(x => x.quantity > 0));
  }

  submitOrder(): void {
    if (!this.cart().length || this.busy()) return;
    this.busy.set(true);
    this.error.set('');
    this.notice.set('');
    const body = {
      establishmentId: this.establishmentId(),
      sessionToken: this.sessionToken(),
      clientRequestId: this.uuid(),
      notes: this.notes().trim(),
      items: this.cart().map(x => ({ productId: x.product.id, quantity: x.quantity, optionIds: [] }))
    };
    this.api.createOrder(body).subscribe({
      next: raw => {
        const payload = this.unwrap(raw);
        const publicId = this.findValue(payload, ['publicId', 'PublicId']);
        this.orderPublicId.set(publicId);
        this.orderResult.set(payload);
        this.cart.set([]);
        this.notes.set('');
        this.activeTab.set('tracking');
        this.notice.set('¡Pedido enviado! La API confirmó la operación.');
        this.busy.set(false);
      },
      error: e => { this.showError(e, 'No se pudo enviar el pedido.'); this.busy.set(false); }
    });
  }

  refreshOrder(silent = false): void {
    if (!this.orderPublicId()) return;
    this.busy.set(true);
    this.api.getOrder(this.orderPublicId(), this.sessionToken()).subscribe({
      next: raw => { this.orderResult.set(this.unwrap(raw)); if (!silent) this.notice.set('Estado actualizado.'); this.busy.set(false); },
      error: e => { this.showError(e, 'No se pudo consultar el pedido.'); this.busy.set(false); }
    });
  }

  private extractToken(raw: unknown): string {
    const value = this.unwrap(raw);
    if (typeof value === 'string') return value;
    return this.findValue(value, ['sessionToken', 'SessionToken', 'token', 'Token', 'publicId', 'PublicId']);
  }

  private unwrap(raw: unknown): unknown {
    if (raw && typeof raw === 'object' && 'data' in raw) return (raw as Record<string, unknown>)['data'];
    return raw;
  }

  private findValue(raw: unknown, keys: string[]): string {
    if (!raw || typeof raw !== 'object') return '';
    const obj = raw as Record<string, unknown>;
    for (const key of keys) if (obj[key] != null) return String(obj[key]);
    if (obj['data'] && typeof obj['data'] === 'object') return this.findValue(obj['data'], keys);
    return '';
  }

  private uuid(): string {
    return typeof crypto !== 'undefined' && 'randomUUID' in crypto
      ? crypto.randomUUID()
      : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, c => {
          const r = Math.random() * 16 | 0;
          return (c === 'x' ? r : (r & 0x3 | 0x8)).toString(16);
        });
  }

  private showError(error: unknown, fallback: string): void {
    const e = error as HttpErrorResponse;
    const detail = e.error?.message ?? e.error?.title ?? e.message;
    this.error.set(`${fallback} ${detail || ''}`.trim());
  }

  categoryName(id: number): string {
    return this.categories().find(c => c.id === id)?.name ?? 'Bebidas';
  }

  onProductImageError(event: Event, product: Product): void {
  const img = event.target as HTMLImageElement;

  console.error('ERROR CARGANDO IMAGEN:', {
    producto: product.name,
    url: img.src,
    imageUrl: product.imageUrl
  });

  img.onerror = null;
  img.src = '/images/no-image.png';
}

onProductImageLoad(event: Event, product: Product): void {
  const img = event.target as HTMLImageElement;

  console.log('IMAGEN CARGADA:', {
    producto: product.name,
    url: img.src,
    width: img.naturalWidth,
    height: img.naturalHeight
  });
}

getCartQuantity(productId: number): number {
  return this.cart().find(
    item => item.product.id === productId
  )?.quantity ?? 0;
}
}
