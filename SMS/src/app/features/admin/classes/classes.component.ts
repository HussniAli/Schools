import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { StructureTreeComponent } from '../adjust-system/modules/grades-and-sections/components/structure-tree/structure-tree.component';
import {
  StageTreeItemDto,
  GradeTreeItemDto,
  SectionTreeItemDto
} from '../../../core/models/academic-structure.models';
import { SchoolInfoService } from '../../../core/services/school-info.service';
import { AcademicYearService } from '../../../core/services/academic-year.service';
import { StudentService } from '../../../core/services/student.service';
import { AttendanceService } from '../../../core/services/attendance.service';
import { ScheduleService } from '../../../core/services/schedule.service';
import { AcademicYearDetailsDto, SemesterDto } from '../../../core/models/academic-year.models';
import { SchoolInfoDto } from '../../../core/models/school-info.models';
import { StudentListItem } from '../../../core/models/student.models';
import { DisplayScheduleDto } from '../../../core/models/schedule.models';
import { StudentAttendanceModalComponent } from './components/student-attendance-modal/student-attendance-modal.component';
import { LanguageService } from '../../../shared/services/language.service';

interface SectionInfo {
  gradeLevel: string;
  section: string;
  totalStudents: number;
  capacity: number;
  classTime: string;
  subjects: string[];
}

@Component({
  selector: 'app-classes',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    TranslateModule,
    StructureTreeComponent,
    StudentAttendanceModalComponent
  ],
  templateUrl: './classes.component.html',
  })
export class ClassesComponent implements OnInit {
  // State signals
  loading = signal(false);
  selectedStage = signal<StageTreeItemDto | null>(null);
  selectedGrade = signal<GradeTreeItemDto | null>(null);
  selectedSection = signal<SectionTreeItemDto | null>(null);
  
  // Active tab
  activeTab = signal<'studentList' | 'schedule' | 'subjects' | 'activities'>('studentList');
  
  // Section data
  sectionInfo = signal<SectionInfo | null>(null);
  students = signal<StudentListItem[]>([]);
  schedule = signal<DisplayScheduleDto | null>(null);

  // Filter signals
  selectedAcademicYearId = signal<number | null>(null);
  selectedSemesterId = signal<number | null>(null);
  academicYears = signal<Array<{ id: number; name: string }>>([]);
  semesters = signal<SemesterDto[]>([]);

  // Attendance modal
  attendanceModalVisible = signal(false);
  selectedStudentForAttendance = signal<StudentListItem | null>(null);

  // Services
  private schoolInfoService = inject(SchoolInfoService);
  private academicYearService = inject(AcademicYearService);
  private studentService = inject(StudentService);
  private attendanceService = inject(AttendanceService);
  private scheduleService = inject(ScheduleService);
  private languageService = inject(LanguageService);

  ngOnInit(): void {
    this.loadAcademicYears();
    this.loadSchoolInfoForDefaults();
  }

  onStageSelected(stage: StageTreeItemDto | null): void {
    this.selectedStage.set(stage);
    this.selectedGrade.set(null);
    this.selectedSection.set(null);
    this.clearSectionData();
  }

  onGradeSelected(grade: GradeTreeItemDto): void {
    this.selectedGrade.set(grade);
    this.selectedSection.set(null);
    this.clearSectionData();
  }

  onSectionSelected(section: SectionTreeItemDto): void {
    this.selectedSection.set(section);
    console.log('Selected Section:', section);  
    this.loadSectionData(section);
  }

  private loadSectionData(section: SectionTreeItemDto): void {
    // Load section information
    const gradeName = this.getLocalizedName(this.selectedGrade()?.nameAr, this.selectedGrade()?.nameEn, this.selectedGrade()?.name);
    const sectionName = this.getLocalizedName(section.nameAr, section.nameEn, section.name);
    
    // Mock section info - replace with actual API call if needed
    this.sectionInfo.set({
      gradeLevel: gradeName,
      section: sectionName,
      totalStudents: 0, // Will be updated when students are loaded
      capacity: 30, // This should come from API
      classTime: '8:00 AM - 12:30 PM',
      subjects: ['Math', 'Science', 'English']
    });

    // Load students if semester is selected
    if (this.selectedSemesterId() && section.id) {
      this.loadStudents();
      this.loadSchedule();
    } else {
      this.students.set([]);
      this.schedule.set(null);
    }
  }

  private clearSectionData(): void {
    this.sectionInfo.set(null);
    this.students.set([]);
    this.schedule.set(null);
  }

  setActiveTab(tab: 'studentList' | 'schedule' | 'subjects' | 'activities'): void {
    this.activeTab.set(tab);
  }

  getSectionTitle(): string {
    if (this.selectedSection() && this.selectedGrade()) {
      const sectionName = this.getLocalizedName(
        this.selectedSection()?.nameAr,
        this.selectedSection()?.nameEn,
        this.selectedSection()?.name
      );
      const gradeName = this.getLocalizedName(
        this.selectedGrade()?.nameAr,
        this.selectedGrade()?.nameEn,
        this.selectedGrade()?.name
      );

      return `${sectionName} - ${gradeName}`.trim();
    }
    return '';
  }

  // Academic Year and Semester Management
  private loadSchoolInfoForDefaults(): void {
    this.schoolInfoService.getSchoolInfo().subscribe({
      next: (schoolInfo: SchoolInfoDto) => {
        if (schoolInfo.currentAcademicYearId) {
          this.selectedAcademicYearId.set(schoolInfo.currentAcademicYearId);
          this.loadSemestersByAcademicYear(schoolInfo.currentAcademicYearId);
          
          if (schoolInfo.currentSemesterId) {
            // Wait a bit for semesters to load, then set semester
            setTimeout(() => {
              this.selectedSemesterId.set(schoolInfo.currentSemesterId || null);
              this.loadStudents();
            }, 100);
          }
        }
      },
      error: (error) => {
        console.error('Error loading school info:', error);
      }
    });
  }

  private loadAcademicYears(): void {
    this.academicYearService.getLookup('', 100).subscribe({
      next: (years) => {
        this.academicYears.set(years);
      },
      error: (error) => {
        console.error('Error loading academic years:', error);
      }
    });
  }

  onAcademicYearChange(event: Event): void {
    const target = event.target as HTMLSelectElement;
    const yearId = target.value ? parseInt(target.value, 10) : null;
    this.selectedAcademicYearId.set(yearId);
    this.selectedSemesterId.set(null);
    this.semesters.set([]);

    if (yearId) {
      this.loadSemestersByAcademicYear(yearId);
    } else {
      this.loadStudents();
    }
  }

  onSemesterChange(event: Event): void {
    const target = event.target as HTMLSelectElement;
    const semesterId = target.value ? parseInt(target.value, 10) : null;
    this.selectedSemesterId.set(semesterId);
    this.loadStudents();
    this.loadSchedule();
  }

  private loadSemestersByAcademicYear(academicYearId: number): void {
    this.academicYearService.getById(academicYearId).subscribe({
      next: (yearDetails: AcademicYearDetailsDto) => {
        this.semesters.set(yearDetails.semesters || []);
      },
      error: (error) => {
        console.error('Error loading semesters:', error);
        this.semesters.set([]);
      }
    });
  }

  private loadStudents(): void {
    const section = this.selectedSection();
    const semesterId = this.selectedSemesterId();

    if (!section || !section.id || !semesterId) {
      this.students.set([]);
      if (this.sectionInfo()) {
        this.sectionInfo.set({
          ...this.sectionInfo()!,
          totalStudents: 0
        });
      }
      return;
    }

    this.loading.set(true);
    this.studentService.getBySectionAndSemester(section.id, semesterId).subscribe({
      next: (students) => {
        this.students.set(students);
        // Update section info with student count
        if (this.sectionInfo()) {
          this.sectionInfo.set({
            ...this.sectionInfo()!,
            totalStudents: students.length
          });
        }
        // Load attendance statistics
        this.loadAttendanceStatistics(section.id, semesterId);
      },
      error: (error) => {
        console.error('Error loading students:', error);
        this.students.set([]);
        this.loading.set(false);
      }
    });
  }

  private loadAttendanceStatistics(sectionId: number, semesterId: number): void {
    this.attendanceService.getStudentAttendanceStatistics(sectionId, semesterId).subscribe({
      next: (stats) => {
        const updatedStudents = this.students().map(student => {
          const studentStats = stats.find(s => s.studentId === student.id);
          return {
            ...student,
            absentCount: studentStats?.absentCount ?? 0,
            lateCount: studentStats?.lateCount ?? 0
          };
        });
        this.students.set(updatedStudents);
        this.loading.set(false);
      },
      error: (error) => {
        console.error('Error loading attendance statistics:', error);
        this.loading.set(false);
      }
    });
  }

  getPhotoUrl(photoUrl?: string): string {
    if (photoUrl) {
      return photoUrl.startsWith('http') ? photoUrl : `https://localhost:44329${photoUrl}`;
    }
    return '/assets/images/default-avatar.svg';
  }

  openAttendanceModal(student: StudentListItem): void {
    this.selectedStudentForAttendance.set(student);
    this.attendanceModalVisible.set(true);
  }

  onAttendanceModalClose(): void {
    this.attendanceModalVisible.set(false);
    this.selectedStudentForAttendance.set(null);
  }

  onAttendanceSaved(): void {
    // Reload students to update statistics
    if (this.selectedSection() && this.selectedSemesterId()) {
      this.loadStudents();
    }
    this.onAttendanceModalClose();
  }

  private loadSchedule(): void {
    const section = this.selectedSection();
    const semesterId = this.selectedSemesterId();

    if (!section || !section.id || !semesterId) {
      this.schedule.set(null);
      return;
    }

    this.scheduleService.getScheduleBySectionAndSemester(section.id, semesterId).subscribe({
      next: (schedule) => {
        this.schedule.set(schedule);
      },
      error: (error) => {
        console.error('Error loading schedule:', error);
        this.schedule.set(null);
      }
    });
  }

  getSchedulePeriods(): number[] {
    if (!this.schedule() || this.schedule()!.scheduleDays.length === 0) {
      return [];
    }
    const maxPeriod = Math.max(...this.schedule()!.scheduleDays.flatMap(day => 
      day.timetable.map(t => t.periodNo)
    ));
    return Array.from({ length: maxPeriod }, (_, i) => i + 1);
  }

  getPeriodTime(periodNo: number): string {
    if (!this.schedule() || this.schedule()!.scheduleDays.length === 0) {
      return '';
    }
    const firstDay = this.schedule()!.scheduleDays[0];
    const period = firstDay.timetable.find(t => t.periodNo === periodNo);
    if (period) {
      return `${period.fromTime.substring(0, 5)} - ${period.toTime.substring(0, 5)}`;
    }
    return '';
  }

  getScheduleForPeriod(day: any, periodNo: number): any {
    return day.timetable.find((t: any) => t.periodNo === periodNo);
  }

  /**
   * Return a localized gender label for the current UI language
   */
  getStudentGender(student: StudentListItem): string {
    const lang = this.languageService.getCurrentLanguage();
    if (student.genderName) {
      return student.genderName;
    }
    if (lang === 'en') {
      return student.genderNameEn || student.genderNameAr || '-';
    }
    return student.genderNameAr || student.genderNameEn || '-';
  }

  /**
   * Helper to pick a localized display name
   */
  private getLocalizedName(nameAr?: string, nameEn?: string, localized?: string): string {
    const lang = this.languageService.getCurrentLanguage();
    if (localized) {
      return localized;
    }
    if (lang === 'en') {
      return nameEn || nameAr || '';
    }
    return nameAr || nameEn || '';
  }
}
