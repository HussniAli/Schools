import { Component, OnInit, signal, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { ToastService } from '../../../../shared/services/toast.service';
import { ConfirmationService } from '../../../../shared/services/confirmation.service';
import { LanguageService } from '../../../../shared/services/language.service';
import { ExamQuestionService } from '../../../../core/services/exam-question.service';
import { ExamService } from '../../../../core/services/exam.service';
import {
  ExamQuestionsList,
  ExamQuestion,
  AvailableQuestion,
  AddExamQuestionsDto,
  ExamQuestionItem,
  UpdateExamQuestionDto
} from '../../../../core/models/exam-question.models';
import { QuestionType } from '../../../../core/models/question.models';

@Component({
  selector: 'app-exam-questions',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './exam-questions.component.html',
  })
export class ExamQuestionsComponent implements OnInit {
  private examQuestionService = inject(ExamQuestionService);
  private examService = inject(ExamService);
  private toastService = inject(ToastService);
  private confirmationService = inject(ConfirmationService);
  private translateService = inject(TranslateService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private sanitizer = inject(DomSanitizer);
  public languageService = inject(LanguageService);

  examId!: number;
  loading = signal(false);
  loadingAvailable = signal(false);
  examQuestions = signal<ExamQuestionsList | null>(null);
  availableQuestions = signal<AvailableQuestion[]>([]);
  
  // UI State
  showAddQuestionsModal = signal(false);
  selectedQuestions = signal<Set<number>>(new Set());
  editingQuestion = signal<ExamQuestion | null>(null);
  editingMark = signal<number>(0);
  editingOrder = signal<number>(0);
  editingRequired = signal<boolean>(true);

  // Computed
  totalMark = computed(() => this.examQuestions()?.totalMark ?? 0);
  questionsCount = computed(() => this.examQuestions()?.questionsCount ?? 0);

  QuestionType = QuestionType;

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.examId = +params['id'];
      if (this.examId) {
        this.loadExamQuestions();
      }
    });
  }

  loadExamQuestions(): void {
    this.loading.set(true);
    this.examQuestionService.getExamQuestions(this.examId).subscribe({
      next: (result) => {
        this.examQuestions.set(result);
        this.loading.set(false);
      },
      error: (error) => {
        this.toastService.error(this.translateService.instant('error.loadFailed'));
        this.loading.set(false);
      }
    });
  }

  openAddQuestionsModal(): void {
    this.showAddQuestionsModal.set(true);
    this.selectedQuestions.set(new Set());
    this.loadAvailableQuestions();
  }

  closeAddQuestionsModal(): void {
    this.showAddQuestionsModal.set(false);
    this.selectedQuestions.set(new Set());
  }

  loadAvailableQuestions(): void {
    this.loadingAvailable.set(true);
    this.examQuestionService.getAvailableQuestions(this.examId).subscribe({
      next: (questions) => {
        this.availableQuestions.set(questions);
        this.loadingAvailable.set(false);
      },
      error: (error) => {
        this.toastService.error(this.translateService.instant('error.loadFailed'));
        this.loadingAvailable.set(false);
      }
    });
  }

  toggleQuestionSelection(questionId: number): void {
    const selected = new Set(this.selectedQuestions());
    if (selected.has(questionId)) {
      selected.delete(questionId);
    } else {
      selected.add(questionId);
    }
    this.selectedQuestions.set(selected);
  }

  isQuestionSelected(questionId: number): boolean {
    return this.selectedQuestions().has(questionId);
  }

  addSelectedQuestions(): void {
    const selected = Array.from(this.selectedQuestions());
    if (selected.length === 0) {
      this.toastService.info(this.translateService.instant('examQuestions.selectQuestions'), 'Info');
      return;
    }

    const currentCount = this.questionsCount();
    const questions: ExamQuestionItem[] = selected.map((questionId, index) => {
      const question = this.availableQuestions().find(q => q.id === questionId);
      return {
        questionId: questionId,
        questionMark: question?.defaultMark ?? 1,
        questionOrder: currentCount + index + 1,
        isRequired: true
      };
    });

    const dto: AddExamQuestionsDto = {
      examId: this.examId,
      questions: questions
    };

    this.loading.set(true);
    this.examQuestionService.addQuestions(this.examId, dto).subscribe({
      next: (result) => {
        this.examQuestions.set(result);
        this.closeAddQuestionsModal();
        this.toastService.success(this.translateService.instant('examQuestions.addedSuccessfully'));
        this.loading.set(false);
      },
      error: (error) => {
        this.toastService.error(error.error?.message || this.translateService.instant('error.saveFailed'));
        this.loading.set(false);
      }
    });
  }

  startEditQuestion(question: ExamQuestion): void {
    this.editingQuestion.set(question);
    this.editingMark.set(question.questionMark);
    this.editingOrder.set(question.questionOrder);
    this.editingRequired.set(question.isRequired);
  }

  cancelEdit(): void {
    this.editingQuestion.set(null);
  }

  saveQuestionChanges(): void {
    const question = this.editingQuestion();
    if (!question) return;

    const dto: UpdateExamQuestionDto = {
      questionMark: this.editingMark(),
      questionOrder: this.editingOrder(),
      isRequired: this.editingRequired()
    };

    this.loading.set(true);
    this.examQuestionService.updateExamQuestion(this.examId, question.id, dto).subscribe({
      next: () => {
        this.loadExamQuestions();
        this.cancelEdit();
        this.toastService.success(this.translateService.instant('examQuestions.updatedSuccessfully'));
        this.loading.set(false);
      },
      error: (error) => {
        this.toastService.error(error.error?.message || this.translateService.instant('error.saveFailed'));
        this.loading.set(false);
      }
    });
  }

  async removeQuestion(question: ExamQuestion): Promise<void> {
    const confirmed = await this.confirmationService.confirm({
      text: this.translateService.instant('examQuestions.confirmRemove'),
      title: this.translateService.instant('common.confirm'),
      icon: 'warning',
      confirmButtonColor: '#d33'
    });

    if (confirmed) {
      this.loading.set(true);
      this.examQuestionService.removeQuestion(this.examId, question.id).subscribe({
        next: () => {
          this.loadExamQuestions();
          this.toastService.success(this.translateService.instant('examQuestions.removedSuccessfully'));
          this.loading.set(false);
        },
        error: (error) => {
          this.toastService.error(error.error?.message || this.translateService.instant('error.deleteFailed'));
          this.loading.set(false);
        }
      });
    }
  }

  goBack(): void {
    this.router.navigate(['/admin/exams']);
  }

  sanitizeHtml(html: string): SafeHtml {
    return this.sanitizer.bypassSecurityTrustHtml(html);
  }
}
