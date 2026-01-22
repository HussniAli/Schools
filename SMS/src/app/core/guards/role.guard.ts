import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { UserRole } from '../../shared/layout/sidebar/sidebar.component';
import { AuthService } from '../services/auth.service';

/**
 * Generic role guard that checks if user has one of the allowed roles
 */
export function roleGuard(allowedRoles: UserRole[]): CanActivateFn {
  return (route, state) => {
    const router = inject(Router);
    const authService = inject(AuthService);
    
    // Check if user is authenticated
    if (!authService.isAuthenticated()) {
      router.navigate(['/login']);
      return false;
    }
    
    // Check if user has one of the allowed roles
    const allowedRoleNames = allowedRoles.map(role => role.toString());
    if (authService.hasAnyRole(allowedRoleNames)) {
      return true;
    }
    
    // Redirect to dashboard if not authorized
    router.navigate(['/dashboard']);
    return false;
  };
}

/**
 * Guard for Admin role only
 */
export const adminGuard: CanActivateFn = roleGuard([UserRole.Admin]);

/**
 * Guard for Teacher role only
 */
export const teacherGuard: CanActivateFn = roleGuard([UserRole.Teacher]);

/**
 * Guard for Student role only
 */
export const studentGuard: CanActivateFn = roleGuard([UserRole.Student]);

/**
 * Guard for Admin and Teacher roles
 */
export const adminOrTeacherGuard: CanActivateFn = roleGuard([UserRole.Admin, UserRole.Teacher]);

/**
 * Guard for Teacher and Student roles
 */
export const teacherOrStudentGuard: CanActivateFn = roleGuard([UserRole.Teacher, UserRole.Student]);

/**
 * Guard for all authenticated users (Admin, Teacher, Student)
 */
export const authenticatedGuard: CanActivateFn = roleGuard([UserRole.Admin, UserRole.Teacher, UserRole.Student]);
