import { Component, EventEmitter, Input, Output, OnInit, OnDestroy, OnChanges, SimpleChanges, inject, ChangeDetectionStrategy, ChangeDetectorRef, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule, NavigationEnd } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { filter, Subscription } from 'rxjs';
import { CurrentUserService } from '../../../core/services/current-user.service';
import { UserInfo } from '../../../core/models/auth.models';
import { API_CONFIG } from '../../../core/config/api.config';

export enum UserRole {
  Admin = 'Admin',
  Teacher = 'Teacher',
  Student = 'Student'
}

interface MenuItem {
  icon: string;
  labelKey: string;
  route?: string;
  active?: boolean;
  submenu?: SubMenuItem[];
  roles?: UserRole[]; // Roles that can access this menu item
}

interface SubMenuItem {
  labelKey: string;
  route: string;
  active?: boolean;
  roles?: UserRole[]; // Roles that can access this submenu item
  comingSoon?: boolean; // Indicates if this item shows "coming soon" message
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
  templateUrl: './sidebar.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SidebarComponent implements OnInit, OnDestroy, OnChanges {
  @Input() isOpen = false;
  @Output() close = new EventEmitter<void>();
  @Input() currentUserRole: UserRole | null = null; // Current user's role

  private router = inject(Router);
  private routerSubscription?: Subscription;
  private currentUserService = inject(CurrentUserService);
  private cdr = inject(ChangeDetectorRef);

  expandedItems: Set<number> = new Set();
  
  // User profile data
  userInfo = signal<UserInfo | null>(null);
  isLoadingUser = signal<boolean>(false);
  
  // FIX: Cache filtered menu items instead of using getter
  // This prevents creating new arrays/objects on every change detection cycle
  filteredMenuItemsCache: MenuItem[] = [];

  menuItems: MenuItem[] = [
    { 
      icon: 'bi-speedometer2', 
      labelKey: 'sidebar.dashboard', 
      route: '/dashboard', 
      active: false,
      roles: [UserRole.Admin, UserRole.Teacher, UserRole.Student] // All roles can access dashboard
    },
    // Student specific menu items
    { 
      icon: 'bi-house-door', 
      labelKey: 'sidebar.studentDashboard', 
      route: '/student/dashboard', 
      active: false,
      roles: [UserRole.Student] // Only Students can access
    },
    { 
      icon: 'bi-list-task', 
      labelKey: 'sidebar.myAssignments', 
      route: '/student/assignments', 
      active: false,
      roles: [UserRole.Student] // Only Students can access
    },
    { 
      icon: 'bi-graph-up', 
      labelKey: 'sidebar.myGrades', 
      route: '/student/grades', 
      active: false,
      roles: [UserRole.Student] // Only Students can access
    },
    { 
      icon: 'bi-calendar-week', 
      labelKey: 'sidebar.mySchedule', 
      route: '/student/schedule', 
      active: false,
      roles: [UserRole.Student] // Only Students can access
    },
    { 
      icon: 'bi-journal-text', 
      labelKey: 'sidebar.myExams', 
      route: '/student/exams', 
      active: false,
      roles: [UserRole.Student] // Only Students can access
    },
    // Teacher specific menu items
    { 
      icon: 'bi-person-workspace', 
      labelKey: 'sidebar.teacherDashboard', 
      route: '/teacher/dashboard', 
      active: false,
      roles: [UserRole.Teacher] // Only Teachers can access
    },
    { 
      icon: 'bi-people', 
      labelKey: 'sidebar.myClasses', 
      route: '/teacher/classes', 
      active: false,
      roles: [UserRole.Teacher] // Only Teachers can access
    },
    { 
      icon: 'bi-person-badge', 
      labelKey: 'sidebar.myStudents', 
      route: '/teacher/students', 
      active: false,
      roles: [UserRole.Teacher] // Only Teachers can access
    },
    { 
      icon: 'bi-calendar-check', 
      labelKey: 'sidebar.attendance', 
      route: '/teacher/attendance', 
      active: false,
      roles: [UserRole.Teacher] // Only Teachers can access
    },
    { 
      icon: 'bi-file-earmark-text', 
      labelKey: 'sidebar.assignments', 
      route: '/teacher/assignments', 
      active: false,
      roles: [UserRole.Teacher] // Only Teachers can access
    },
    { 
      icon: 'bi-clipboard-data', 
      labelKey: 'sidebar.grades', 
      route: '/teacher/grades', 
      active: false,
      roles: [UserRole.Teacher] // Only Teachers can access
    },
    { 
      icon: 'bi-calendar-week', 
      labelKey: 'sidebar.teacherSchedule', 
      route: '/teacher/schedule', 
      active: false,
      roles: [UserRole.Teacher] // Only Teachers can access
    },
    // Admin menu items
    { 
      icon: 'bi-gear', 
      labelKey: 'sidebar.adjustsystem', 
      route: '/admin/adjustsystem', 
      active: false,
      roles: [UserRole.Admin] // Only Admin can access
    },
    { 
      icon: 'bi-people', 
      labelKey: 'sidebar.usermanagement', 
      route: '/admin/users', 
      active: false,
      roles: [UserRole.Admin] // Only Admin can access
    },
    { 
      icon: 'bi-person-badge', 
      labelKey: 'sidebar.classmanagement', 
      route: '/admin/classes', 
      active: false,
      roles: [UserRole.Admin] // Only Admin can access
    },
    { 
      icon: 'bi-wallet2', 
      labelKey: 'sidebar.financialmanagement', 
      route: '/admin/financial-management', 
      active: false,
      roles: [UserRole.Admin], // Only Admin can access
      submenu: [
        {
          labelKey: 'sidebar.financialManagementSubmenu.dashboard',
          route: '/admin/financial-management',
          roles: [UserRole.Admin],
          comingSoon: false
        },
        {
          labelKey: 'sidebar.financialManagementSubmenu.studentFeesPlan',
          route: '/admin/financial-management/student-fees-plan',
          roles: [UserRole.Admin],
          comingSoon: false
        },
        {
          labelKey: 'sidebar.financialManagementSubmenu.payment',
          route: '/admin/financial-management/payment',
          roles: [UserRole.Admin],
          comingSoon: false
        }
      ]
    },
    { 
      icon: 'bi-file-text', 
      labelKey: 'sidebar.exammanagement', 
      route: '/admin/exams', 
      active: false,
      roles: [UserRole.Admin] // Only Admin can access
    },
  ];

  ngOnInit(): void {
    // Set initial active state and filter menu items
    this.updateFilteredMenuItems();
    this.updateActiveState();
    
    // Fetch current user info from API
    this.loadUserInfo();
    
    // Subscribe to route changes
    this.routerSubscription = this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => {
        this.updateActiveState();
      });
  }

  /**
   * Load current user information from API
   */
  private loadUserInfo(): void {
    this.isLoadingUser.set(true);
    this.currentUserService.getCurrentUser().subscribe({
      next: (userInfo) => {
        this.userInfo.set(userInfo);
        this.updateUserInfoSignals(userInfo);
        this.isLoadingUser.set(false);
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('Failed to load user info:', error);
        this.userInfo.set(null);
        this.updateUserInfoSignals(null);
        this.isLoadingUser.set(false);
        this.cdr.markForCheck();
      }
    });
  }

  /**
   * Computed signal for user's full name
   */
  userFullName = signal<string>('');

  /**
   * Computed signal for user's profile picture URL
   */
  userProfilePicture = signal<string>('assets/images/avatar-placeholder.svg');

  /**
   * Computed signal for user's role display name
   */
  userRoleDisplayName = signal<string>('');

  /**
   * Get photo URL with proper base URL handling (same as student photo upload)
   */
  private getPhotoUrl(url?: string | null): string {
    if (!url) return 'assets/images/avatar-placeholder.svg';
    if (url.startsWith('http')) return url;
    // Extract base URL from API_CONFIG (remove /api suffix)
    const baseUrl = API_CONFIG.baseUrl.replace('/api', '');
    return `${baseUrl}${url}`;
  }

  /**
   * Update user info signals
   */
  private updateUserInfoSignals(user: UserInfo | null): void {
    if (!user) {
      this.userFullName.set('');
      this.userProfilePicture.set('assets/images/avatar-placeholder.svg');
      this.userRoleDisplayName.set('');
      return;
    }

    this.userFullName.set(user.fullName || '');
    // Use getPhotoUrl to properly handle image URLs (same as student form)
    this.userProfilePicture.set(this.getPhotoUrl(user.profilePicture));
    
    // Map role to display name
    if (user.roles && user.roles.length > 0) {
      const role = user.roles[0];
      const roleDisplayMap: { [key: string]: string } = {
        'Admin': 'System Administrator',
        'Teacher': 'Teacher',
        'Student': 'Student'
      };
      this.userRoleDisplayName.set(roleDisplayMap[role] || role);
    } else {
      this.userRoleDisplayName.set('');
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    // Re-filter menu items when user role changes
    if (changes['currentUserRole']) {
      this.updateFilteredMenuItems();
    }
  }

  ngOnDestroy(): void {
    if (this.routerSubscription) {
      this.routerSubscription.unsubscribe();
    }
  }

  // FIX: Convert getter to method that updates cached value
  private updateFilteredMenuItems(): void {
    if (!this.currentUserRole) {
      this.filteredMenuItemsCache = [];
      return;
    }
    
    this.filteredMenuItemsCache = this.menuItems
      .filter(item => {
        // If no roles specified, allow all (backward compatibility)
        if (!item.roles || item.roles.length === 0) {
          return true;
        }
        // Check if current user role is in allowed roles
        return item.roles.includes(this.currentUserRole!);
      })
      .map(item => {
        // Create a copy to avoid mutating the original
        const filteredItem: MenuItem = { ...item };
        
        // Filter submenu items if they have role restrictions
        if (filteredItem.submenu) {
          filteredItem.submenu = filteredItem.submenu.filter(subItem => {
            if (!subItem.roles || subItem.roles.length === 0) {
              return true;
            }
            return subItem.roles.includes(this.currentUserRole!);
          });
        }
        
        return filteredItem;
      });
  }

  updateActiveState(): void {
    const currentUrl = this.router.url;
    
    this.menuItems.forEach(item => {
      // Check if the current route matches the menu item route
      if (item.route) {
        item.active = currentUrl === item.route || currentUrl.startsWith(item.route + '/');
      }
      
      // Check submenu items
      if (item.submenu) {
        item.submenu.forEach(subItem => {
          subItem.active = currentUrl === subItem.route || currentUrl.startsWith(subItem.route + '/');
          
          // If a submenu item is active, also mark parent as active
          if (subItem.active) {
            item.active = true;
          }
        });
      }
    });
  }

  isRouteActive(route: string): boolean {
    const currentUrl = this.router.url;
    return currentUrl === route || currentUrl.startsWith(route + '/');
  }

  // FIX: Property instead of getter - returns cached value
  get filteredMenuItems(): MenuItem[] {
    return this.filteredMenuItemsCache;
  }

  toggleSubmenu(index: number, event: Event): void {
    event.preventDefault();
    event.stopPropagation();
    
    if (this.expandedItems.has(index)) {
      this.expandedItems.delete(index);
    } else {
      this.expandedItems.add(index);
    }
  }

  isSubmenuExpanded(index: number): boolean {
    return this.expandedItems.has(index);
  }

  closeSidebar(): void {
    this.close.emit();
  }

  handleSubmenuClick(subItem: SubMenuItem, event: Event): void {
    if (subItem.comingSoon) {
      event.preventDefault();
      event.stopPropagation();
      // Show "coming soon" message - using alert for now, can be replaced with toast/notification service
      alert('Coming Soon'); // This will use translation in production
      return;
    }
    this.closeSidebar();
  }
}
