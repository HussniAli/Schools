import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-student-dashboard',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './student-dashboard.component.html',
  })
export class StudentDashboardComponent implements OnInit {
  studentName: string = 'الطالب'; // Default placeholder
  currentDate = new Date();

  // Student statistics
  stats = {
    gpa: 3.8,
    attendance: 95,
    assignments: {
      completed: 24,
      pending: 3
    },
    upcomingExams: 2
  };

  // Recent assignments
  recentAssignments = [
    {
      subject: 'الرياضيات',
      title: 'حل المعادلات التفاضلية',
      dueDate: new Date(2026, 0, 15),
      status: 'pending'
    },
    {
      subject: 'اللغة العربية',
      title: 'تحليل قصيدة المتنبي',
      dueDate: new Date(2026, 0, 18),
      status: 'pending'
    },
    {
      subject: 'العلوم',
      title: 'تقرير عن التفاعلات الكيميائية',
      dueDate: new Date(2026, 0, 12),
      status: 'submitted'
    }
  ];

  // Upcoming exams
  upcomingExams = [
    {
      subject: 'الفيزياء',
      date: new Date(2026, 0, 20),
      time: '10:00 ص',
      duration: '2 ساعة'
    },
    {
      subject: 'التاريخ',
      date: new Date(2026, 0, 25),
      time: '11:00 ص',
      duration: '1.5 ساعة'
    }
  ];

  // Recent grades
  recentGrades = [
    {
      subject: 'الرياضيات',
      assignment: 'اختبار الفصل الأول',
      grade: 95,
      maxGrade: 100,
      date: new Date(2026, 0, 10)
    },
    {
      subject: 'اللغة الإنجليزية',
      assignment: 'مقال بحثي',
      grade: 88,
      maxGrade: 100,
      date: new Date(2026, 0, 8)
    },
    {
      subject: 'الكيمياء',
      assignment: 'تجربة معملية',
      grade: 92,
      maxGrade: 100,
      date: new Date(2026, 0, 5)
    }
  ];

  constructor(private router: Router) {}

  ngOnInit(): void {
    // Load student data from service
    this.loadStudentData();
  }

  loadStudentData(): void {
    // TODO: Replace with actual service call
    // This would typically fetch data from an API
    const userData = localStorage.getItem('user');
    if (userData) {
      const user = JSON.parse(userData);
      this.studentName = user.name || 'الطالب';
    }
  }

  navigateToAssignments(): void {
    this.router.navigate(['/student/assignments']);
  }

  navigateToGrades(): void {
    this.router.navigate(['/student/grades']);
  }

  navigateToSchedule(): void {
    this.router.navigate(['/student/schedule']);
  }

  navigateToExams(): void {
    this.router.navigate(['/student/exams']);
  }

  getStatusBadgeClass(status: string): string {
    switch (status) {
      case 'submitted':
        return 'bg-success';
      case 'pending':
        return 'bg-warning';
      case 'overdue':
        return 'bg-danger';
      default:
        return 'bg-secondary';
    }
  }

  getGradeColor(grade: number, maxGrade: number): string {
    const percentage = (grade / maxGrade) * 100;
    if (percentage >= 90) return 'text-success';
    if (percentage >= 75) return 'text-info';
    if (percentage >= 60) return 'text-warning';
    return 'text-danger';
  }

  formatDate(date: Date): string {
    return new Intl.DateTimeFormat('ar-EG', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    }).format(date);
  }

  getDaysUntil(date: Date): number {
    const today = new Date();
    const diffTime = date.getTime() - today.getTime();
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
    return diffDays;
  }
}
