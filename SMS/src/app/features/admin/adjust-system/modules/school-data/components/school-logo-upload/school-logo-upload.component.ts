import { Component, Input, Output, EventEmitter, signal, inject, ElementRef, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SchoolInfoService } from '../../../../../../../core/services/school-info.service';
import { ToastService } from '../../../../../../../shared/services/toast.service';
import { TranslateModule, TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-school-logo-upload',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './school-logo-upload.component.html',
  })
export class SchoolLogoUploadComponent implements OnChanges {
  @Input() schoolId?: number;
  @Input() logoUrl?: string;
  @Output() logoUploaded = new EventEmitter<string>();

  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  private schoolInfoService = inject(SchoolInfoService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  uploading = signal(false);
  previewUrl = signal<string | null>(null);

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['logoUrl']) {
      if (this.logoUrl) {
        this.previewUrl.set(this.getLogoUrl(this.logoUrl));
      } else if (this.logoUrl === null || this.logoUrl === '') {
        // Clear preview if logo URL is explicitly set to null/empty
        // Only clear if we don't have a local preview (from file selection)
        if (!this.previewUrl() || this.previewUrl()?.startsWith('blob:')) {
          this.previewUrl.set(null);
        }
      }
    }
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      
      // Validate file type
      if (!file.type.startsWith('image/')) {
        this.toastService.error(this.translateService.instant('schoolData.errors.invalidFileType'));
        return;
      }

      // Validate file size (5MB)
      if (file.size > 5 * 1024 * 1024) {
        this.toastService.error(this.translateService.instant('schoolData.errors.fileSizeExceeded'));
        return;
      }

      // Show preview
      const reader = new FileReader();
      reader.onload = (e) => {
        this.previewUrl.set(e.target?.result as string);
      };
      reader.readAsDataURL(file);

      // Upload if schoolId is provided, otherwise show message
      if (this.schoolId) {
        this.uploadFile(file);
      } else {
        // Show preview but inform user they need to save school info first
        this.toastService.info(this.translateService.instant('schoolData.errors.saveSchoolFirst'));
        // Still emit preview URL for display
        this.logoUploaded.emit(URL.createObjectURL(file));
      }
    }
  }

  uploadFile(file: File): void {
    if (!this.schoolId) {
      this.toastService.error(this.translateService.instant('schoolData.errors.saveSchoolFirst'));
      return;
    }

    this.uploading.set(true);
    this.schoolInfoService.uploadLogo(this.schoolId, file).subscribe({
      next: (logoUrl) => {
        this.uploading.set(false);
        this.previewUrl.set(this.getLogoUrl(logoUrl));
        this.logoUploaded.emit(logoUrl);
        this.toastService.success(this.translateService.instant('schoolData.logoUploadSuccess'));
      },
      error: (err) => {
        this.uploading.set(false);
        const errorMessage = err.error?.message || err.error?.title || this.translateService.instant('schoolData.logoUploadError');
        this.toastService.error(errorMessage);
      }
    });
  }

  onRemove(): void {
    this.previewUrl.set(null);
    if (this.fileInput) {
      this.fileInput.nativeElement.value = '';
    }
    this.logoUploaded.emit('');
  }

  onEditClick(): void {
    this.fileInput?.nativeElement.click();
  }

  getLogoUrl(url?: string): string {
    if (!url) return '/assets/images/default-avatar.svg';
    if (url.startsWith('http')) return url;
    return `https://localhost:44329${url}`;
  }
}
