import { Component, signal, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AuthService } from '../../../core/services/auth.service';
import { LanguageService } from '../../../shared/services/language.service';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './login.html'
})
export class Login {
  loginForm: FormGroup;
  isLoading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');
  showPassword = signal(false);

  private authService = inject(AuthService);
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private languageService = inject(LanguageService);
  private translate = inject(TranslateService);

  // Expose language service signals for template
  currentLanguage = this.languageService.currentLanguage;
  isRTL = this.languageService.isRTL;

  constructor() {
    // Ensure translation service is using the current language
    const currentLang = this.languageService.getCurrentLanguage();
    this.translate.use(currentLang);

    this.loginForm = this.fb.group({
      emailOrUsername: ['', [Validators.required, this.emailOrUsernameValidator]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      rememberMe: [false]
    });

    // Redirect to dashboard if already authenticated
    if (this.authService.isAuthenticated()) {
      this.router.navigate(['/dashboard']);
    }
  }

  toggleLanguage() {
    this.languageService.toggleLanguage();
  }

  get emailOrUsername() {
    return this.loginForm.get('emailOrUsername');
  }

  // Custom validator for email or username
  private emailOrUsernameValidator(control: any) {
    if (!control.value) {
      return null; // Let required validator handle empty values
    }

    const value = control.value.trim();

    // Check if it's a valid email format
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (emailRegex.test(value)) {
      return null; // Valid email
    }

    // Check if it's a valid username (alphanumeric, underscore, dot, hyphen, 3-50 chars)
    const usernameRegex = /^[a-zA-Z0-9._-]{3,50}$/;
    if (usernameRegex.test(value)) {
      return null; // Valid username
    }

    return { invalidEmailOrUsername: true }; // Invalid format
  }

  get password() {
    return this.loginForm.get('password');
  }

  togglePasswordVisibility() {
    this.showPassword.set(!this.showPassword());
  }

  onSubmit() {
    if (this.loginForm.valid) {
      this.isLoading.set(true);
      this.errorMessage.set('');
      this.successMessage.set('');

      const { emailOrUsername, password, rememberMe } = this.loginForm.value;

      // Call auth service login
      this.authService.login({ emailOrUsername, password }).subscribe({
        next: (response) => {
          this.isLoading.set(false);

          if (response.success && response.data) {
            this.successMessage.set('Login successful! Redirecting...');

            // Store remember me preference if checked
            if (rememberMe) {
              localStorage.setItem('rememberMe', 'true');
            } else {
              localStorage.removeItem('rememberMe');
            }

            // Redirect to dashboard after a short delay
            setTimeout(() => {
              this.router.navigate(['/dashboard']);
            }, 1000);
          } else {
            this.errorMessage.set(response.message || 'Login failed. Please try again.');
          }
        },
        error: (error) => {
          this.isLoading.set(false);

          // Handle different error scenarios
          if (error.error?.message) {
            this.errorMessage.set(error.error.message);
          } else if (error.error?.errors && error.error.errors.length > 0) {
            this.errorMessage.set(error.error.errors[0]);
          } else if (error.status === 401) {
            this.errorMessage.set('Invalid email/username or password. Please try again.');
          } else if (error.status === 0) {
            this.errorMessage.set('Unable to connect to server. Please check your connection.');
          } else {
            this.errorMessage.set('An error occurred during login. Please try again.');
          }
        }
      });
    } else {
      // Mark all fields as touched to show validation errors
      Object.keys(this.loginForm.controls).forEach(key => {
        this.loginForm.get(key)?.markAsTouched();
      });
    }
  }
}
