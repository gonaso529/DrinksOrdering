// sound.service.ts
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class SoundService {
  private audioCtx: AudioContext | null = null;
  public enabled = true;

  // Llamar al menos una vez tras un clic del usuario (ej. al entrar al tablero o activar sonido)
  unlock(): void {
    if (!this.audioCtx) {
      const AudioContextClass = window.AudioContext || (window as unknown as { webkitAudioContext: typeof AudioContext }).webkitAudioContext;
      this.audioCtx = new AudioContextClass();
    }
    if (this.audioCtx.state === 'suspended') {
      this.audioCtx.resume();
    }
  }

  playNewOrderAlert(): void {
    if (!this.enabled) return;

    try {
      if (!this.audioCtx) {
        this.unlock();
      }
      if (!this.audioCtx) return;

      const now = this.audioCtx.currentTime;

      // Dos tonos cortos (ej. La5 -> Re6) estilo notificación amigable
      this.tone(880, now, 0.14, 0.25);
      this.tone(1174.66, now + 0.14, 0.22, 0.25);
    } catch {
      // Si el navegador bloquea el audio hasta que haya interacción, falla en silencio
    }
  }

  private tone(freq: number, startTime: number, duration: number, volume: number): void {
    if (!this.audioCtx) return;

    const osc = this.audioCtx.createOscillator();
    const gain = this.audioCtx.createGain();

    osc.type = 'sine';
    osc.frequency.setValueAtTime(freq, startTime);

    gain.gain.setValueAtTime(0.0001, startTime);
    gain.gain.exponentialRampToValueAtTime(volume, startTime + 0.02);
    gain.gain.exponentialRampToValueAtTime(0.0001, startTime + duration);

    osc.connect(gain);
    gain.connect(this.audioCtx.destination);

    osc.start(startTime);
    osc.stop(startTime + duration + 0.02);
  }
}