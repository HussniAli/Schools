import { Component, OnInit, inject, ChangeDetectionStrategy, DestroyRef, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../services/language.service';
import { filter, distinctUntilChanged, map } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

interface Breadcrumb {
  label: string;
  route: string;
  translationKey?: string;
}

@Component({
  selector: 'app-breadcrumb',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
  templateUrl: './breadcrumb.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class BreadcrumbComponent implements OnInit {
  breadcrumbs: Breadcrumb[] = [];
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);

  private translateService = inject(TranslateService);
  private languageService = inject(LanguageService);

  // Route to translation key mapping (no hardcoded labels)
  private routeLabels: { [key: string]: string } = {
    'dashboard': 'breadcrumb.dashboard',
    'academic-year': 'breadcrumb.academicYear',
    'academic-years': 'breadcrumb.academicYear',
    'students': 'breadcrumb.students',
    'teachers': 'breadcrumb.teachers',
    'classes': 'breadcrumb.classes',
    'subjects': 'breadcrumb.subjects',
    'attendance': 'breadcrumb.attendance',
    'assignments': 'breadcrumb.assignments',
    'exams': 'breadcrumb.exams',
    'complaints': 'breadcrumb.complaints',
    'adjustsystem': 'breadcrumb.adjustSystem',
    'admin': 'breadcrumb.admin',
    'documents': 'breadcrumb.documents',
    'school-data': 'breadcrumb.schoolData',
    'preferences': 'breadcrumb.preferences',
    'financial-year': 'breadcrumb.financialYear',
    'permissions': 'breadcrumb.permissions',
    'outgoing-data': 'breadcrumb.outgoingData',
    'incoming-data': 'breadcrumb.incomingData',
    'academic-calendar': 'breadcrumb.academicCalendar',
    'evaluation-criteria': 'breadcrumb.evaluationCriteria',
    'student-promotion': 'breadcrumb.studentPromotion',
    'grades-and-sections': 'breadcrumb.gradesAndSections',
    'financial-management': 'breadcrumb.financialManagement',
    'student-fees-plan': 'breadcrumb.studentFeesPlan',
    'add': 'breadcrumb.add',
    'edit': 'breadcrumb.edit'
  };

  constructor(
    private router: Router,
    private activatedRoute: ActivatedRoute
  ) { }

  ngOnInit(): void {
    // FIX: Build initial breadcrumbs immediately in ngOnInit - no microtask needed
    this.buildBreadcrumbs();

    // Update breadcrumbs on route change with automatic cleanup
    this.router.events
      .pipe(
        filter(event => event instanceof NavigationEnd),
        distinctUntilChanged((prev, curr) => {
          // Only rebuild if URL actually changed
          return (prev as NavigationEnd).urlAfterRedirects === (curr as NavigationEnd).urlAfterRedirects;
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        this.buildBreadcrumbs();
      });

    // Rebuild on language change with automatic cleanup
    this.translateService.onLangChange
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.buildBreadcrumbs());
  }

  private buildBreadcrumbs(): void {
    const breadcrumbs: Breadcrumb[] = [];
    let route = this.activatedRoute.root;
    let url = '';

    // Always add home/dashboard as first breadcrumb
    breadcrumbs.push({
      label: '',
      route: '/dashboard',
      translationKey: 'breadcrumb.home'
    });

    // Traverse the route tree
    while (route.firstChild) {
      route = route.firstChild;

      // Handle all URL segments in the current route
      if (route.snapshot.url.length > 0) {
        route.snapshot.url.forEach(segment => {
          const segmentPath = segment.path;
          url += `/${segmentPath}`;

          // Skip empty segments and certain routes
          if (segmentPath && segmentPath !== 'login') {
            const translationKey = this.routeLabels[segmentPath];

            if (translationKey) {
              breadcrumbs.push({
                label: '',
                route: url,
                translationKey: translationKey
              });
            } else {
              // Fallback: use the segment as label (capitalized)
              breadcrumbs.push({
                label: this.formatLabel(segmentPath),
                route: url
              });
            }
          }
        });
      }
    }

    this.breadcrumbs = breadcrumbs;
    this.cdr.markForCheck();
  }

  private formatLabel(segment: string): string {
    // Convert kebab-case to readable label
    return segment
      .split('-')
      .map(word => word.charAt(0).toUpperCase() + word.slice(1))
      .join(' ');
  }

  onBreadcrumbClick(route: string, event: MouseEvent): void {
    // Ensure navigation works even if clicking on current route
    const currentUrl = this.router.url;
    if (currentUrl === route || currentUrl === route + '/') {
      // If already on this route, still navigate to refresh/reload
      event.preventDefault();
      this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
        this.router.navigate([route]);
      });
    }
    // Otherwise, let routerLink handle the navigation
  }
}
