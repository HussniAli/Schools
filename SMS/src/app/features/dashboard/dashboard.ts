import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, TranslateModule],
  templateUrl: './dashboard.html'
})
export class Dashboard {
  constructor(private router: Router) {}

  logout() {
    localStorage.removeItem('rememberMe');
    this.router.navigate(['/login']);
  }
}
