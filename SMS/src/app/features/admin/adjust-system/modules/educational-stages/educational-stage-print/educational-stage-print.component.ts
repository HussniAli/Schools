import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { EducationalStageService } from '../../../../../../core/services/educational-stage.service';
import { EducationalStageDetailsDto } from '../../../../../../core/models/educational-stage.models';

@Component({
  selector: 'app-educational-stage-print',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './educational-stage-print.component.html',
  })
export class EducationalStagePrintComponent implements OnInit {
  private educationalStageService = inject(EducationalStageService);
  private route = inject(ActivatedRoute);
  private translateService = inject(TranslateService);

  loading = signal(true);
  error = signal<string | null>(null);
  stage = signal<EducationalStageDetailsDto | null>(null);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadStage(+id);
    } else {
      this.error.set('Invalid stage ID');
      this.loading.set(false);
    }
  }

  private loadStage(id: number): void {
    this.loading.set(true);
    this.educationalStageService.getById(id).subscribe({
      next: (data) => {
        this.stage.set(data);
        this.loading.set(false);
        // Auto print when loaded
        setTimeout(() => window.print(), 500);
      },
      error: (err) => {
        console.error('Failed to load educational stage:', err);
        this.error.set(this.translateService.instant('educationalStages.loadError'));
        this.loading.set(false);
      }
    });
  }

  formatTime(timeStr: string): string {
    if (!timeStr) return '';
    return timeStr.substring(0, 5);
  }

  getDayName(dayOfWeek: number): string {
    const days = [
      'educationalStages.days.sunday',
      'educationalStages.days.monday',
      'educationalStages.days.tuesday',
      'educationalStages.days.wednesday',
      'educationalStages.days.thursday',
      'educationalStages.days.friday',
      'educationalStages.days.saturday'
    ];
    return days[dayOfWeek] || '';
  }

  getTimetableForDay(dayOfWeek: number): any[] {
    const timetable = this.stage()?.timetable || [];
    return timetable
      .filter(t => t.dayOfWeek === dayOfWeek)
      .sort((a, b) => a.periodNo - b.periodNo);
  }

  getCurrentLanguage(): string {
    return this.translateService.currentLang || 'ar';
  }
}
