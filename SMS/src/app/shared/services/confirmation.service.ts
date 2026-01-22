import { Injectable, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import Swal, { SweetAlertOptions, SweetAlertResult } from 'sweetalert2';

export interface ConfirmationOptions {
  title?: string;
  titleKey?: string;
  text?: string;
  textKey?: string;
  confirmButtonText?: string;
  confirmButtonTextKey?: string;
  cancelButtonText?: string;
  cancelButtonTextKey?: string;
  confirmButtonColor?: string;
  cancelButtonColor?: string;
  icon?: 'warning' | 'error' | 'success' | 'info' | 'question';
  showCancelButton?: boolean;
  reverseButtons?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class ConfirmationService {
  private translateService = inject(TranslateService);

  /**
   * Show a confirmation dialog
   * @param options Configuration options for the dialog
   * @returns Promise that resolves to true if confirmed, false if cancelled
   */
  async confirm(options: ConfirmationOptions = {}): Promise<boolean> {
    const defaultOptions: SweetAlertOptions = {
      title: this.getTranslation(options.titleKey || 'common.confirmTitle', options.title),
      text: this.getTranslation(options.textKey || 'common.confirmText', options.text),
      icon: options.icon || 'question',
      showCancelButton: options.showCancelButton !== false,
      confirmButtonText: this.getTranslation(
        options.confirmButtonTextKey || 'common.confirm',
        options.confirmButtonText || 'Yes'
      ),
      cancelButtonText: this.getTranslation(
        options.cancelButtonTextKey || 'common.cancel',
        options.cancelButtonText || 'No'
      ),
      confirmButtonColor: options.confirmButtonColor || '#3085d6',
      cancelButtonColor: options.cancelButtonColor || '#aaa',
      reverseButtons: options.reverseButtons || false
    };

    const result: SweetAlertResult = await Swal.fire(defaultOptions);
    return result.isConfirmed;
  }

  /**
   * Show a delete confirmation dialog
   * @param itemName The name of the item to delete (for display)
   * @param customTextKey Optional custom translation key for the text
   * @returns Promise that resolves to true if confirmed, false if cancelled
   */
  async confirmDelete(itemName?: string, customTextKey?: string): Promise<boolean> {
    let text: string;
    
    if (customTextKey) {
      text = itemName 
        ? this.translateService.instant(customTextKey, { name: itemName })
        : this.translateService.instant(customTextKey);
    } else {
      text = itemName 
        ? this.translateService.instant('common.confirmDeleteTextWithName', { name: itemName })
        : this.translateService.instant('common.confirmDeleteText');
    }

    return this.confirm({
      titleKey: 'common.confirmDeleteTitle',
      text: text,
      icon: 'warning',
      confirmButtonColor: '#d33',
      confirmButtonTextKey: 'common.delete',
      cancelButtonTextKey: 'common.cancel'
    });
  }

  /**
   * Show a success message
   */
  success(title: string, text?: string, titleKey?: string, textKey?: string): Promise<SweetAlertResult> {
    return Swal.fire({
      title: this.getTranslation(titleKey, title),
      text: textKey ? this.translateService.instant(textKey) : text,
      icon: 'success',
      confirmButtonText: this.translateService.instant('common.ok') || 'OK'
    });
  }

  /**
   * Show an error message
   */
  error(title: string, text?: string, titleKey?: string, textKey?: string): Promise<SweetAlertResult> {
    return Swal.fire({
      title: this.getTranslation(titleKey, title),
      text: textKey ? this.translateService.instant(textKey) : text,
      icon: 'error',
      confirmButtonText: this.translateService.instant('common.ok') || 'OK'
    });
  }

  /**
   * Show an info message
   */
  info(title: string, text?: string, titleKey?: string, textKey?: string): Promise<SweetAlertResult> {
    return Swal.fire({
      title: this.getTranslation(titleKey, title),
      text: textKey ? this.translateService.instant(textKey) : text,
      icon: 'info',
      confirmButtonText: this.translateService.instant('common.ok') || 'OK'
    });
  }

  /**
   * Show a warning message
   */
  warning(title: string, text?: string, titleKey?: string, textKey?: string): Promise<SweetAlertResult> {
    return Swal.fire({
      title: this.getTranslation(titleKey, title),
      text: textKey ? this.translateService.instant(textKey) : text,
      icon: 'warning',
      confirmButtonText: this.translateService.instant('common.ok') || 'OK'
    });
  }

  /**
   * Get translation or use fallback
   */
  private getTranslation(key?: string, fallback?: string): string {
    if (key) {
      const translated = this.translateService.instant(key);
      // If translation returns the key itself, use fallback
      if (translated !== key) {
        return translated;
      }
    }
    return fallback || '';
  }
}
