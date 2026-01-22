import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-teacher-dashboard',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './teacher-dashboard.component.html',
  })
export class TeacherDashboardComponent implements OnInit {
  teacherName: string = 'المعلم'; // Default placeholder
  currentDate = new Date();

  // Teacher statistics
  stats = {
    totalClasses: 5,
    totalStudents: 142,
    pendingAssignments: 18,
    upcomingClasses: 3
  };

  // Today's schedule
  todaySchedule = [
    {
      time: '08:00 - 09:00',
      subject: 'الرياضيات',
      grade: 'الصف الثامن',
      section: 'أ',
      room: '201'
    },
    {
      time: '09:30 - 10:30',
      subject: 'الرياضيات',
      grade: 'الصف السابع',
      section: 'ب',
      room: '203'
    },
    {
      time: '11:00 - 12:00',
      subject: 'الجبر',
      grade: 'الصف التاسع',
      section: 'أ',
      room: '205'
    }
  ];

  // Recent assignments
  recentAssignments = [
    {
      title: 'حل المعادلات التربيعية',
      class: 'الصف الثامن - أ',
      dueDate: new Date(2026, 0, 15),
      submitted: 24,
      total: 30,
      status: 'active'
    },
    {
      title: 'تمارين الهندسة',
      class: 'الصف السابع - ب',
      dueDate: new Date(2026, 0, 18),
      submitted: 18,
      total: 28,
      status: 'active'
    },
    {
      title: 'اختبار الفصل الأول',
      class: 'الصف التاسع - أ',
      dueDate: new Date(2026, 0, 20),
      submitted: 0,
      total: 32,
      status: 'upcoming'
    }
  ];

  // Classes overview
  classes = [
    {
      name: 'الصف الثامن - أ',
      subject: 'الرياضيات',
      students: 30,
      attendance: 95,
      averageGrade: 85
    },
    {
      name: 'الصف السابع - ب',
      subject: 'الرياضيات',
      students: 28,
      attendance: 92,
      averageGrade: 82
    },
    {
      name: 'الصف التاسع - أ',
      subject: 'الجبر',
      students: 32,
      attendance: 97,
      averageGrade: 88
    }
  ];

  // Recent activity
  recentActivity = [
    {
      student: 'أحمد محمد',
      class: 'الصف الثامن - أ',
      action: 'تسليم الواجب',
      time: new Date(Date.now() - 2 * 60 * 60 * 1000), // 2 hours ago
      type: 'submission'
    },
    {
      student: 'فاطمة علي',
      class: 'الصف السابع - ب',
      action: 'تسجيل حضور',
      time: new Date(Date.now() - 5 * 60 * 60 * 1000), // 5 hours ago
      type: 'attendance'
    },
    {
      student: 'محمد حسن',
      class: 'الصف التاسع - أ',
      action: 'إضافة تعليق',
      time: new Date(Date.now() - 24 * 60 * 60 * 1000), // 1 day ago
      type: 'comment'
    }
  ];

  constructor(private router: Router) {}

  ngOnInit(): void {
    // Load teacher data from service
    this.loadTeacherData();
  }

  loadTeacherData(): void {
    // TODO: Replace with actual service call
    const userData = localStorage.getItem('user');
    if (userData) {
      const user = JSON.parse(userData);
      this.teacherName = user.fullName || 'المعلم';
    }
  }

  navigateToClasses(): void {
    this.router.navigate(['/teacher/classes']);
  }

  navigateToAttendance(): void {
    this.router.navigate(['/teacher/attendance']);
  }

  navigateToAssignments(): void {
    this.router.navigate(['/teacher/assignments']);
  }

  navigateToGrades(): void {
    this.router.navigate(['/teacher/grades']);
  }

  navigateToSchedule(): void {
    this.router.navigate(['/teacher/schedule']);
  }

  navigateToStudents(): void {
    this.router.navigate(['/teacher/students']);
  }

  getSubmissionPercentage(submitted: number, total: number): number {
    return total > 0 ? Math.round((submitted / total) * 100) : 0;
  }

  getSubmissionClass(percentage: number): string {
    if (percentage >= 80) return 'text-success';
    if (percentage >= 50) return 'text-warning';
    return 'text-danger';
  }

  getAttendanceClass(attendance: number): string {
    if (attendance >= 90) return 'text-success';
    if (attendance >= 75) return 'text-warning';
    return 'text-danger';
  }

  getGradeClass(grade: number): string {
    if (grade >= 85) return 'text-success';
    if (grade >= 70) return 'text-info';
    if (grade >= 60) return 'text-warning';
    return 'text-danger';
  }

  formatDate(date: Date): string {
    return new Intl.DateTimeFormat('ar-EG', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    }).format(date);
  }

  formatTime(date: Date): string {
    const now = new Date();
    const diffMs = now.getTime() - date.getTime();
    const diffHours = Math.floor(diffMs / (1000 * 60 * 60));
    const diffDays = Math.floor(diffHours / 24);

    if (diffHours < 1) {
      const diffMinutes = Math.floor(diffMs / (1000 * 60));
      return `منذ ${diffMinutes} دقيقة`;
    } else if (diffHours < 24) {
      return `منذ ${diffHours} ساعة`;
    } else if (diffDays === 1) {
      return 'منذ يوم';
    } else {
      return `منذ ${diffDays} يوم`;
    }
  }

  getDaysUntil(date: Date): number {
    const today = new Date();
    const diffTime = date.getTime() - today.getTime();
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
    return diffDays;
  }

  getActivityIcon(type: string): string {
    switch (type) {
      case 'submission':
        return 'bi-file-earmark-check';
      case 'attendance':
        return 'bi-calendar-check';
      case 'comment':
        return 'bi-chat-dots';
      default:
        return 'bi-info-circle';
    }
  }

  getActivityColor(type: string): string {
    switch (type) {
      case 'submission':
        return 'text-success';
      case 'attendance':
        return 'text-primary';
      case 'comment':
        return 'text-info';
      default:
        return 'text-secondary';
    }
  }
}
