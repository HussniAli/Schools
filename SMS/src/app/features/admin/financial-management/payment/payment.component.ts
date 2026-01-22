import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgbDatepickerModule, NgbDateStruct } from '@ng-bootstrap/ng-bootstrap';
import { StudentService } from '../../../../core/services/student.service';
import { AcademicYearService } from '../../../../core/services/academic-year.service';
import { FeePlanService } from '../../../../core/services/fee-plan.service';
import { PaymentService } from '../../../../core/services/payment.service';
import { ToastService } from '../../../../shared/services/toast.service';
import { StudentLookup } from '../../../../core/models/student.models';
import { FeePlanDetailsDto, FeePlanInstallmentDto, FeePlanStatus } from '../../../../core/models/fee-plan.models';
import { CreatePaymentDto, PaymentDto } from '../../../../core/models/payment.models';
import { NgSelectModule } from '@ng-select/ng-select';

interface AcademicYearOption {
  id: number;
  name: string;
}

interface InstallmentWithPayments extends FeePlanInstallmentDto {
  payments: PaymentDto[];
  paidAmount: number;
  remainingAmount: number;
}

@Component({
  selector: 'app-payment',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    TranslateModule,
    NgSelectModule,
    NgbDatepickerModule
  ],
  templateUrl: './payment.component.html',
  })
export class PaymentComponent implements OnInit {
  private fb = inject(FormBuilder);
  private studentService = inject(StudentService);
  private academicYearService = inject(AcademicYearService);
  private feePlanService = inject(FeePlanService);
  private paymentService = inject(PaymentService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  // Form
  searchForm!: FormGroup;
  paymentForm!: FormGroup;

  // State
  loading = signal(false);
  saving = signal(false);
  students = signal<StudentLookup[]>([]);
  academicYears = signal<AcademicYearOption[]>([]);
  feePlan = signal<FeePlanDetailsDto | null>(null);
  installmentsWithPayments = signal<InstallmentWithPayments[]>([]);
  selectedInstallment = signal<FeePlanInstallmentDto | null>(null);
  showPaymentModal = signal(false);

  // Computed values
  selectedStudent = computed(() => {
    if (!this.searchForm) return null;
    const studentId = this.searchForm.get('studentId')?.value;
    if (!studentId) return null;
    return this.students().find(s => s.id === studentId) || null;
  });

  selectedAcademicYear = computed(() => {
    if (!this.searchForm) return null;
    const academicYearId = this.searchForm.get('academicYearId')?.value;
    if (!academicYearId) return null;
    return this.academicYears().find(ay => ay.id === academicYearId) || null;
  });

  selectedInstallmentRemainingAmount = computed(() => {
    const installment = this.selectedInstallment();
    if (!installment) return 0;
    const installmentData = this.installmentsWithPayments().find(i => i.id === installment.id);
    return installmentData?.remainingAmount || 0;
  });

  ngOnInit(): void {
    this.initializeForms();
    this.loadInitialData();
  }

  private initializeForms(): void {
    this.searchForm = this.fb.group({
      studentId: [null, Validators.required],
      academicYearId: [null, Validators.required]
    });

    this.paymentForm = this.fb.group({
      amount: [null, [Validators.required, Validators.min(0.01)]],
      paymentDate: [null, Validators.required],
      paymentMethod: ['Cash'],
      referenceNumber: [''],
      notes: ['']
    });
  }

  private async loadInitialData(): Promise<void> {
    this.loading.set(true);
    try {
      const [students, academicYears] = await Promise.all([
        this.studentService.getLookup().toPromise().catch(() => []) || Promise.resolve([]),
        this.academicYearService.getLookup().toPromise().catch(() => []) || Promise.resolve([])
      ]);
      this.students.set(students || []);
      this.academicYears.set((academicYears || []).map(ay => ({ id: ay.id, name: ay.name })));
    } catch (error) {
      this.toastService.error(this.translateService.instant('payment.errors.loadData'));
    } finally {
      this.loading.set(false);
    }
  }

  async onSearch(): Promise<void> {
    if (this.searchForm.invalid) {
      this.searchForm.markAllAsTouched();
      return;
    }

    const studentId = this.searchForm.get('studentId')?.value;
    const academicYearId = this.searchForm.get('academicYearId')?.value;

    if (!studentId || !academicYearId) {
      return;
    }

    this.loading.set(true);
    try {
      const feePlan = await this.feePlanService.getByStudentAndAcademicYear(studentId, academicYearId).toPromise();
      
      if (!feePlan) {
        this.toastService.info(this.translateService.instant('payment.errors.noFeePlan'), 'Warning');
        this.feePlan.set(null);
        this.installmentsWithPayments.set([]);
        return;
      }

      this.feePlan.set(feePlan);
      await this.loadInstallmentsWithPayments(feePlan.installments);
    } catch (error) {
      this.toastService.error(this.translateService.instant('payment.errors.loadFeePlan'));
    } finally {
      this.loading.set(false);
    }
  }

  private async loadInstallmentsWithPayments(installments: FeePlanInstallmentDto[]): Promise<void> {
    const installmentsWithPayments: InstallmentWithPayments[] = [];

    for (const installment of installments) {
      try {
        const payments = await this.paymentService.getByInstallmentId(installment.id).toPromise() || [];
        const paidAmount = payments.reduce((sum, p) => sum + p.amount, 0);
        const remainingAmount = Math.max(0, installment.amount - paidAmount);

        installmentsWithPayments.push({
          ...installment,
          payments,
          paidAmount,
          remainingAmount
        });
      } catch (error) {
        installmentsWithPayments.push({
          ...installment,
          payments: [],
          paidAmount: 0,
          remainingAmount: installment.amount
        });
      }
    }

    this.installmentsWithPayments.set(installmentsWithPayments);
  }

  openPaymentModal(installment: FeePlanInstallmentDto): void {
    this.selectedInstallment.set(installment);
    const today = new Date();
    const ngbDate: NgbDateStruct = {
      year: today.getFullYear(),
      month: today.getMonth() + 1,
      day: today.getDate()
    };
    
    const installmentData = this.installmentsWithPayments().find(i => i.id === installment.id);
    const maxAmount = installmentData?.remainingAmount || installment.amount;

    this.paymentForm.patchValue({
      amount: maxAmount,
      paymentDate: ngbDate,
      paymentMethod: 'Cash',
      referenceNumber: '',
      notes: ''
    });

    this.paymentForm.get('amount')?.setValidators([
      Validators.required,
      Validators.min(0.01),
      Validators.max(maxAmount)
    ]);
    this.paymentForm.get('amount')?.updateValueAndValidity();

    this.showPaymentModal.set(true);
  }

  closePaymentModal(): void {
    this.showPaymentModal.set(false);
    this.selectedInstallment.set(null);
    this.paymentForm.reset();
  }

  async onSubmitPayment(): Promise<void> {
    if (this.paymentForm.invalid || !this.selectedInstallment()) {
      this.paymentForm.markAllAsTouched();
      return;
    }

    const installment = this.selectedInstallment()!;
    const formValue = this.paymentForm.value;
    const paymentDate = new Date(formValue.paymentDate.year, formValue.paymentDate.month - 1, formValue.paymentDate.day);

    const createPaymentDto: CreatePaymentDto = {
      feePlanInstallmentId: installment.id,
      amount: formValue.amount,
      paymentDate: paymentDate.toISOString(),
      paymentMethod: formValue.paymentMethod || undefined,
      referenceNumber: formValue.referenceNumber || undefined,
      notes: formValue.notes || undefined
    };

    this.saving.set(true);
    try {
      await this.paymentService.create(createPaymentDto).toPromise();
      this.toastService.success(this.translateService.instant('payment.success.created'));
      this.closePaymentModal();
      
      // Reload installments with payments
      const feePlan = this.feePlan();
      if (feePlan) {
        await this.loadInstallmentsWithPayments(feePlan.installments);
      }
    } catch (error: any) {
      const errorMessage = error?.error?.message || this.translateService.instant('payment.errors.createFailed');
      this.toastService.error(errorMessage);
    } finally {
      this.saving.set(false);
    }
  }

  getStatusClass(status: FeePlanStatus): string {
    switch (status) {
      case FeePlanStatus.PAID:
        return 'badge-success';
      case FeePlanStatus.OVERDUE:
        return 'badge-danger';
      case FeePlanStatus.PENDING:
      default:
        return 'badge-warning';
    }
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
      minimumFractionDigits: 2
    }).format(amount);
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString();
  }

  showPayments(installment: InstallmentWithPayments): void {
    // TODO: Implement payment history view/modal
    const payments = installment.payments;
    if (payments.length === 0) {
      this.toastService.info(this.translateService.instant('payment.noPayments'));
      return;
    }
    // For now, just show a message
    const totalPaid = payments.reduce((sum, p) => sum + p.amount, 0);
    const message = `${payments.length} ${this.translateService.instant('payment.paymentsCount')} - Total: ${this.formatCurrency(totalPaid)}`;
    this.toastService.info(message);
  }

  async downloadPaymentPdf(paymentId: number): Promise<void> {
    try {
      // Get current language from translate service
      const currentLang = this.translateService.currentLang || this.translateService.defaultLang || 'en';
      const langCode = currentLang.startsWith('ar') ? 'ar' : 'en';
      
      this.paymentService.downloadPdf(paymentId, langCode).subscribe({
        next: (blob: Blob) => {
          // Create a download link
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          
          // Get payment details for filename
          const payment = this.getAllPayments().find(p => p.id === paymentId);
          const fileName = payment 
            ? `Payment_Receipt_${payment.referenceNumber || payment.id}_${new Date().toISOString().split('T')[0]}.pdf`
            : `Payment_Receipt_${paymentId}_${new Date().toISOString().split('T')[0]}.pdf`;
          
          link.download = fileName;
          document.body.appendChild(link);
          link.click();
          document.body.removeChild(link);
          window.URL.revokeObjectURL(url);
          
          this.toastService.success(this.translateService.instant('payment.success.pdfDownloaded'));
        },
        error: (error) => {
          const errorMessage = error?.error?.message || this.translateService.instant('payment.errors.downloadFailed');
          this.toastService.error(errorMessage);
        }
      });
    } catch (error: any) {
      this.toastService.error(this.translateService.instant('payment.errors.downloadFailed'));
    }
  }

  private getAllPayments(): PaymentDto[] {
    return this.installmentsWithPayments()
      .flatMap(installment => installment.payments);
  }

  getPaymentTooltip(payment: PaymentDto): string {
    const receiptText = this.translateService.instant('payment.downloadReceipt');
    return `${receiptText} - ${this.formatCurrency(payment.amount)}`;
  }
}
