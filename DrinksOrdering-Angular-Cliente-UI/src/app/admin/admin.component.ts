import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminApi } from './admin.api';
import * as XLSX from 'xlsx';
import { HttpClient } from '@angular/common/http';
import { DialogComponent } from '../dialog/dialog.component';
import { DialogService } from '../dialog/dialog.service';
import { CdkDrag, CdkDragDrop, CdkDropList, moveItemInArray } from '@angular/cdk/drag-drop';

const emptyProduct = () => ({ id: 0, categoryId: null as number | null, name: '', description: '', imageUrl: '', price: null as number | null, isAvailable: true });

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, DialogComponent,CdkDropList, CdkDrag],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.css'
})
export class AdminComponent implements OnInit, OnDestroy {
  api = inject(AdminApi);
  tabs = ['Pedidos', 'Productos', 'Categorías', 'Tabs', 'QR'];
  menuTabs = signal<any[]>([]);
  menuTab = { id: 0, key: '', name: '', sortOrder: 0, isVisible: true };
  states = ['Pendiente', 'Confirmado', 'Preparando', 'Listo', 'Entregado', 'Cancelado'];
  tab = signal('Pedidos');
  categories = signal<any[]>([]);
  orders = signal<any[]>([]);
  qr = signal<any>(null);
  error = signal('');
  busy = signal(false);
  cred = { est: 1, user: '', pass: '' };
  product = emptyProduct();
  category = { id: 0, name: '', sortOrder: 0 };
  actions = ['Confirmar', 'Empezar a preparar', 'Marcar listo', 'Marcar entregado'];
  showClosed = signal(false);
  columns = computed(() => (this.showClosed() ? [5, 6] : [1, 2, 3, 4]).map(status => ({
    status,
    title: this.states[status - 1],
    // En curso: primero el más antiguo. Cerrados: primero el más reciente.
    orders: this.orders().filter(o => o.orderStatus === status)
      .sort((a, b) => (this.showClosed() ? -1 : 1) * a.createdAtUtc.localeCompare(b.createdAtUtc))
  })));
  activeCount = computed(() => this.orders().filter(o => o.orderStatus < 5).length);
  unpaidCount = computed(() => this.orders().filter(o => o.orderStatus !== 6 && o.paymentStatus !== 2).length);
  paidToday = computed(() => this.orders()
    .filter(o => o.paymentStatus === 2 && new Date(o.createdAtUtc).toDateString() === new Date().toDateString())
    .reduce((sum, o) => sum + o.total, 0));
  selectedOrderIds = signal<Set<number>>(new Set());

  private http = inject(HttpClient);
  bulk = signal(false);
  rows = signal<any[]>([]);
  bulkMessage = signal('');
  invalidRows = computed(() => this.rows().filter(r => r.error).length);
  private dialog = inject(DialogService);


  async cancel(id: number) {
    const ok = await this.dialog.confirm({
    title: 'Cancelar pedido',
    message: `¿Cancelar el pedido #${id}?`,
    confirmText: 'Sí, cancelar',
    cancelText: 'Volver',
    type: 'danger',
    });
        if (ok) this.setStatus(id, 6);
  }

  filter = 0;
  query = '';
  private timer?: ReturnType<typeof setInterval>;

  ngOnInit() {
    if (this.api.session()) this.go('Pedidos');
    this.timer = setInterval(() => {
      if (this.api.session() && this.tab() === 'Pedidos') this.run(() => this.load());
    }, 15000);
  }
  ngOnDestroy() { clearInterval(this.timer); }

  private async run(action: () => Promise<unknown>) {
    this.error.set('');
    try { await action(); } catch (e) { this.error.set((e as Error).message); }
  }

  private async submit(action: () => Promise<unknown>) {
    if (this.busy()) return;
    this.busy.set(true);
    await this.run(action);
    this.busy.set(false);
  }

  private async load() {
    const tab = this.tab();
    if (tab === 'Pedidos') this.orders.set((await this.api.call('GET', 'orders/GetAllOrders?pageSize=50')).items
      .map((o: any) => ({ ...o, createdAtUtc: o.createdAtUtc.replace(/Z?$/, 'Z'),
        minutes: Math.max(0, Math.floor((Date.now() - Date.parse(o.createdAtUtc.replace(/Z?$/, 'Z'))) / 60000)) })));
   else if (tab === 'Tabs') this.menuTabs.set((await this.api.call('GET', 'tabs/GetMyTabs'))
  .sort((a: any, b: any) => a.sortOrder - b.sortOrder));
    else if (tab === 'QR') this.qr.set(await this.api.call('GET', 'qr/GetQr'));
    else if (tab === 'Productos') this.categories.set(await this.api.call('GET', `menu/GetMenu/${this.api.session()!.establishmentId}`));
    // El menú incluye también los productos agotados.
    else this.categories.set(await this.api.call('GET', `categories/GetCategories/${this.api.session()!.establishmentId}`));
  }

  go(tab: string) { this.tab.set(tab); this.reset(); this.run(() => this.load()); }
  
  reset() {
  this.product = emptyProduct();
  this.category = { id: 0, name: '', sortOrder: 0 };
  this.menuTab = { id: 0, key: '', name: '', sortOrder: 0, isVisible: true };
}

  login() {
    this.submit(async () => {
      await this.api.login(this.cred.est, this.cred.user, this.cred.pass);
      this.cred.pass = '';
      this.go('Pedidos');
    });
  }

  upload(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.submit(async () => {
      const form = new FormData();
      form.append('file', await this.shrink(file), 'foto.jpg');
      const { imageUrl } = await this.api.call('POST', 'products/UploadImage', form);
      this.product.imageUrl = imageUrl;
      input.value = '';
    });
  }

  // Achica la foto a 800 px como máximo antes de subirla.
  private async shrink(file: File): Promise<Blob> {
    const image = await createImageBitmap(file);
    const scale = Math.min(1, 800 / Math.max(image.width, image.height));
    const canvas = document.createElement('canvas');
    canvas.width = Math.round(image.width * scale);
    canvas.height = Math.round(image.height * scale);
    const ctx = canvas.getContext('2d')!;
    ctx.fillStyle = '#fff';
    ctx.fillRect(0, 0, canvas.width, canvas.height);
    ctx.drawImage(image, 0, 0, canvas.width, canvas.height);
    return new Promise((ok, fail) =>
      canvas.toBlob(b => b ? ok(b) : fail(new Error('No se pudo procesar la foto.')), 'image/jpeg', 0.85));
  }

  saveProduct() {
    const { id, ...body } = this.product;
    this.submit(async () => {
      await this.api.call(id ? 'PUT' : 'POST', id ? `products/UpdateProduct/${id}` : 'products/AddProduct', body);
      this.reset();
      await this.load();
    });
  }

  dropCategory(event: CdkDragDrop<unknown>) {
  if (this.busy() || event.previousIndex === event.currentIndex) return;
  const list = [...this.categories()];
  moveItemInArray(list, event.previousIndex, event.currentIndex);
  const ordered = list.map((c, i) => ({ ...c, sortOrder: i }));
  const changed = ordered.filter((c, i) => c.sortOrder !== list[i].sortOrder);
  this.categories.set(ordered); // se ve el nuevo orden al instante

  this.submit(async () => {
    try {
      for (const c of changed) {
        await this.api.call('PUT', `categories/UpdateCategory/${c.id}`, { name: c.name, sortOrder: c.sortOrder });
      }
    } finally {
      await this.load(); // muestra lo que quedó guardado
    }
  });
  }

  saveCategory() {
  const { id, ...body } = this.category;
  if (!id) body.sortOrder = Math.max(-1, ...this.categories().map(c => c.sortOrder)) + 1;
  this.submit(async () => {
    await this.api.call(id ? 'PUT' : 'POST', id ? `categories/UpdateCategory/${id}` : 'categories/CreateCategory', body);
    this.reset();
    await this.load();
    });
  }

  saveMenuTab() {
  const { id, ...body } = this.menuTab;
  if (!id) {
    body.key = this.clean(body.name).replace(/\s+/g, '-');
    body.sortOrder = Math.max(-1, ...this.menuTabs().map(t => t.sortOrder)) + 1;
  }
  this.submit(async () => {
    await this.api.call(id ? 'PUT' : 'POST', id ? `tabs/UpdateTab/${id}` : 'tabs/CreateTab', body);
    this.reset();
    await this.load();
  });
}

  editMenuTab(t: any) { this.menuTab = { ...t }; }

  dropMenuTab(event: CdkDragDrop<unknown>) {
  if (this.busy() || event.previousIndex === event.currentIndex) return;
  const list = [...this.menuTabs()];
  moveItemInArray(list, event.previousIndex, event.currentIndex);
  const ordered = list.map((t, i) => ({ ...t, sortOrder: i }));
  this.menuTabs.set(ordered);
  this.submit(async () => {
    try {
      for (const t of ordered) {
        await this.api.call('PUT', `tabs/UpdateTab/${t.id}`, t);
      }
    } finally {
      await this.load();
    }
  });
  }

  toggleMenuTab(t: any) {
  this.submit(async () => {
    await this.api.call('PUT', `tabs/UpdateTab/${t.id}`, { ...t, isVisible: !t.isVisible });
    await this.load();
  });
  }

  toggleMenuCategory(c: any) {
  this.submit(async () => {
    await this.api.call('PUT', `categories/UpdateCategory/${c.id}`, { ...c, isVisible: !c.isVisible });
    await this.load();
  });
  }

  editProduct(p: any) { this.product = { ...p }; scrollTo({ top: 0 }); }
  editCategory(c: any) { this.category = { id: c.id, name: c.name, sortOrder: c.sortOrder }; scrollTo({ top: 0 }); }
  toggle(p: any) {
    this.submit(async () => {
      await this.api.call('PUT', `products/UpdateProduct/${p.id}`, { ...p, isAvailable: !p.isAvailable });
      await this.load();
    });
  }

  async remove(path: string, item: { id: number; name: string }) {
    const ok = await this.dialog.confirm({
  title: 'Eliminar',
  message: `¿Eliminar "${item.name}"?`,
  confirmText: 'Eliminar',
  type: 'danger',
});
if (!ok) return;
    this.submit(async () => {
      await this.api.call('DELETE', path + item.id);
      await this.load();
    });
  }

  setStatus(id: number, status: number) {
    this.submit(async () => {
      await this.api.call('POST', `orders/UpdateStatusOrder?id=${id}`, { status });
      await this.load();
    });
  }

  pay(id: number) {
    this.submit(async () => {
      await this.api.call('POST', `orders/UpdatePaymentStatus?id=${id}`, { paymentStatus: 2 });
      await this.load();
    });
  }
  electedOrderIds = signal<Set<number>>(new Set());
  singlePrintOrder = signal<any | null>(null);

  ordersToPrint = computed(() => {
    const single = this.singlePrintOrder();
    if (single) return [single];
    const ids = this.selectedOrderIds();
    return this.orders().filter(o => ids.has(o.id));
  });

  toggleOrderSelection(id: number) {
    this.selectedOrderIds.update(prev => {
      const next = new Set(prev);
      next.has(id) ? next.delete(id) : next.add(id);
      return next;
    });
  }

  clearSelection() {
    this.selectedOrderIds.set(new Set());
  }

  printSelectedOrders() {
    if (this.selectedOrderIds().size === 0) return;
    this.singlePrintOrder.set(null);
    setTimeout(() => window.print());
  }

  printSingleOrder(order: any) {
    this.singlePrintOrder.set(order);
    setTimeout(() => {
      window.print();
      this.singlePrintOrder.set(null);
    });
  }

  private clean(v: unknown) {
  return String(v ?? '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').trim().toLowerCase();
  }

  downloadTemplate() {
  const sheet = XLSX.utils.aoa_to_sheet([['nombre', 'categoria', 'precio', 'descripcion', 'disponible']]);
  const book = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(book, sheet, 'Productos');
  XLSX.writeFile(book, 'plantilla-productos.xlsx'); 
  }

  async readExcel(event: Event) {
  const input = event.target as HTMLInputElement;
  const file = input.files?.[0];
  if (!file) return;
  this.rows.set([]);
  this.bulkMessage.set('');
  try {
    const book = XLSX.read(await file.arrayBuffer());
    const data = XLSX.utils.sheet_to_json<Record<string, unknown>>(book.Sheets[book.SheetNames[0]], { defval: '' });
    this.rows.set(data.map((raw: Record<string, unknown>, i: number) => {
      const d: any = Object.fromEntries(Object.entries(raw).map(([k, v]) => [this.clean(k), v]));
      const name = String(d.nombre ?? '').trim();
      const categoryName = String(d.categoria ?? '').trim();
      const category = this.categories().find(c => this.clean(c.name) === this.clean(categoryName));
      const price = Number(d.precio);
      const error = !name ? 'Falta el nombre'
        : !category ? 'La categoría no existe'
        : d.precio === '' || !(price >= 0) ? 'Precio inválido' : '';
      return {
        row: i + 2, name, categoryName, categoryId: category?.id, price, error,
        description: String(d.descripcion ?? '').trim(),
        isAvailable: this.clean(d.disponible) !== 'no'
      };
    }));
    if (!data.length) this.bulkMessage.set('El archivo no tiene productos.');
  } catch {
    this.bulkMessage.set('No se pudo leer el archivo.');
  }
  input.value = '';
}

async saveBulk() {
  const products = this.rows().map(({ row, categoryName, error, ...p }) => p);
  this.busy.set(true);
  try {
    await this.api.call('post', 'products/BulkCreate', products);
    this.rows.set([]);
    await this.load();
    this.bulkMessage.set(`Se cargaron ${products.length} productos.`);
  } catch (e: any) {
    this.bulkMessage.set(e?.error?.message ?? e?.message ?? 'No se pudo completar la carga.');
  } finally {
    this.busy.set(false);
  }
}
}
