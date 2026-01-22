// Grade Models

export interface GradeLookupDto {
  id: number;
  nameEn: string;
  nameAr: string;
  name: string; // Localized name based on Accept-Language header
  level: number;
}
