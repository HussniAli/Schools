import { Component, OnInit, ViewChild, ElementRef, AfterViewInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { FormsModule } from '@angular/forms';
import { Chart, registerables } from 'chart.js';
import { FinancialDashboardService } from '../../../core/services/financial-dashboard.service';
import { AcademicYearService } from '../../../core/services/academic-year.service';
import { FinancialDashboardData } from '../../../core/models/financial-dashboard.models';

// Register Chart.js components
Chart.register(...registerables);

@Component({
  selector: 'app-financial-management',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule, FormsModule],
  templateUrl: './financial-management.component.html',
  })
export class FinancialManagementComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('monthlyRevenueChart') monthlyRevenueChartRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('paymentMethodChart') paymentMethodChartRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('feeTypeChart') feeTypeChartRef!: ElementRef<HTMLCanvasElement>;

  dashboardData: FinancialDashboardData | null = null;
  academicYears: Array<{ id: number; name: string }> = [];
  selectedYearId: number | null = null;
  isLoading = false;
  errorMessage: string | null = null;

  private monthlyRevenueChart?: Chart;
  private paymentMethodChart?: Chart;
  private feeTypeChart?: Chart;

  constructor(
    private location: Location,
    private financialDashboardService: FinancialDashboardService,
    private academicYearService: AcademicYearService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadAcademicYears();
  }

  ngAfterViewInit(): void {
    // Charts will be initialized after data is loaded
  }

  loadAcademicYears(): void {
    this.academicYearService.getLookup('', 50).subscribe({
      next: (result) => {
        this.academicYears = result;
        // Set first year as default
        if (this.academicYears.length > 0) {
          this.selectedYearId = this.academicYears[0].id;
          this.loadDashboardData();
        }
      },
      error: (error) => {
        console.error('Error loading academic years:', error);
        this.errorMessage = 'Failed to load academic years';
      }
    });
  }

  onYearChange(): void {
    if (this.selectedYearId) {
      this.loadDashboardData();
    }
  }

  loadDashboardData(): void {
    if (!this.selectedYearId) return;

    this.isLoading = true;
    this.errorMessage = null;

    this.financialDashboardService.getDashboardData({ academicYearId: this.selectedYearId }).subscribe({
      next: (data) => {
        this.dashboardData = data;
        this.isLoading = false;
        
        // Force change detection to ensure ViewChild elements are available
        this.cdr.detectChanges();
        
        // Wait for view to update then initialize charts
        // Use requestAnimationFrame to ensure DOM is ready
        requestAnimationFrame(() => {
          setTimeout(() => {
            this.initializeCharts();
          }, 100);
        });
      },
      error: (error) => {
        console.error('Error loading dashboard data:', error);
        this.errorMessage = 'Failed to load dashboard data';
        this.isLoading = false;
      }
    });
  }

  initializeCharts(): void {
    if (!this.dashboardData) return;

    this.destroyCharts();
    
    this.initMonthlyRevenueChart();
    this.initPaymentMethodChart();
    this.initFeeTypeChart();
  }

  initMonthlyRevenueChart(): void {
    if (!this.monthlyRevenueChartRef?.nativeElement || !this.dashboardData) {
      console.warn('Monthly revenue chart element not available');
      return;
    }

    const ctx = this.monthlyRevenueChartRef.nativeElement.getContext('2d');
    if (!ctx) {
      console.warn('Could not get 2D context for monthly revenue chart');
      return;
    }

    const monthlyData = this.dashboardData.monthlyRevenue;
    if (!monthlyData || monthlyData.length === 0) {
      console.warn('No monthly revenue data available');
      return;
    }

    this.monthlyRevenueChart = new Chart(ctx, {
      type: 'bar',
      data: {
        labels: monthlyData.map(m => m.monthName),
        datasets: [{
          label: 'Revenue',
          data: monthlyData.map(m => m.revenue),
          backgroundColor: 'rgba(54, 162, 235, 0.6)',
          borderColor: 'rgba(54, 162, 235, 1)',
          borderWidth: 1
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            display: false
          },
          title: {
            display: false
          }
        },
        scales: {
          y: {
            beginAtZero: true,
            ticks: {
              callback: (value) => {
                return '$' + value.toLocaleString();
              }
            }
          }
        }
      }
    });
  }

  initPaymentMethodChart(): void {
    if (!this.paymentMethodChartRef?.nativeElement || !this.dashboardData) {
      console.warn('Payment method chart element not available');
      return;
    }

    const ctx = this.paymentMethodChartRef.nativeElement.getContext('2d');
    if (!ctx) {
      console.warn('Could not get 2D context for payment method chart');
      return;
    }

    const paymentMethods = this.dashboardData.paymentMethodBreakdown;
    if (!paymentMethods || paymentMethods.length === 0) {
      console.warn('No payment method data available');
      return;
    }

    this.paymentMethodChart = new Chart(ctx, {
      type: 'doughnut',
      data: {
        labels: paymentMethods.map(pm => pm.paymentMethod),
        datasets: [{
          data: paymentMethods.map(pm => pm.amount),
          backgroundColor: [
            'rgba(255, 99, 132, 0.6)',
            'rgba(54, 162, 235, 0.6)',
            'rgba(255, 206, 86, 0.6)',
            'rgba(75, 192, 192, 0.6)',
            'rgba(153, 102, 255, 0.6)'
          ],
          borderColor: [
            'rgba(255, 99, 132, 1)',
            'rgba(54, 162, 235, 1)',
            'rgba(255, 206, 86, 1)',
            'rgba(75, 192, 192, 1)',
            'rgba(153, 102, 255, 1)'
          ],
          borderWidth: 1
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            position: 'bottom'
          }
        }
      }
    });
  }

  initFeeTypeChart(): void {
    if (!this.feeTypeChartRef?.nativeElement || !this.dashboardData) {
      console.warn('Fee type chart element not available');
      return;
    }

    const ctx = this.feeTypeChartRef.nativeElement.getContext('2d');
    if (!ctx) {
      console.warn('Could not get 2D context for fee type chart');
      return;
    }

    const feeTypes = this.dashboardData.feeTypeRevenue;
    if (!feeTypes || feeTypes.length === 0) {
      console.warn('No fee type data available');
      return;
    }

    this.feeTypeChart = new Chart(ctx, {
      type: 'pie',
      data: {
        labels: feeTypes.map(ft => ft.feeTypeName),
        datasets: [{
          data: feeTypes.map(ft => ft.revenue),
          backgroundColor: [
            'rgba(255, 99, 132, 0.6)',
            'rgba(54, 162, 235, 0.6)',
            'rgba(255, 206, 86, 0.6)',
            'rgba(75, 192, 192, 0.6)',
            'rgba(153, 102, 255, 0.6)',
            'rgba(255, 159, 64, 0.6)'
          ],
          borderColor: [
            'rgba(255, 99, 132, 1)',
            'rgba(54, 162, 235, 1)',
            'rgba(255, 206, 86, 1)',
            'rgba(75, 192, 192, 1)',
            'rgba(153, 102, 255, 1)',
            'rgba(255, 159, 64, 1)'
          ],
          borderWidth: 1
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            position: 'bottom'
          }
        }
      }
    });
  }

  destroyCharts(): void {
    if (this.monthlyRevenueChart) {
      this.monthlyRevenueChart.destroy();
    }
    if (this.paymentMethodChart) {
      this.paymentMethodChart.destroy();
    }
    if (this.feeTypeChart) {
      this.feeTypeChart.destroy();
    }
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
      minimumFractionDigits: 0
    }).format(value);
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }

  goBack(): void {
    this.location.back();
  }

  ngOnDestroy(): void {
    this.destroyCharts();
  }
}