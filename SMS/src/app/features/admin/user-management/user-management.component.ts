import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { UsersDashboardService } from '../../../core/services/users-dashboard.service';
import { UsersSummary, DashboardTile } from '../../../core/models/users-dashboard.models';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
  templateUrl: './user-management.component.html',
  })
export class UserManagementComponent implements OnInit {
  private usersDashboardService = inject(UsersDashboardService);
  private translateService = inject(TranslateService);

  // State signals
  loading = signal(true);
  error = signal<string | null>(null);
  usingFallback = signal(false);
  usersSummary = signal<UsersSummary | null>(null);

  // Dashboard tiles
  tiles = signal<DashboardTile[]>([]);

  // Track array for ngFor
  get tilesArray(): DashboardTile[] {
    return this.tiles();
  }

  // Track array for skeleton
  skeletonArray = [1, 2, 3, 4, 5, 6];

  ngOnInit(): void {
    this.loadUsersSummary();
  }

  private loadUsersSummary(): void {
    this.loading.set(true);
    this.error.set(null);
    this.usingFallback.set(false);

    this.usersDashboardService.getUsersSummary().subscribe({
      next: (summary: UsersSummary) => {
        this.usersSummary.set(summary);
        this.buildTiles(summary);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        console.error('Error loading users summary:', err);
        this.error.set('Failed to load users summary');
        // Use mock data even if service fallback didn't work
        const mockSummary: UsersSummary = {
          students: 856,
          parents: 245,
          teachers: 32,
          admins: 5,
          managers: 8,
          counselors: 12
        };
        this.usersSummary.set(mockSummary);
        this.buildTiles(mockSummary);
        this.usingFallback.set(true);
        this.loading.set(false);
      }
    });
  }

  private buildTiles(summary: UsersSummary): void {
    const tilesData: DashboardTile[] = [
      {
        id: 'students',
        titleKey: 'userManagement.tiles.students',
        titleAr: 'إدارة الطلاب',
        titleEn: 'Students Management',
        count: summary.students,
        icon: 'bi-mortarboard-fill',
        color: '#45B7D1',
        bgColor: '#F0F9FB',
        route: '/admin/users/students'
      },
      {
        id: 'teachers',
        titleKey: 'userManagement.tiles.teachers',
        titleAr: 'إدارة المعلمين',
        titleEn: 'Teachers Management',
        count: summary.teachers,
        icon: 'bi-person-badge-fill',
        color: '#4ECDC4',
        bgColor: '#F0FDFC',
        route: '/admin/users/teachers'
      },
      {
        id: 'parents',
        titleKey: 'userManagement.tiles.parents',
        titleAr: 'إدارة أولياء الأمور',
        titleEn: 'Parents Management',
        count: summary.parents,
        icon: 'bi-people-fill',
        color: '#FF6B35',
        bgColor: '#FFF4F0',
        route: '/admin/users/parents'
      },
      {
        id: 'admins',
        titleKey: 'userManagement.tiles.admins',
        titleAr: 'الإدارة',
        titleEn: 'Admins Management',
        count: summary.admins,
        icon: 'bi-shield-check',
        color: '#2C3E50',
        bgColor: '#F8F9FA',
        route: '/admin/users/admins'
      },
      {
        id: 'managers',
        titleKey: 'userManagement.tiles.managers',
        titleAr: 'إدارة المدراء',
        titleEn: 'Managers Management',
        count: summary.managers,
        icon: 'bi-briefcase-fill',
        color: '#F39C12',
        bgColor: '#FEF9E7',
        route: '/admin/users/managers'
      },
      {
        id: 'counselors',
        titleKey: 'userManagement.tiles.counselors',
        titleAr: 'إدارة المرشدين',
        titleEn: 'Counselors Management',
        count: summary.counselors,
        icon: 'bi-heart-fill',
        color: '#9B59B6',
        bgColor: '#F9F5FC',
        route: '/admin/users/counselors'
      }
    ];

    this.tiles.set(tilesData);
  }

  getCurrentLanguage(): string {
    return this.translateService.currentLang || 'ar';
  }

  getTileTitle(tile: DashboardTile): string {
    const lang = this.getCurrentLanguage();
    return lang === 'ar' ? tile.titleAr : tile.titleEn;
  }

  trackById(index: number, tile: DashboardTile): string {
    return tile.id;
  }

  trackByIndex(index: number): number {
    return index;
  }
}
