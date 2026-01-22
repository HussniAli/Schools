import { Component, EventEmitter, Input, Output, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { AttendanceService } from '../../../../../core/services/attendance.service';
import { AttendanceStatus, CreateAttendance, CreateAttendanceDetail } from '../../../../../core/models/attendance.models';
import { StudentListItem } from '../../../../../core/models/student.models';

@Component({
  selector: 'app-student-attendance-modal',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './student-attendance-modal.component.html',
  })
export class StudentAttendanceModalComponent {
  @Input() student: StudentListItem | null = null;
  @Input() sectionId: number | null = null;
  @Input() semesterId: number | null = null;
  @Input() visible = signal(false);
  @Output() attendanceSaved = new EventEmitter<void>();
  @Output() close = new EventEmitter<void>();

  private attendanceService = inject(AttendanceService);

  selectedStatus = signal<AttendanceStatus>(AttendanceStatus.Present);
  notes = signal<string>('');
  saving = signal(false);
  attendanceDate = signal<Date>(new Date());

  readonly AttendanceStatus = AttendanceStatus;

  getPhotoUrl(photoUrl?: string): string {
    if (photoUrl) {
      return photoUrl.startsWith('http') ? photoUrl : `https://localhost:44329${photoUrl}`;
    }
    return '/assets/images/default-avatar.svg';
  }

  get statusOptions() {
    return [
      { value: AttendanceStatus.Present, label: 'Present', labelAr: 'حاضر' },
      { value: AttendanceStatus.Absent, label: 'Absent', labelAr: 'غائب' },
      { value: AttendanceStatus.Late, label: 'Late', labelAr: 'متأخر' },
      { value: AttendanceStatus.Excused, label: 'Excused', labelAr: 'معذور' }
    ];
  }

  onDateChange(event: Event): void {
    const target = event.target as HTMLInputElement;
    if (target.value) {
      this.attendanceDate.set(new Date(target.value));
    }
  }

  onNotesChange(event: Event): void {
    const target = event.target as HTMLTextAreaElement;
    this.notes.set(target.value);
  }

  onStatusChange(event: Event): void {
    const target = event.target as HTMLSelectElement;
    this.selectedStatus.set(+target.value);
  }

  onClose(): void {
    this.visible.set(false);
    this.close.emit();
    this.reset();
  }

  onSave(): void {
    if (!this.student || !this.sectionId || !this.semesterId) {
      return;
    }

    this.saving.set(true);

    const dto: CreateAttendance = {
      classId: this.sectionId,
      semesterId: this.semesterId,
      attendanceDate: this.attendanceDate().toISOString().split('T')[0],
      details: [
        {
          studentId: this.student.id,
          status: this.selectedStatus(),
          notes: this.notes() || undefined
        } as CreateAttendanceDetail
      ]
    };

    this.attendanceService.createAttendance(dto).subscribe({
      next: () => {
        this.attendanceSaved.emit();
        this.onClose();
        this.saving.set(false);
      },
      error: (error) => {
        console.error('Error saving attendance:', error);
        this.saving.set(false);
      }
    });
  }

  private reset(): void {
    this.selectedStatus.set(AttendanceStatus.Present);
    this.notes.set('');
    this.attendanceDate.set(new Date());
  }
}
