export interface SchoolInfoDto {
  id: number;
  
  // Basic Information
  schoolNumber: string;
  schoolName: string;
  shortName?: string;
  commercialRegisterNumber?: string;
  nationalCompanyNumber?: string;
  taxNumber?: string;
  companyNationality?: string;
  establishmentDate?: string;
  logoUrl?: string;

  // Address Information
  city?: string;
  district?: string;
  streetName?: string;
  phone?: string;
  fax?: string;
  website?: string;
  email?: string;

  // Responsible Person Information
  responsibleName?: string;
  responsiblePhone?: string;
  responsibleEmail?: string;
  branchNumber?: string;

  // Current Academic Period
  currentAcademicYearId?: number;
  currentSemesterId?: number;
}

export interface CreateSchoolInfoDto {
  // Basic Information
  schoolNumber: string;
  schoolName: string;
  shortName?: string;
  commercialRegisterNumber?: string;
  nationalCompanyNumber?: string;
  taxNumber?: string;
  companyNationality?: string;
  establishmentDate?: string;

  // Address Information
  city?: string;
  district?: string;
  streetName?: string;
  phone?: string;
  fax?: string;
  website?: string;
  email?: string;

  // Responsible Person Information
  responsibleName?: string;
  responsiblePhone?: string;
  responsibleEmail?: string;
  branchNumber?: string;

  // Current Academic Period
  currentAcademicYearId?: number;
  currentSemesterId?: number;
}
