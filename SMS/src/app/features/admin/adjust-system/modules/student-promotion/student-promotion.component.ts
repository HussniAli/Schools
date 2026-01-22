import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-student-promotion',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  template: `
    <div class="content-container max-width">
      <div class="page-header">
        <h1 class="page-title">
          <i class="bi bi-person-walking"></i>
          {{ 'adjustSystem.modules.studentPromotion' | translate }}
        </h1>
      </div>
      <div class="content-card">
        <div class="card-body text-center py-5">
          <i class="bi bi-person-walking text-muted" style="font-size: 3rem;"></i>
          <h5 class="mt-3">{{ 'adjustSystem.modules.studentPromotion' | translate }}</h5>
          <p class="text-muted">{{ 'adjustSystem.underDevelopment' | translate }}</p>
        </div>
      </div>
    </div>
  `
})
export class StudentPromotionComponent {}
