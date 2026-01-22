import { Component, signal, VERSION, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ToastContainerComponent } from './shared/components/toast-container/toast-container.component';
import { LanguageService } from './shared/services/language.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ToastContainerComponent],
  templateUrl: './app.html'
})
export class App {
  protected readonly title = signal('SMS');
  protected readonly angularVersion = VERSION.full;

  // Initialize language service
  private languageService = inject(LanguageService);
}
