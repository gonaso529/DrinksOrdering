import { Component, ElementRef, effect, inject, viewChild } from '@angular/core';
import { DialogService } from './dialog.service';

@Component({
  selector: 'app-dialog',
  standalone: true,
  template: `
    <dialog #dlg aria-labelledby="dlg-title" (cancel)="onEscape($event)">
      @if (service.state(); as s) {
        <h2 id="dlg-title">{{ s.title }}</h2>
        @if (s.message) { <p>{{ s.message }}</p> }
        <div class="actions">
          @if (s.showCancel) {
            <button type="button" class="secondary" (click)="service.close(false)">
              {{ s.cancelText ?? 'Cancelar' }}
            </button>
          }
          <button type="button" class="primary" [class]="s.type ?? 'info'" (click)="service.close(true)">
            {{ s.confirmText ?? 'Aceptar' }}
          </button>
        </div>
      }
    </dialog>
  `,
  styles: `
    dialog {
      width: min(400px, calc(100vw - 32px));
      margin: auto;
      padding: 24px;
      border: 0;
      border-radius: 20px;
      background: #fff;
      color: #1e1b30;
      box-shadow: 0 24px 60px rgb(30 27 48 / 30%);
      font-family: inherit;
    }
    dialog::backdrop { background: rgb(30 27 48 / 55%); }
    h2 { margin: 0 0 8px; font-size: 1.2rem; }
    p { margin: 0; line-height: 1.5; color: #5d5a6e; overflow-wrap: anywhere; }
    .actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 24px; }
    button {
      padding: 10px 20px;
      border-radius: 999px;
      border: 1px solid transparent;
      font: inherit;
      font-weight: 700;
      cursor: pointer;
    }
    .secondary { background: #fff; border-color: #cfd0dc; color: #1e1b30; }
    .primary { color: #fff; }
    .info { background: #c2255c; }
    .danger, .error { background: #c92a2a; }
    .success { background: #18794e; }
  `,
})
export class DialogComponent {
  readonly service = inject(DialogService);
  private readonly dlg = viewChild.required<ElementRef<HTMLDialogElement>>('dlg');

  constructor() {
    effect(() => {
      const el = this.dlg().nativeElement;
      const open = this.service.state() !== null;
      if (open && !el.open) {
        // Se espera al render para que los botones ya existan; el foco cae en el primero (Cancelar)
        queueMicrotask(() => {
          el.showModal();
          el.querySelector('button')?.focus();
        });
      } else if (!open && el.open) {
        el.close();
      }
    });
  }

  onEscape(event: Event): void {
    event.preventDefault();
    this.service.close(false);
  }
}
