import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgbDatepickerModule, NgbDateStruct } from '@ng-bootstrap/ng-bootstrap';
import { merge, EMPTY } from 'rxjs';
import { StudentService } from '../../../../core/services/student.service';
import { AcademicYearService } from '../../../../core/services/academic-year.service';
import { FeeService } from '../../../../core/services/fee.service';
import { FeePlanService } from '../../../../core/services/fee-plan.service';
import { ToastService } from '../../../../shared/services/toast.service';
import { StudentLookup } from '../../../../core/models/student.models';
import { FeeLookupDto } from '../../../../core/models/fee.models';
import { CreateFeePlanDto, UpdateFeePlanDto, FeePlanDetailsDto, FeePlanStatus } from '../../../../core/models/fee-plan.models';
import { NgSelectModule } from '@ng-select/ng-select';

interface FeeRow {
  feeItemId: number | null;
  amount: number;
}

interface Installment {
  number: number;
  dueDate: Date;
  amount: number;
  status: 'PENDING' | 'PAID' | 'OVERDUE';
}

interface AcademicYearOption {
  id: number;
  name: string;
}

@Component({
  selector: 'app-student-fees-plan',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    TranslateModule,
    NgSelectModule,
    NgbDatepickerModule
  ],
  templateUrl: './student-fees-plan.component.html',
  })
export class StudentFeesPlanComponent implements OnInit {
  private fb = inject(FormBuilder);
  private studentService = inject(StudentService);
  private academicYearService = inject(AcademicYearService);
  private feeService = inject(FeeService);
  private feePlanService = inject(FeePlanService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  // Form
  feesPlanForm!: FormGroup;

  // State
  loading = signal(false);
  saving = signal(false);
  students = signal<StudentLookup[]>([]);
  feeItems = signal<FeeLookupDto[]>([]);
  academicYears = signal<AcademicYearOption[]>([]);
  installments = signal<Installment[]>([]);
  planStale = signal(false);
  existingFeePlanId = signal<number | null>(null);
  
  // Calculation signals - updated when form changes
  totalAmount = signal(0);
  discountAmount = signal(0);
  netAmount = signal(0);
  canGenerate = signal(false);
  
  // Computed values
  selectedStudent = computed(() => {
    if (!this.feesPlanForm) return null;
    const studentId = this.feesPlanForm.get('studentId')?.value;
    if (!studentId) return null;
    return this.students().find(s => s.id === studentId) || null;
  });

  private checkCanGenerate(): void {
    try {
      const form = this.feesPlanForm;
      if (!form) {
        this.canGenerate.set(false);
        return;
      }
      
      const studentId = form.get('studentId')?.value;
      const academicYearId = form.get('academicYearId')?.value;
      const installmentsCount = form.get('installmentsCount')?.value;
      const firstDueDate = form.get('firstDueDate')?.value;
      const feeRows = form.get('feeRows') as FormArray;
      
      // Check if student and academic year are selected
      if (!studentId || !academicYearId) {
        this.canGenerate.set(false);
        return;
      }
      
      // Check if fee rows exist and have valid data
      if (!feeRows || feeRows.length === 0) {
        this.canGenerate.set(false);
        return;
      }
      const hasValidFeeRows = feeRows.controls.some(control => {
        const feeItemId = control.get('feeItemId')?.value;
        const amount = parseFloat(control.get('amount')?.value || 0);
        return feeItemId && amount > 0;
      });
      if (!hasValidFeeRows) {
        this.canGenerate.set(false);
        return;
      }
      
      // Check installments count
      if (!installmentsCount || installmentsCount < 1 || installmentsCount > 24) {
        this.canGenerate.set(false);
        return;
      }
      
      // Check if firstDueDate is valid (either NgbDateStruct object or valid date string)
      let isValidDate = false;
      if (firstDueDate) {
        if (typeof firstDueDate === 'object' && firstDueDate !== null && 
            typeof firstDueDate.year === 'number' && 
            typeof firstDueDate.month === 'number' && 
            typeof firstDueDate.day === 'number' &&
            firstDueDate.year > 0 &&
            firstDueDate.month >= 1 && firstDueDate.month <= 12 &&
            firstDueDate.day >= 1 && firstDueDate.day <= 31) {
          // Valid NgbDateStruct
          isValidDate = true;
        } else if (typeof firstDueDate === 'string' && firstDueDate.trim() !== '') {
          // Valid date string (e.g., "2026-01-01")
          const dateRegex = /^\d{4}-\d{2}-\d{2}$/;
          isValidDate = dateRegex.test(firstDueDate);
        }
      }
      if (!isValidDate) {
        this.canGenerate.set(false);
        return;
      }
      
      // Check amounts
      const netAmount = this.netAmount();
      const totalAmount = this.totalAmount();
      const discountAmount = this.discountAmount();
      
      if (netAmount <= 0) {
        this.canGenerate.set(false);
        return;
      }
      if (discountAmount > totalAmount) {
        this.canGenerate.set(false);
        return;
      }
      
      // All conditions met
      this.canGenerate.set(true);
    } catch (error) {
      console.error('Error in checkCanGenerate:', error);
      this.canGenerate.set(false);
    }
  }

  // Debug method to check why Generate button is disabled
  getGenerateButtonDebugInfo(): any {
    if (!this.feesPlanForm) return { error: 'Form not initialized' };
    
    const studentId = this.feesPlanForm.get('studentId')?.value;
    const academicYearId = this.feesPlanForm.get('academicYearId')?.value;
    const installmentsCount = this.feesPlanForm.get('installmentsCount')?.value;
    const firstDueDate = this.feesPlanForm.get('firstDueDate')?.value;
    const feeRows = this.feesPlanForm.get('feeRows') as FormArray;
    
    const hasValidFeeRows = feeRows && feeRows.length > 0 && feeRows.controls.some(control => {
      const feeItemId = control.get('feeItemId')?.value;
      const amount = parseFloat(control.get('amount')?.value || 0);
      return feeItemId && amount > 0;
    });
    
    let isValidDate = false;
    let dateType: string = typeof firstDueDate;
    if (firstDueDate) {
      if (typeof firstDueDate === 'object' && firstDueDate.year && firstDueDate.month && firstDueDate.day) {
        isValidDate = true;
        dateType = 'NgbDateStruct';
      } else if (typeof firstDueDate === 'string' && firstDueDate.trim() !== '') {
        const dateRegex = /^\d{4}-\d{2}-\d{2}$/;
        isValidDate = dateRegex.test(firstDueDate);
        dateType = 'string';
      }
    }
    
    return {
      studentId: !!studentId,
      academicYearId: !!academicYearId,
      netAmount: this.netAmount(),
      netAmountValid: this.netAmount() > 0,
      hasValidFeeRows,
      feeRowsLength: feeRows?.length || 0,
      installmentsCount,
      installmentsCountValid: installmentsCount >= 1 && installmentsCount <= 24,
      firstDueDate,
      dateType,
      isValidDate,
      discountAmount: this.discountAmount(),
      totalAmount: this.totalAmount(),
      discountValid: this.discountAmount() <= this.totalAmount(),
      canGenerate: this.canGenerate()
    };
  }

  // Helper method to manually trigger validation (useful for debugging)
  refreshCanGenerate(): void {
    this.checkCanGenerate();
  }

  ngOnInit(): void {
    this.initializeForm();
    this.loadFeeItems();
    this.loadAcademicYears();
    this.loadStudents();
  }

  private initializeForm(): void {
    this.feesPlanForm = this.fb.group({
      studentId: [null, Validators.required],
      academicYearId: [null, Validators.required],
      feeRows: this.fb.array([]),
      discountAmount: [0, [Validators.min(0)]],
      installmentsCount: [3, [Validators.required, Validators.min(1), Validators.max(24)]],
      firstDueDate: [null, Validators.required]
    });

    // Watch for academic year changes
    this.feesPlanForm.get('academicYearId')?.valueChanges.subscribe(() => {
      this.resetFeesAndInstallments();
      this.checkExistingFeePlan();
      this.checkCanGenerate();
    });

    // Watch for student changes
    this.feesPlanForm.get('studentId')?.valueChanges.subscribe(() => {
      this.checkExistingFeePlan();
      this.checkCanGenerate();
    });

    // Watch for fee amount or discount changes and update calculations
    const feeRowsChanges = this.feesPlanForm.get('feeRows')?.valueChanges || EMPTY;
    const discountChanges = this.feesPlanForm.get('discountAmount')?.valueChanges || EMPTY;
    const installmentsCountChanges = this.feesPlanForm.get('installmentsCount')?.valueChanges || EMPTY;
    const firstDueDateChanges = this.feesPlanForm.get('firstDueDate')?.valueChanges || EMPTY;
    
    merge(feeRowsChanges, discountChanges, installmentsCountChanges, firstDueDateChanges).subscribe(() => {
      this.updateCalculations();
      this.checkCanGenerate();
      if (this.installments().length > 0) {
        this.planStale.set(true);
      }
    });
    
    // Initial calculation and validation
    this.updateCalculations();
    this.checkCanGenerate();
  }

  private updateCalculations(): void {
    // Calculate total amount
    const feeRows = this.feesPlanForm.get('feeRows') as FormArray;
    let total = 0;
    if (feeRows && feeRows.controls) {
      total = feeRows.controls.reduce((sum, control) => {
        const amount = control.get('amount')?.value || 0;
        return sum + (parseFloat(String(amount)) || 0);
      }, 0);
    }
    this.totalAmount.set(total);
    
    // Calculate discount amount
    const discount = this.feesPlanForm.get('discountAmount')?.value || 0;
    this.discountAmount.set(parseFloat(String(discount)) || 0);
    
    // Calculate net amount
    const net = Math.max(0, this.totalAmount() - this.discountAmount());
    this.netAmount.set(net);
    
    // Update canGenerate state
    this.checkCanGenerate();
  }

  loadFeeItems(): void {
    this.loading.set(true);
    this.feeService.getLookup().subscribe({
      next: (fees) => {
        this.feeItems.set(fees);
        this.loading.set(false);
      },
      error: (err) => {
        this.toastService.error(this.translateService.instant('studentFeesPlan.errors.loadFees'));
        this.loading.set(false);
      }
    });
  }

  private loadAcademicYears(): void {
    this.loading.set(true);
    this.academicYearService.getLookup('', 100).subscribe({
      next: (years) => {
        // Handle both array of objects and array of { id, name }
        const yearsList = Array.isArray(years) ? years : [];
        this.academicYears.set(yearsList.map((y: any) => ({ id: y.id, name: y.name || y.nameAr || y.nameEn || String(y.id) })));
        this.loading.set(false);
      },
      error: (err) => {
        this.toastService.error(this.translateService.instant('studentFeesPlan.errors.loadAcademicYears'));
        this.loading.set(false);
      }
    });
  }

  private loadStudents(): void {
    this.studentService.getLookup().subscribe({
      next: (students) => {
        this.students.set(students);
      },
      error: () => {
        this.toastService.error(this.translateService.instant('studentFeesPlan.errors.loadStudents'));
      }
    });
  }

  // Compare function for ng-select to compare students by ID
  // Handles both object comparison and ID comparison (when using bindValue)
  compareStudent = (val1: StudentLookup | number | null, val2: StudentLookup | number | null): boolean => {
    if (val1 === null || val2 === null) return val1 === val2;
    
    // If both are numbers (IDs), compare directly
    if (typeof val1 === 'number' && typeof val2 === 'number') {
      return val1 === val2;
    }
    
    // If both are objects, compare by ID
    if (typeof val1 === 'object' && typeof val2 === 'object') {
      return val1.id === val2.id;
    }
    
    // If one is number and one is object, compare ID
    if (typeof val1 === 'number' && typeof val2 === 'object') {
      return val1 === val2.id;
    }
    if (typeof val1 === 'object' && typeof val2 === 'number') {
      return val1.id === val2;
    }
    
    return false;
  };

  onStudentChange(selectedValue: number | StudentLookup | null): void {
    if (this.feesPlanForm) {
      // Handle both cases: when bindValue returns ID (number) or full object
      const studentId = typeof selectedValue === 'object' && selectedValue !== null 
        ? selectedValue.id 
        : selectedValue;
      
      this.feesPlanForm.patchValue({ studentId: studentId || null });
      if (!studentId) {
        this.onClearStudent();
      } else {
        this.resetFeesAndInstallments();
      }
    }
  }

  onClearStudent(): void {
    this.feesPlanForm.patchValue({ studentId: null });
    this.resetFeesAndInstallments();
  }

  private resetFeesAndInstallments(): void {
    const feeRows = this.feesPlanForm.get('feeRows') as FormArray;
    while (feeRows.length > 0) {
      feeRows.removeAt(0);
    }
    this.feesPlanForm.patchValue({ discountAmount: 0 });
    this.installments.set([]);
    this.planStale.set(false);
    this.updateCalculations();
  }

  // Fee rows management
  get feeRowsFormArray(): FormArray {
    if (!this.feesPlanForm) return this.fb.array([]);
    return (this.feesPlanForm.get('feeRows') as FormArray) || this.fb.array([]);
  }

  addFeeRow(): void {
    const feeRows = this.feeRowsFormArray;
    const newRow = this.fb.group({
      feeItemId: [null, Validators.required],
      amount: [0, [Validators.required, Validators.min(0)]]
    });
    feeRows.push(newRow);
    
    // Subscribe to this row's value changes
    newRow.valueChanges.subscribe(() => {
      this.updateCalculations();
    });
    
    this.updateCalculations();
    this.checkCanGenerate();
  }

  removeFeeRow(index: number): void {
    this.feeRowsFormArray.removeAt(index);
    this.updateCalculations();
    this.checkCanGenerate();
  }

  setMonthlyInstallments(): void {
    if (!this.feesPlanForm) return;
    this.feesPlanForm.patchValue({ installmentsCount: 12 });
    // Optionally auto-generate if ready
    if (this.canGenerate()) {
      this.generateInstallments();
    }
  }

  getSelectedFeeItemIds(): number[] {
    const feeRows = this.feeRowsFormArray;
    if (!feeRows || !feeRows.controls) return [];
    return feeRows.controls
      .map(control => control.get('feeItemId')?.value)
      .filter(id => id !== null && id !== undefined);
  }

  isFeeItemDisabled(feeItemId: number): boolean {
    const selectedIds = this.getSelectedFeeItemIds();
    return selectedIds.includes(feeItemId);
  }

  getFeeDisplayName(fee: FeeLookupDto): string {
    const currentLang = this.translateService.currentLang || 'en';
    return currentLang === 'ar' ? fee.nameAr : fee.nameEn;
  }

  getAvailableFeeItems(): FeeLookupDto[] {
    const selectedIds = this.getSelectedFeeItemIds();
    return this.feeItems().filter(fee => !selectedIds.includes(fee.id));
  }

  // Calculations
  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'JOD'
    }).format(amount);
  }

  // Installments generation
  generateInstallments(): void {
    if (!this.canGenerate() || !this.feesPlanForm) {
      this.toastService.error(this.translateService.instant('studentFeesPlan.errors.cannotGenerate'));
      return;
    }

    const netAmount = this.netAmount();
    const installmentsCount = this.feesPlanForm.get('installmentsCount')?.value;
    const firstDueDateValue = this.feesPlanForm.get('firstDueDate')?.value;

    let firstDueDate: Date;
    
    // Handle both NgbDateStruct object and date string formats
    if (firstDueDateValue && typeof firstDueDateValue === 'object' && firstDueDateValue.year && firstDueDateValue.month && firstDueDateValue.day) {
      // NgbDateStruct format
      firstDueDate = new Date(
        firstDueDateValue.year,
        firstDueDateValue.month - 1,
        firstDueDateValue.day
      );
    } else if (typeof firstDueDateValue === 'string' && firstDueDateValue.trim() !== '') {
      // Date string format (e.g., "2026-01-01")
      firstDueDate = new Date(firstDueDateValue);
      if (isNaN(firstDueDate.getTime())) {
        this.toastService.error(this.translateService.instant('studentFeesPlan.errors.invalidDate'));
        return;
      }
    } else {
      this.toastService.error(this.translateService.instant('studentFeesPlan.errors.invalidDate'));
      return;
    }

    const installments: Installment[] = [];
    const baseAmount = Math.floor((netAmount / installmentsCount) * 100) / 100; // Round down to 2 decimals
    let remainder = netAmount - (baseAmount * installmentsCount);
    remainder = Math.round(remainder * 100) / 100; // Round remainder to 2 decimals

    for (let i = 0; i < installmentsCount; i++) {
      const dueDate = new Date(firstDueDate);
      dueDate.setMonth(dueDate.getMonth() + i);
      
      // Add remainder to last installment
      let amount = baseAmount;
      if (i === installmentsCount - 1) {
        amount += remainder;
      }

      installments.push({
        number: i + 1,
        dueDate: dueDate,
        amount: Math.round(amount * 100) / 100, // Ensure 2 decimal precision
        status: 'PENDING'
      });
    }

    this.installments.set(installments);
    this.planStale.set(false);
  }

  // Save fee plan to backend
  saveFeePlan(): void {
    if (!this.feesPlanForm || !this.feesPlanForm.valid) {
      this.toastService.error(this.translateService.instant('studentFeesPlan.errors.formInvalid'));
      this.feesPlanForm?.markAllAsTouched();
      return;
    }

    if (this.installments().length === 0) {
      this.toastService.error(this.translateService.instant('studentFeesPlan.errors.noInstallments'));
      return;
    }

    const formValue = this.feesPlanForm.value;
    const feeRows = this.feeRowsFormArray;
    
    if (feeRows.length === 0) {
      this.toastService.error(this.translateService.instant('studentFeesPlan.errors.noFeeItems'));
      return;
    }

    // Validate all fee rows have fee item selected
    const invalidRows = feeRows.controls.filter(control => !control.get('feeItemId')?.value);
    if (invalidRows.length > 0) {
      this.toastService.error(this.translateService.instant('studentFeesPlan.errors.incompleteFeeItems'));
      return;
    }

    const firstDueDateValue = formValue.firstDueDate;
    let firstDueDate: string;
    
    // Handle both NgbDateStruct object and date string formats
    if (firstDueDateValue && typeof firstDueDateValue === 'object' && firstDueDateValue.year && firstDueDateValue.month && firstDueDateValue.day) {
      // NgbDateStruct format - convert to ISO date string
      firstDueDate = new Date(
        firstDueDateValue.year,
        firstDueDateValue.month - 1,
        firstDueDateValue.day
      ).toISOString().split('T')[0];
    } else if (typeof firstDueDateValue === 'string' && firstDueDateValue.trim() !== '') {
      // Date string format (e.g., "2026-01-01") - validate and use as is
      const dateRegex = /^\d{4}-\d{2}-\d{2}$/;
      if (!dateRegex.test(firstDueDateValue)) {
        this.toastService.error(this.translateService.instant('studentFeesPlan.errors.invalidDate'));
        return;
      }
      firstDueDate = firstDueDateValue;
    } else {
      this.toastService.error(this.translateService.instant('studentFeesPlan.errors.invalidDate'));
      return;
    }

    // Build fee items array
    const feeItems = feeRows.controls.map(control => ({
      feeId: control.get('feeItemId')?.value,
      amount: parseFloat(control.get('amount')?.value || 0)
    }));

    const dto: CreateFeePlanDto = {
      studentId: formValue.studentId,
      academicYearId: formValue.academicYearId,
      feeItems: feeItems,
      discountAmount: parseFloat(formValue.discountAmount || 0),
      installmentsCount: formValue.installmentsCount,
      firstDueDate: firstDueDate
    };

    this.saving.set(true);

    // Check if plan exists, then update or create
    const existingPlanId = this.existingFeePlanId();
    if (existingPlanId) {
      const updateDto: UpdateFeePlanDto = {
        ...dto,
        id: existingPlanId
      };
      
      this.feePlanService.update(existingPlanId, updateDto).subscribe({
        next: (result) => {
          this.saving.set(false);
          this.toastService.success(this.translateService.instant('studentFeesPlan.success.updated'));
          this.existingFeePlanId.set(result.id);
          this.loadFeePlanData(result);
        },
        error: (error) => {
          this.saving.set(false);
          const errorMessage = error.error?.message || error.message || this.translateService.instant('studentFeesPlan.errors.saveFailed');
          this.toastService.error(errorMessage);
        }
      });
    } else {
      this.feePlanService.create(dto).subscribe({
        next: (result) => {
          this.saving.set(false);
          this.toastService.success(this.translateService.instant('studentFeesPlan.success.created'));
          this.existingFeePlanId.set(result.id);
          this.loadFeePlanData(result);
        },
        error: (error) => {
          this.saving.set(false);
          const errorMessage = error.error?.message || error.message || this.translateService.instant('studentFeesPlan.errors.saveFailed');
          this.toastService.error(errorMessage);
        }
      });
    }
  }

  // Load existing fee plan data into form
  private loadFeePlanData(plan: FeePlanDetailsDto): void {
    // Update form with plan data
    this.feesPlanForm.patchValue({
      studentId: plan.studentId,
      academicYearId: plan.academicYearId,
      discountAmount: plan.discountAmount,
      installmentsCount: plan.installmentsCount,
      firstDueDate: this.getDateStruct(new Date(plan.firstDueDate))
    });

    // Clear existing fee rows
    const feeRows = this.feeRowsFormArray;
    while (feeRows.length > 0) {
      feeRows.removeAt(0);
    }

    // Add fee plan items
    plan.feePlanItems.forEach(item => {
      const newRow = this.fb.group({
        feeItemId: [item.feeId, Validators.required],
        amount: [item.amount, [Validators.required, Validators.min(0)]]
      });
      feeRows.push(newRow);
    });

    // Update installments
    const installments: Installment[] = plan.installments.map(inst => ({
      number: inst.number,
      dueDate: new Date(inst.dueDate),
      amount: inst.amount,
      status: this.mapStatusFromEnum(inst.status)
    }));
    this.installments.set(installments);
    this.planStale.set(false);

    // Update calculations
    this.updateCalculations();
  }

  // Check for existing fee plan when student/year changes
  private checkExistingFeePlan(): void {
    const studentIdValue = this.feesPlanForm.get('studentId')?.value;
    const academicYearId = this.feesPlanForm.get('academicYearId')?.value;

    // Ensure studentId is a number (ng-select with bindValue should return number, but handle object case)
    const studentId = typeof studentIdValue === 'object' && studentIdValue !== null 
      ? studentIdValue.id 
      : studentIdValue;

    if (studentId && academicYearId) {
      this.feePlanService.getByStudentAndAcademicYear(Number(studentId), Number(academicYearId)).subscribe({
        next: (plan) => {
          if (plan) {
            this.existingFeePlanId.set(plan.id);
            this.loadFeePlanData(plan);
            this.toastService.info(this.translateService.instant('studentFeesPlan.info.existingPlanLoaded'));
          } else {
            this.existingFeePlanId.set(null);
          }
        },
        error: () => {
          // Ignore errors - plan might not exist
          this.existingFeePlanId.set(null);
        }
      });
    }
  }

  // Validation
  getDiscountErrorMessage(): string | null {
    const discountControl = this.feesPlanForm.get('discountAmount');
    if (discountControl && discountControl.touched) {
      if (this.discountAmount() > this.totalAmount()) {
        return this.translateService.instant('studentFeesPlan.validation.discountExceedsTotal');
      }
    }
    return null;
  }

  isFormSectionDisabled(): boolean {
    const studentId = this.feesPlanForm.get('studentId')?.value;
    const academicYearId = this.feesPlanForm.get('academicYearId')?.value;
    return !studentId || !academicYearId;
  }

  // Date helpers
  getDateStruct(date: Date): NgbDateStruct | null {
    if (!date) return null;
    return {
      year: date.getFullYear(),
      month: date.getMonth() + 1,
      day: date.getDate()
    };
  }

  formatDate(date: Date): string {
    return new Intl.DateTimeFormat('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    }).format(date);
  }

  getStatusBadgeClass(status: string): string {
    switch (status) {
      case 'PAID':
        return 'bg-success';
      case 'OVERDUE':
        return 'bg-danger';
      case 'PENDING':
      default:
        return 'bg-warning';
    }
  }

  // Map FeePlanStatus enum to string literal
  private mapStatusFromEnum(status: FeePlanStatus): 'PENDING' | 'PAID' | 'OVERDUE' {
    switch (status) {
      case FeePlanStatus.PENDING:
        return 'PENDING';
      case FeePlanStatus.PAID:
        return 'PAID';
      case FeePlanStatus.OVERDUE:
        return 'OVERDUE';
      default:
        return 'PENDING';
    }
  }
}
