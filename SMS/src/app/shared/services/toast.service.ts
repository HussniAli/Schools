import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export type ToastType = 'success' | 'danger' | 'info' | 'warning';

export interface ToastMessage {
  text: string;
  type?: ToastType;
  delay?: number;
  header?: string;
}

@Injectable({
  providedIn: 'root'
})
export class ToastService {
  private toastsSubject = new BehaviorSubject<ToastMessage[]>([]);
  toasts$ = this.toastsSubject.asObservable();

  show(message: ToastMessage) {
    const current = this.toastsSubject.value;
    this.toastsSubject.next([...current, { delay: 4000, ...message }]);
  }

  success(text: string, header = 'Success', delay = 4000) {
    this.show({ text, header, delay, type: 'success' });
  }

  error(text: string, header = 'Error', delay = 5000) {
    this.show({ text, header, delay, type: 'danger' });
  }

  info(text: string, header = 'Info', delay = 4000) {
    this.show({ text, header, delay, type: 'info' });
  }

  remove(toast: ToastMessage) {
    this.toastsSubject.next(this.toastsSubject.value.filter((t) => t !== toast));
  }

  clear() {
    this.toastsSubject.next([]);
  }
}
