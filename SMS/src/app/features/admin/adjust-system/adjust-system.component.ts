import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { UserRole } from '../../../shared/layout/sidebar/sidebar.component';
import { SystemSummaryService } from '../../../core/services/system-summary.service';
import { SystemModule } from '../../../core/models/system-summary.models';

@Component({
  selector: 'app-adjust-system',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
  templateUrl: './adjust-system.component.html',
})
export class AdjustSystemComponent implements OnInit {
  private systemSummaryService = inject(SystemSummaryService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);
  
  currentUserRole: UserRole | null = null;
  isAdmin: boolean = false;
  isLoading: boolean = true;
  modules: SystemModule[] = [
    {
      id: 'educational-stages',
      title: 'المراحل التعليمية',
      titleKey: 'adjustSystem.modules.documents',
      count: 0,
      icon: 'bi-layers-fill',
      route: '/admin/adjustsystem/educational-stages'
    },
    {
      id: 'school-data',
      title: 'بيانات المدرسة',
      titleKey: 'adjustSystem.modules.schoolData',
      count: 0,
      icon: 'bi-building',
      route: '/admin/adjustsystem/school-data'
    },
    {
      id: 'academic-year',
      title: 'السنة الدراسية',
      titleKey: 'adjustSystem.modules.academicYear',
      count: 0,
      icon: 'bi-calendar-event',
      route: '/admin/adjustsystem/academic-year'
    },
    {
      id: 'grades-and-sections',
      title: 'الصفوف والشعب',
      titleKey: 'adjustSystem.modules.gradesAndSections',
      count: 0,
      icon: 'bi-gear',
      route: '/admin/adjustsystem/grades-and-sections'
    },
    {
      id: 'subjects',
      title: 'المواد الدراسية',
      titleKey: 'adjustSystem.modules.subjects',
      count: 0,
      icon: 'bi-book',
      route: '/admin/adjustsystem/subjects'
    },
    {
      id: 'financial-year',
      title: 'السنة المالية للمدرسة',
      titleKey: 'adjustSystem.modules.financialYear',
      count: 0,
      icon: 'bi-currency-dollar',
      route: '/admin/adjustsystem/financial-year'
    },
    {
      id: 'permissions',
      title: 'الصلاحيات',
      titleKey: 'adjustSystem.modules.permissions',
      count: 0,
      icon: 'bi-shield-check',
      route: '/admin/adjustsystem/permissions'
    },
    {
      id: 'courses',
      title: 'المقررات الدراسية',
      titleKey: 'adjustSystem.modules.courses',
      count: 0,
      icon: 'bi-upload',
      route: '/admin/adjustsystem/courses'
    },
    {
      id: 'questions',
      title: 'الأسئلة',
      titleKey: 'adjustSystem.modules.questions',
      count: 0,
      icon: 'bi-question-circle',
      route: '/admin/adjustsystem/questions'
    },
    {
      id: 'schedule',
      title: 'الجدول الدراسي',
      titleKey: 'adjustSystem.modules.schedule',
      count: 0,
      icon: 'bi-calendar-week',
      route: '/admin/adjustsystem/schedule'
    },
    {
      id: 'fees',
      title: 'الرسوم',
      titleKey: 'adjustSystem.modules.fees',
      count: 0,
      icon: 'bi-cash-coin',
      route: '/admin/adjustsystem/fees'
    },
    {
      id: 'evaluation-criteria',
      title: 'معايير التقييم',
      titleKey: 'adjustSystem.modules.evaluationCriteria',
      count: 0,
      icon: 'bi-hand-thumbs-up',
      route: '/admin/adjustsystem/evaluation-criteria'
    },
    {
      id: 'student-promotion',
      title: 'ترفيع الطلاب',
      titleKey: 'adjustSystem.modules.studentPromotion',
      count: 0,
      icon: 'bi-person-walking',
      route: '/admin/adjustsystem/student-promotion'
    }
  ];

  ngOnInit(): void {
    // Check user role
    const storedRole = localStorage.getItem('userRole');
    if (storedRole) {
      this.currentUserRole = storedRole as UserRole;
    } else {
      // Default to Admin for development - remove this in production
      this.currentUserRole = UserRole.Admin;
    }
    
    // Check if user is admin
    this.isAdmin = this.currentUserRole === UserRole.Admin;
    
    // Redirect if not admin
    if (!this.isAdmin) {
      this.router.navigate(['/dashboard']);
      return;
    }

    // Load system summary data
    this.loadSystemSummary();
  }

  /**
   * Load system summary data from API
   */
  private loadSystemSummary(): void {
    this.isLoading = true;
    
    this.systemSummaryService.getSystemSummary().subscribe({
      next: (summary) => {
        // Update module counts with real data from API
        this.updateModuleCounts(summary);
        this.isLoading = false;
        // Manually trigger change detection to ensure UI updates
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading system summary:', error);
        this.isLoading = false;
        // Counts remain as default/mock values
      }
    });
  }

  /**
   * Update module counts with data from API
   */
  private updateModuleCounts(summary: any): void {
    const moduleMap: { [key: string]: string } = {
      'educational-stages': 'educationalStages',
      'school-data': 'schoolData',
      'academic-year': 'academicYears',
      'grades-and-sections': 'sections',  // Using sections count for grades-and-sections
      'subjects': 'subjects',
      'financial-year': 'financialYears',
      'permissions': 'permissions',
      'courses': 'courses',
      'questions': 'questions',
      'schedule': 'schedules',
      'fees': 'fees',
      'evaluation-criteria': 'evaluationCriteria',
      'student-promotion': 'studentPromotions'
    };

    this.modules = this.modules.map(module => {
      const dataKey = moduleMap[module.id];
      const newCount = summary[dataKey] ?? module.count;
      return {
        ...module,
        count: newCount
      };
    });
  }

  onAddNew(module: SystemModule): void {
    // Handle add new action
    console.log('Add new item for:', module.title);
    if (module.route) {
      // Navigate to add page or open modal
    }
  }
}
