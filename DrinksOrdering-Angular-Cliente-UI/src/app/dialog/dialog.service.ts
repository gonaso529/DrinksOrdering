import { Injectable, signal } from '@angular/core';

export interface DialogOptions {
  title: string;
  message?: string;
  confirmText?: string;
  cancelText?: string;
  /** 'danger' para eliminar; 'info' por defecto */
  type?: 'info' | 'danger' | 'success' | 'error';
}

export interface DialogState extends DialogOptions {
  showCancel: boolean;
  resolve: (ok: boolean) => void;
}

@Injectable({ providedIn: 'root' })
export class DialogService {
  readonly state = signal<DialogState | null>(null);

  /** Pregunta con Aceptar/Cancelar. Devuelve true solo si se acepta. */
  confirm(options: DialogOptions): Promise<boolean> {
    return this.open(options, true);
  }

  /** Aviso con un solo botón. */
  async alert(options: DialogOptions): Promise<void> {
    await this.open(options, false);
  }

  close(ok: boolean): void {
    const current = this.state();
    this.state.set(null);
    current?.resolve(ok);
  }

  private open(options: DialogOptions, showCancel: boolean): Promise<boolean> {
    this.close(false); // si había otro abierto, se cancela
    return new Promise(resolve => this.state.set({ ...options, showCancel, resolve }));
  }
}
