import { Injectable, signal, inject, PLATFORM_ID } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap, catchError, throwError, of, share } from 'rxjs';
import { isPlatformBrowser } from '@angular/common';
import { API_CONFIG } from '../config/api.config';
import { LoginRequest, LoginResponse, UserInfo, ApiResponse } from '../models/auth.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private platformId = inject(PLATFORM_ID);

  // Signals for reactive state management
  public isAuthenticated = signal<boolean>(false);
  public currentUser = signal<UserInfo | null>(null);
  public accessToken = signal<string | null>(null);

  private readonly ACCESS_TOKEN_KEY = 'access_token';
  private readonly USER_KEY = 'user';
  private readonly TOKEN_EXPIRATION_BUFFER = 60000; // 60 seconds before expiration

  // Token refresh queue to prevent concurrent refresh requests
  private refreshTokenQueue: Observable<ApiResponse<LoginResponse>> | null = null;
  
  // Note: Refresh token is stored in HttpOnly cookie by backend (more secure)

  constructor() {
    // Check if user is already logged in on service initialization
    if (isPlatformBrowser(this.platformId)) {
      this.loadStoredAuth();
    }
  }

  /**
   * Login user with email and password
   */
  login(credentials: LoginRequest): Observable<ApiResponse<LoginResponse>> {
    return this.http.post<ApiResponse<LoginResponse>>(
      `${API_CONFIG.baseUrl}/auth/login`,
      credentials
    ).pipe(
      tap(response => {
        if (response.success && response.data) {
          this.handleLoginSuccess(response.data);
        }
      }),
      catchError(error => {
        // Don't log sensitive errors in production
        if (typeof window !== 'undefined' && (window as any).ngDevMode) {
          console.error('Login error:', error);
        }
        return throwError(() => error);
      })
    );
  }

  /**
   * Handle successful login
   * Note: Refresh token is automatically stored in HttpOnly cookie by backend
   */
  private handleLoginSuccess(loginResponse: LoginResponse): void {
    if (isPlatformBrowser(this.platformId)) {
      // Store access token and user info
      localStorage.setItem(this.ACCESS_TOKEN_KEY, loginResponse.accessToken);
      localStorage.setItem(this.USER_KEY, JSON.stringify(loginResponse.user));

      // Update signals
      this.accessToken.set(loginResponse.accessToken);
      this.currentUser.set(loginResponse.user);
      this.isAuthenticated.set(true);

      // Set language from user preferences
      this.setUserLanguage(loginResponse.user);
    }
  }

  /**
   * Load stored authentication data from localStorage
   */
  private loadStoredAuth(): void {
    const token = localStorage.getItem(this.ACCESS_TOKEN_KEY);
    const userStr = localStorage.getItem(this.USER_KEY);

    if (token && userStr) {
      try {
        const user = JSON.parse(userStr) as UserInfo;
        
        // Verify token is still valid (not expired)
        if (this.isTokenValid(token)) {
          this.accessToken.set(token);
          this.currentUser.set(user);
          this.isAuthenticated.set(true);
          
          // Set language from user preferences
          this.setUserLanguage(user);
        } else {
          // Token expired - interceptor will handle refresh using HttpOnly cookie
          this.accessToken.set(null);
          this.currentUser.set(user); // Keep user info for display
          this.isAuthenticated.set(false);
        }
      } catch (error) {
        // Don't log sensitive errors in production
        if (typeof window !== 'undefined' && (window as any).ngDevMode) {
          console.error('Error parsing stored user data:', error);
        }
        this.clearAuth();
      }
    }
  }

  /**
   * Check if JWT token is valid (not expired)
   * Includes a 60-second buffer to refresh before actual expiration
   */
  private isTokenValid(token: string): boolean {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const exp = payload.exp * 1000; // Convert to milliseconds
      // Add buffer to refresh token before it actually expires
      return Date.now() < (exp - this.TOKEN_EXPIRATION_BUFFER);
    } catch {
      return false;
    }
  }

  /**
   * Refresh access token using HttpOnly cookie
   * Uses a queue to prevent concurrent refresh requests
   */
  refreshToken(): Observable<ApiResponse<LoginResponse>> {
    // If already refreshing, return the existing observable
    if (this.refreshTokenQueue) {
      return this.refreshTokenQueue;
    }

    // Refresh token is automatically sent via HttpOnly cookie
    // No need to send anything in request body
    this.refreshTokenQueue = this.http.post<ApiResponse<LoginResponse>>(
      `${API_CONFIG.baseUrl}/auth/refresh`,
      {} // Empty body - refresh token comes from cookie
    ).pipe(
      tap(response => {
        if (response.success && response.data) {
          this.handleLoginSuccess(response.data);
        }
        // Clear the queue after successful refresh
        this.refreshTokenQueue = null;
      }),
      catchError(error => {
        // Don't log sensitive errors in production
        if (typeof window !== 'undefined' && (window as any).ngDevMode) {
          console.error('Token refresh error:', error);
        }
        // Clear the queue on error
        this.refreshTokenQueue = null;
        this.logout();
        return throwError(() => error);
      }),
      share() // Share the observable among multiple subscribers
    );

    return this.refreshTokenQueue;
  }

  /**
   * Logout user - Clears HttpOnly cookie on server and local storage
   */
  logout(): void {
    // Call logout endpoint to revoke refresh token and clear HttpOnly cookie
    this.http.post<ApiResponse<boolean>>(
      `${API_CONFIG.baseUrl}/auth/logout`,
      {} // Empty body - refresh token comes from cookie
    ).subscribe({
      next: () => {
        this.clearAuth();
        this.router.navigate(['/login']);
      },
      error: () => {
        // Even if logout API call fails, clear local auth
        this.clearAuth();
        this.router.navigate(['/login']);
      }
    });
  }

  /**
   * Clear authentication data from localStorage
   * Note: HttpOnly cookie is cleared by backend
   */
  private clearAuth(): void {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.removeItem(this.ACCESS_TOKEN_KEY);
      localStorage.removeItem(this.USER_KEY);
      // Note: We keep 'language' in localStorage for guest users
    }
    
    this.accessToken.set(null);
    this.currentUser.set(null);
    this.isAuthenticated.set(false);
  }

  /**
   * Get stored access token (only if valid/not expired)
   */
  getAccessToken(): string | null {
    if (isPlatformBrowser(this.platformId)) {
      const token = localStorage.getItem(this.ACCESS_TOKEN_KEY);
      if (token && this.isTokenValid(token)) {
        return token;
      }
      // Token is expired or invalid, remove it and update signal
      if (token) {
        localStorage.removeItem(this.ACCESS_TOKEN_KEY);
        // Update signal to reflect token is no longer available
        if (this.accessToken() === token) {
          this.accessToken.set(null);
        }
      }
      return null;
    }
    return null;
  }

  /**
   * Check if refresh token exists (in HttpOnly cookie)
   * Note: We can't directly access HttpOnly cookies from JavaScript
   * This method checks if we should attempt a refresh
   */
  getRefreshToken(): boolean {
    // Refresh token is in HttpOnly cookie - we can't access it directly
    // Return true to indicate we should attempt refresh
    // The cookie will be sent automatically by the browser
    return isPlatformBrowser(this.platformId);
  }

  /**
   * Get current user
   */
  getCurrentUser(): UserInfo | null {
    return this.currentUser();
  }

  /**
   * Check if user has a specific role
   */
  hasRole(role: string): boolean {
    const user = this.currentUser();
    return user?.roles.includes(role) ?? false;
  }

  /**
   * Check if user has any of the specified roles
   */
  hasAnyRole(roles: string[]): boolean {
    const user = this.currentUser();
    if (!user) return false;
    return roles.some(role => user.roles.includes(role));
  }

  /**
   * Update user's language preference in backend
   */
  updateLanguagePreference(language: string): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(
      `${API_CONFIG.baseUrl}/currentuser/language`,
      { language }
    ).pipe(
      tap(response => {
        if (response.success && this.currentUser()) {
          // Update current user's preferred language in local state
          const updatedUser = { ...this.currentUser()!, preferredLanguage: language };
          this.currentUser.set(updatedUser);
          localStorage.setItem(this.USER_KEY, JSON.stringify(updatedUser));
        }
      }),
      catchError(error => {
        if (typeof window !== 'undefined' && (window as any).ngDevMode) {
          console.error('Error updating language preference:', error);
        }
        return throwError(() => error);
      })
    );
  }

  /**
   * Set language from user preferences
   * This avoids circular dependency (AuthService -> LanguageService -> HttpClient -> AuthInterceptor -> AuthService)
   * 
   * Priority: Manual selection (localStorage) > Backend preference
   * If no manual selection exists, use backend preference and sync it to localStorage
   */
  private setUserLanguage(user: UserInfo): void {
    if (!isPlatformBrowser(this.platformId)) {
      return;
    }

    // Priority 1: Manual language selection (most recent user choice)
    const manualSelection = localStorage.getItem('language');
    let languageToSet: string | null = null;
    
    if (manualSelection === 'ar' || manualSelection === 'en') {
      // User has manually selected a language - use it
      languageToSet = manualSelection;
    }
    // Priority 2: User's preferred language from backend (initial preference)
    else if (user.preferredLanguage && (user.preferredLanguage === 'ar' || user.preferredLanguage === 'en')) {
      // No manual selection, use backend preference and sync to localStorage
      languageToSet = user.preferredLanguage;
      localStorage.setItem('language', languageToSet);
    }

    if (languageToSet) {
      // Dispatch custom event to notify LanguageService
      // Use setTimeout to ensure LanguageService event listener is registered
      setTimeout(() => {
        window.dispatchEvent(new CustomEvent('userLanguageChanged', { 
          detail: { language: languageToSet },
          bubbles: true
        }));
      }, 0);
    }
  }
}
