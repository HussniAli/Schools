-- ========================================
-- LOOKUP TABLE INSERT STATEMENTS
-- ========================================
-- Table: Lookups
-- Database: SQL Server
-- Fields: Id (Identity), Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, CreatedBy, ModifiedAt, ModifiedBy, IsDeleted, DeletedAt, DeletedBy
-- Unique Constraint: Type + Code (IX_Lookups_Type_Code)
-- ========================================

-- ========================================
-- GENDER LOOKUPS
-- ========================================
IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Gender' AND Code = 'MALE')
BEGIN
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Gender', 'MALE', N'ذكر', 'Male', 1, 1, GETUTCDATE(), 0);
END

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Gender' AND Code = 'FEMALE')
BEGIN
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Gender', 'FEMALE', N'أنثى', 'Female', 2, 1, GETUTCDATE(), 0);
END

-- ========================================
-- NATIONALITY LOOKUPS (Common Arab Countries)
-- ========================================
IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'SYR')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'SYR', N'سوري', 'Syrian', 1, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'SAU')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'SAU', N'سعودي', 'Saudi', 2, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'UAE')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'UAE', N'إماراتي', 'Emirati', 3, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'KWT')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'KWT', N'كويتي', 'Kuwaiti', 4, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'QAT')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'QAT', N'قطري', 'Qatari', 5, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'BHR')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'BHR', N'بحريني', 'Bahraini', 6, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'OMN')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'OMN', N'عماني', 'Omani', 7, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'YEM')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'YEM', N'يمني', 'Yemeni', 8, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'IRQ')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'IRQ', N'عراقي', 'Iraqi', 9, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'JOR')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'JOR', N'أردني', 'Jordanian', 10, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'LBN')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'LBN', N'لبناني', 'Lebanese', 11, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'PSE')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'PSE', N'فلسطيني', 'Palestinian', 12, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'EGY')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'EGY', N'مصري', 'Egyptian', 13, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'SUD')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'SUD', N'سوداني', 'Sudanese', 14, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'LBY')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'LBY', N'ليبي', 'Libyan', 15, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'TUN')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'TUN', N'تونسي', 'Tunisian', 16, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'DZA')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'DZA', N'جزائري', 'Algerian', 17, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'MAR')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'MAR', N'مغربي', 'Moroccan', 18, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Nationality' AND Code = 'OTH')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Nationality', 'OTH', N'أخرى', 'Other', 99, 1, GETUTCDATE(), 0);

-- ========================================
-- RELIGION LOOKUPS
-- ========================================
IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Religion' AND Code = 'ISLAM')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Religion', 'ISLAM', N'إسلام', 'Islam', 1, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Religion' AND Code = 'CHRISTIANITY')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Religion', 'CHRISTIANITY', N'مسيحية', 'Christianity', 2, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Religion' AND Code = 'JUDAISM')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Religion', 'JUDAISM', N'يهودية', 'Judaism', 3, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'Religion' AND Code = 'OTHER')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('Religion', 'OTHER', N'أخرى', 'Other', 99, 1, GETUTCDATE(), 0);

-- ========================================
-- STUDENT RESIDENCE LOOKUPS
-- ========================================
IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'StudentResidence' AND Code = 'WITH_PARENTS')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('StudentResidence', 'WITH_PARENTS', N'مع الوالدين', 'With Parents', 1, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'StudentResidence' AND Code = 'WITH_GUARDIAN')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('StudentResidence', 'WITH_GUARDIAN', N'مع ولي الأمر', 'With Guardian', 2, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'StudentResidence' AND Code = 'BOARDING')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('StudentResidence', 'BOARDING', N'داخلي', 'Boarding', 3, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'StudentResidence' AND Code = 'INDEPENDENT')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('StudentResidence', 'INDEPENDENT', N'مستقل', 'Independent', 4, 1, GETUTCDATE(), 0);

IF NOT EXISTS (SELECT 1 FROM Lookups WHERE Type = 'StudentResidence' AND Code = 'RELATIVE')
    INSERT INTO Lookups (Type, Code, NameAr, NameEn, SortOrder, IsActive, CreatedAt, IsDeleted)
    VALUES ('StudentResidence', 'RELATIVE', N'مع أقارب', 'With Relatives', 5, 1, GETUTCDATE(), 0);

-- ========================================
-- NOTES:
-- ========================================
-- 1. Id is auto-increment (Identity), so it's not included in INSERT statements
-- 2. CreatedAt uses GETUTCDATE() for current UTC timestamp (datetime2)
-- 3. IsDeleted defaults to 0 (false) - bit type
-- 4. IsActive defaults to 1 (true) - bit type
-- 5. CreatedBy, ModifiedAt, ModifiedBy, DeletedAt, DeletedBy are NULL by default
-- 6. SortOrder determines display order (lower numbers appear first)
-- 7. Code must be unique within each Type (Unique Index: IX_Lookups_Type_Code)
-- 8. All INSERT statements use IF NOT EXISTS to prevent duplicate entries
-- 9. Table name: Lookups (plural)
-- 10. Database: SQL Server
-- ========================================
