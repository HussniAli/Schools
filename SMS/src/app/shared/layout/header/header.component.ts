import { Component, EventEmitter, Output, inject, computed, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { LanguageService } from '../../services/language.service';
import { BreadcrumbComponent } from '../../components/breadcrumb/breadcrumb.component';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, TranslateModule, BreadcrumbComponent],
  templateUrl: './header.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class HeaderComponent {
  @Output() toggleSidebar = new EventEmitter<void>();
  
  languageService = inject(LanguageService);
  authService = inject(AuthService);
  router = inject(Router);

  notificationCount = 3;
  
  // Get current user info
  currentUser = computed(() => this.authService.getCurrentUser());

  // FIX: Use computed signal instead of method called in template
  // This ensures stable reference and no unnecessary recalculations
  currentLanguageLabel = computed(() => {
    return this.languageService.currentLanguage() === 'ar' ? 'EN' : 'ع';
  });

  // Search end icon based on language
  searchEndIcon = computed(() => {
    return this.languageService.currentLanguage() === 'ar' 
      ? 'bi bi-keyboard' 
      : 'bi bi-search';
  });

  onToggleSidebar(): void {
    this.toggleSidebar.emit();
  }

  onToggleLanguage(): void {
    this.languageService.toggleLanguage();
  }

  onLogout(): void {
    this.authService.logout();
    // Navigation is handled in authService.logout()
  }
}
