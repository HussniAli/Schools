import { Component, OnInit, inject, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { SidebarComponent, UserRole } from '../sidebar/sidebar.component';
import { HeaderComponent } from '../header/header.component';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, SidebarComponent, HeaderComponent],
  templateUrl: './main-layout.component.html'
})
export class MainLayoutComponent implements OnInit {
  private authService = inject(AuthService);
  
  isSidebarOpen = false;
  currentUserRole: UserRole | null = null;

  constructor() {
    // Watch for changes in current user and update the role
    effect(() => {
      const user = this.authService.currentUser();
      if (user && user.roles && user.roles.length > 0) {
        // Map the role string to UserRole enum
        const role = user.roles[0]; // Take the first role
        if (role === 'Admin') {
          this.currentUserRole = UserRole.Admin;
        } else if (role === 'Teacher') {
          this.currentUserRole = UserRole.Teacher;
        } else if (role === 'Student') {
          this.currentUserRole = UserRole.Student;
        }
      }
    });
  }

  ngOnInit(): void {
    // Initial role check
    const user = this.authService.currentUser();
    if (user && user.roles && user.roles.length > 0) {
      const role = user.roles[0];
      if (role === 'Admin') {
        this.currentUserRole = UserRole.Admin;
      } else if (role === 'Teacher') {
        this.currentUserRole = UserRole.Teacher;
      } else if (role === 'Student') {
        this.currentUserRole = UserRole.Student;
      }
    }
  }

  toggleSidebar(): void {
    this.isSidebarOpen = !this.isSidebarOpen;
  }

  closeSidebar(): void {
    this.isSidebarOpen = false;
  }
}
