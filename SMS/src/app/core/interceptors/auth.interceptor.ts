import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError, finalize } from 'rxjs';
import { AuthService } from '../services/auth.service';

// Global flag to prevent multiple refresh attempts across interceptor instances
let isRefreshing = false;

// Avoid injecting LanguageService here to prevent circular deps:
// TranslateService -> HttpClient -> authInterceptor -> LanguageService -> TranslateService ...
const getLang = (): 'ar' | 'en' => {
  // Prefer persisted choice
  try {
    const stored = localStorage.getItem('language');
    if (stored === 'ar' || stored === 'en') {
      return stored;
    }
  } catch {
    // ignore
  }

  // Fallback: document dir/lang if set by bootstrap
  if (typeof document !== 'undefined') {
    const langAttr = document.documentElement.lang;
    if (langAttr === 'ar' || langAttr === 'en') {
      return langAttr;
    }
  }

  return 'en';
};

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const lang = getLang();

  // Skip interceptor for asset requests (translation files, images, etc.)
  if (req.url.includes('/assets/')) {
    return next(req);
  }

  // Always send Accept-Language header and include credentials for auth endpoints
  if (req.url.includes('/auth/login') || req.url.includes('/auth/refresh') || req.url.includes('/auth/logout')) {
    req = req.clone({
      setHeaders: {
        'Accept-Language': lang
      },
      withCredentials: true // Include cookies in auth requests
    });
    return next(req);
  }

  // Get token (this now validates expiration automatically with 60s buffer)
  let token = authService.getAccessToken();

  // If token is expired or missing, try to refresh before making the request
  if (!token && authService.getRefreshToken() && !isRefreshing && !req.url.includes('/auth/')) {
    isRefreshing = true;

    return authService.refreshToken().pipe(
      switchMap(() => {
        token = authService.getAccessToken();
        if (token) {
          const clonedReq = req.clone({
            setHeaders: {
              Authorization: `Bearer ${token}`,
              'Accept-Language': lang
            }
          });
          return next(clonedReq);
        }
        // Refresh failed, logout
        authService.logout();
        return throwError(() => new Error('Token refresh failed'));
      }),
      catchError((refreshError) => {
        authService.logout();
        return throwError(() => refreshError);
      }),
      finalize(() => {
        // Always reset flag when done
        isRefreshing = false;
      })
    );
  }

  const headers: Record<string, string> = { 'Accept-Language': lang };
  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }

  req = req.clone({
    setHeaders: headers,
    withCredentials: true // Include cookies in all requests
  });

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      // Handle 401 errors (token expired or invalid)
      if (error.status === 401 && !isRefreshing && !req.url.includes('/auth/')) {
        // Check if we have a refresh token to try
        if (authService.getRefreshToken()) {
          isRefreshing = true;

          return authService.refreshToken().pipe(
            switchMap(() => {
              const newToken = authService.getAccessToken();
              if (newToken) {
                const clonedReq = req.clone({
                  setHeaders: {
                    Authorization: `Bearer ${newToken}`,
                    'Accept-Language': lang
                  }
                });
                return next(clonedReq);
              }
              return throwError(() => error);
            }),
            catchError((refreshError) => {
              authService.logout();
              return throwError(() => refreshError);
            }),
            finalize(() => {
              // Always reset flag when done
              isRefreshing = false;
            })
          );
        } else {
          // No refresh token, logout immediately
          authService.logout();
        }
      }

      return throwError(() => error);
    })
  );
};
