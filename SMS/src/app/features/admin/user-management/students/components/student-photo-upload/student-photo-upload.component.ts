import { Component, Input, Output, EventEmitter, signal, inject, ElementRef, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { StudentService } from '../../../../../../core/services/student.service';
import { ToastService } from '../../../../../../shared/services/toast.service';

@Component({
  selector: 'app-student-photo-upload',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './student-photo-upload.component.html',
  })
export class StudentPhotoUploadComponent implements OnChanges {
  @Input() studentId?: number;
  @Input() photoUrl?: string;
  @Output() photoUploaded = new EventEmitter<string>();

  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  private studentService = inject(StudentService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  uploading = signal(false);
  previewUrl = signal<string | null>(null);

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['photoUrl'] && this.photoUrl) {
      this.previewUrl.set(this.getPhotoUrl(this.photoUrl));
    }
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      
      // Validate file type
      if (!file.type.startsWith('image/')) {
        this.toastService.error(this.translateService.instant('students.photoUpload.invalidFileType'));
        return;
      }

      // Validate file size (5MB)
      if (file.size > 5 * 1024 * 1024) {
        this.toastService.error(this.translateService.instant('students.photoUpload.fileSizeError'));
        return;
      }

      // Show preview
      const reader = new FileReader();
      reader.onload = (e) => {
        this.previewUrl.set(e.target?.result as string);
      };
      reader.readAsDataURL(file);

      // Upload if studentId is provided
      if (this.studentId) {
        this.uploadFile(file);
      } else {
        // Emit file for parent to handle
        this.photoUploaded.emit(URL.createObjectURL(file));
      }
    }
  }

  uploadFile(file: File): void {
    if (!this.studentId) return;

    this.uploading.set(true);
    this.studentService.uploadPhoto(this.studentId, file).subscribe({
      next: (result) => {
        this.uploading.set(false);
        this.previewUrl.set(this.getPhotoUrl(result.photoUrl));
        this.photoUploaded.emit(result.photoUrl);
        this.toastService.success(this.translateService.instant('students.photoUpload.uploadSuccess'));
      },
      error: (err) => {
        this.uploading.set(false);
        const errorMessage = err.error?.message || this.translateService.instant('students.photoUpload.uploadError');
        this.toastService.error(errorMessage);
      }
    });
  }

  onRemove(): void {
    this.previewUrl.set(null);
    if (this.fileInput) {
      this.fileInput.nativeElement.value = '';
    }
    this.photoUploaded.emit('');
  }

  onEditClick(): void {
    this.fileInput?.nativeElement.click();
  }

  getPhotoUrl(url?: string): string {
    if (!url) return '/assets/images/default-avatar.svg';
    if (url.startsWith('http')) return url;
    return `https://localhost:44329${url}`;
  }
}
