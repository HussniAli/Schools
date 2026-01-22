import { Injectable, signal, effect, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { TranslateService } from '@ngx-translate/core';
import { AuthService } from '../../core/services/auth.service';
import { catchError, of } from 'rxjs';

export type Language = 'ar' | 'en';

@Injectable({
  providedIn: 'root'
})
export class LanguageService {
  private translateService = inject(TranslateService);
  private platformId = inject(PLATFORM_ID);
  private authService = inject(AuthService);
  
  // Current language signal
  public currentLanguage = signal<Language>('ar');
  
  // Is RTL signal (computed based on language)
  public isRTL = signal<boolean>(true);

  constructor() {
    // Set available languages FIRST
    this.translateService.addLangs(['ar', 'en']);
    
    // Set default language (fallback) BEFORE anything else
    this.translateService.setDefaultLang('ar');
    
    // Get initial language from localStorage (backend preference is synced by AuthService)
    const initialLanguage = this.getInitialLanguage();
    
    // Set signals and DOM immediately for instant UI update
    this.currentLanguage.set(initialLanguage);
    this.isRTL.set(initialLanguage === 'ar');
    
    // Update document immediately
    if (isPlatformBrowser(this.platformId)) {
      document.documentElement.lang = initialLanguage;
      document.documentElement.dir = initialLanguage === 'ar' ? 'rtl' : 'ltr';
      localStorage.setItem('language', initialLanguage);
    }
    
    // CRITICAL: Call use() immediately and synchronously to prevent browser detection
    // This must be the FIRST call to use() to establish the language before any detection
    this.translateService.use(initialLanguage).subscribe({
      next: () => {
        // Ensure language is still set after translation loads
        this.currentLanguage.set(initialLanguage);
        this.isRTL.set(initialLanguage === 'ar');
      },
      error: () => {
        // Even if loading fails, language is already set above
      }
    });

    // Listen for user language changes from AuthService (after login or page refresh)
    if (isPlatformBrowser(this.platformId)) {
      // Listen for user language changes
      window.addEventListener('userLanguageChanged', (event: Event) => {
        const customEvent = event as CustomEvent<{ language: string }>;
        const userLang = customEvent.detail.language;
        if (userLang === 'ar' || userLang === 'en') {
          this.setLanguage(userLang as Language);
        }
      });

      // Double-check language after initialization
      // This handles race conditions where AuthService sets language after LanguageService initializes
      // Use requestAnimationFrame to ensure DOM is ready and other services have initialized
      if (typeof requestAnimationFrame !== 'undefined') {
        requestAnimationFrame(() => {
          const storedLanguage = localStorage.getItem('language');
          const currentLang = this.currentLanguage();
          
          // If there's a stored language and it differs from current, update it
          if (storedLanguage === 'ar' || storedLanguage === 'en') {
            if (storedLanguage !== currentLang) {
              this.setLanguage(storedLanguage as Language, false); // Don't sync on initialization
            }
          }
        });
      }
    }

    // Update document direction whenever language changes
    // FIX: No subscriptions inside effects - only synchronous DOM updates
    effect(() => {
      if (isPlatformBrowser(this.platformId)) {
        const lang = this.currentLanguage();
        const isRtl = lang === 'ar';
        
        document.documentElement.lang = lang;
        document.documentElement.dir = isRtl ? 'rtl' : 'ltr';
        
        // Update title synchronously using instant translation (already loaded)
        const translatedTitle = this.translateService.instant('app.title');
        if (translatedTitle && translatedTitle !== 'app.title') {
          document.title = translatedTitle;
        }
      }
    });
  }

  /**
   * Set the application language
   * @param lang - Language to set ('ar' or 'en')
   * @param syncToBackend - Whether to sync the change to backend (default: true)
   */
  setLanguage(lang: Language, syncToBackend: boolean = true): void {
    // Only update if language actually changed
    if (this.currentLanguage() === lang && this.translateService.currentLang === lang) {
      return;
    }
    
    // Set signals immediately for UI responsiveness
    this.currentLanguage.set(lang);
    this.isRTL.set(lang === 'ar');
    
    // Update document immediately
    if (isPlatformBrowser(this.platformId)) {
      document.documentElement.lang = lang;
      document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
      localStorage.setItem('language', lang);
    }
    
    // Sync to backend if user is authenticated and syncToBackend is true
    if (syncToBackend && this.authService.isAuthenticated()) {
      this.authService.updateLanguagePreference(lang).pipe(
        catchError(error => {
          // Log error but don't block UI update
          if (typeof window !== 'undefined' && (window as any).ngDevMode) {
            console.warn('Failed to sync language preference to backend:', error);
          }
          return of(null);
        })
      ).subscribe();
    }
    
    // Load translations asynchronously
    this.translateService.use(lang).subscribe({
      next: () => {
        // Ensure language is still set after translation loads
        this.currentLanguage.set(lang);
        this.isRTL.set(lang === 'ar');
      },
      error: (err) => {
        console.error('Error loading translations:', err);
        // Language is already set synchronously above, so UI won't flicker
      }
    });
  }

  /**
   * Toggle between Arabic and English
   */
  toggleLanguage(): void {
    const newLang: Language = this.currentLanguage() === 'ar' ? 'en' : 'ar';
    this.setLanguage(newLang);
  }

  /**
   * Get initial language with priority:
   * 1. User's language selection (localStorage 'language') - Cached preference
   * 2. Default (ar)
   * 
   * Note: Backend preference is handled by AuthService and synced to localStorage
   * on login/refresh, so we only need to check localStorage here.
   */
  private getInitialLanguage(): Language {
    if (isPlatformBrowser(this.platformId)) {
      const storedLanguage = localStorage.getItem('language');
      
      // If there's a stored language preference, use it
      if (storedLanguage === 'ar' || storedLanguage === 'en') {
        return storedLanguage;
      }
    }
    
    // Default fallback
    return 'ar';
  }

  /**
   * Get the current language value
   */
  getCurrentLanguage(): Language {
    return this.currentLanguage();
  }

  /**
   * Check if current language is RTL
   */
  getIsRTL(): boolean {
    return this.isRTL();
  }
}
