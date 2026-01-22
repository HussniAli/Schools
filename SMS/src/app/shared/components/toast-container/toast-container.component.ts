import { CommonModule, NgForOf, AsyncPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { NgbToastModule } from '@ng-bootstrap/ng-bootstrap';
import { ToastService, ToastMessage } from '../../services/toast.service';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  imports: [CommonModule, NgbToastModule, NgForOf, AsyncPipe],
  template: `
    <div
      class="toast-container position-fixed top-0 p-3"
      [class.end-0]="dir === 'ltr'"
      [class.start-0]="dir === 'rtl'"
      style="z-index: 1200"
      [dir]="dir"
    >
      <ngb-toast
        *ngFor="let toast of toasts$ | async"
        [autohide]="true"
        [delay]="toast.delay ?? 4000"
        (hidden)="remove(toast)"
        [class.bg-success]="toast.type === 'success'"
        [class.bg-danger]="toast.type === 'danger'"
        [class.bg-info]="toast.type === 'info'"
        [class.bg-warning]="toast.type === 'warning'"
        class="text-white"
      >
        <strong *ngIf="toast.header" class="me-2">{{ toast.header }}</strong>
        {{ toast.text }}
      </ngb-toast>
    </div>
  `
})
export class ToastContainerComponent {
  private toastService = inject(ToastService);
  dir = typeof document !== 'undefined' ? document.dir : 'ltr';

  toasts$ = this.toastService.toasts$;

  remove(toast: ToastMessage) {
    this.toastService.remove(toast);
  }
}
