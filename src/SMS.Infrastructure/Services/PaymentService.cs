using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SMS.Application.Common;
using SMS.Application.DTOs.Fees;
using SMS.Application.DTOs.Schools;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Domain.Enums;
using SMS.Infrastructure.Data;
using PdfUnit = QuestPDF.Infrastructure.Unit;
using System.Net.Http;
using System.Net.Http;

namespace SMS.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ISchoolInfoService _schoolInfoService;

    public PaymentService(ApplicationDbContext context, IMapper mapper, ISchoolInfoService schoolInfoService)
    {
        _context = context;
        _mapper = mapper;
        _schoolInfoService = schoolInfoService;
    }

    /// <summary>
    /// Helper method to load logo image bytes from URL or file path
    /// </summary>
    private async Task<byte[]?> LoadLogoImageAsync(string? logoUrl)
    {
        if (string.IsNullOrEmpty(logoUrl))
            return null;

        try
        {
            // Check if it's a relative path
            if (!Path.IsPathRooted(logoUrl) && !Uri.IsWellFormedUriString(logoUrl, UriKind.Absolute))
            {
                // Try to resolve relative path from wwwroot
                var wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", logoUrl.TrimStart('/', '\\'));
                if (System.IO.File.Exists(wwwrootPath))
                {
                    return await System.IO.File.ReadAllBytesAsync(wwwrootPath);
                }
            }

            // Check if it's an absolute file path
            if (System.IO.File.Exists(logoUrl))
            {
                return await System.IO.File.ReadAllBytesAsync(logoUrl);
            }

            // Try to load from URL
            if (Uri.IsWellFormedUriString(logoUrl, UriKind.Absolute))
            {
                using var httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromSeconds(10);
                return await httpClient.GetByteArrayAsync(logoUrl);
            }
        }
        catch (Exception ex)
        {
            // Log the error if logger is available
            Console.WriteLine($"Failed to load logo from {logoUrl}: {ex.Message}");
        }

        return null;
    }

    public async Task<PagedResult<PaymentListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Payments
            .Include(p => p.FeePlanInstallment)
                .ThenInclude(fpi => fpi.FeePlan)
                    .ThenInclude(fp => fp.Student)
                        .ThenInclude(s => s.User)
            .Include(p => p.FeePlanInstallment)
                .ThenInclude(fpi => fpi.FeePlan)
                    .ThenInclude(fp => fp.AcademicYear)
            .AsQueryable();

        // Search by student name, number, reference number
        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            var searchTerm = paginationParams.SearchTerm.ToLower();
            query = query.Where(p =>
                p.FeePlanInstallment.FeePlan.Student.StudentNumber.ToLower().Contains(searchTerm) ||
                p.FeePlanInstallment.FeePlan.Student.User.FullName.ToLower().Contains(searchTerm) ||
                (p.ReferenceNumber != null && p.ReferenceNumber.ToLower().Contains(searchTerm)));
        }

        // Sorting
        if (!string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            query = paginationParams.SortBy.ToLower() switch
            {
                "studentname" => paginationParams.SortDescending
                    ? query.OrderByDescending(p => p.FeePlanInstallment.FeePlan.Student.User.FullName)
                    : query.OrderBy(p => p.FeePlanInstallment.FeePlan.Student.User.FullName),
                "paymentdate" => paginationParams.SortDescending
                    ? query.OrderByDescending(p => p.PaymentDate)
                    : query.OrderBy(p => p.PaymentDate),
                "amount" => paginationParams.SortDescending
                    ? query.OrderByDescending(p => p.Amount)
                    : query.OrderBy(p => p.Amount),
                "createdat" => paginationParams.SortDescending
                    ? query.OrderByDescending(p => p.CreatedAt)
                    : query.OrderBy(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(p => p.CreatedAt);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<PaymentListDto>>(items);

        return new PagedResult<PaymentListDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<PaymentDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var payment = await _context.Payments
            .Include(p => p.FeePlanInstallment)
                .ThenInclude(fpi => fpi.FeePlan)
                    .ThenInclude(fp => fp.Student)
                        .ThenInclude(s => s.User)
            .Include(p => p.FeePlanInstallment)
                .ThenInclude(fpi => fpi.FeePlan)
                    .ThenInclude(fp => fp.AcademicYear)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (payment == null)
            return null;

        return _mapper.Map<PaymentDetailsDto>(payment);
    }

    public async Task<List<PaymentDto>> GetByInstallmentIdAsync(int installmentId, CancellationToken cancellationToken = default)
    {
        var payments = await _context.Payments
            .Include(p => p.FeePlanInstallment)
            .Where(p => p.FeePlanInstallmentId == installmentId)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<PaymentDto>>(payments);
    }

    public async Task<List<PaymentDto>> GetByStudentAndAcademicYearAsync(int studentId, int academicYearId, CancellationToken cancellationToken = default)
    {
        var payments = await _context.Payments
            .Include(p => p.FeePlanInstallment)
                .ThenInclude(fpi => fpi.FeePlan)
            .Where(p => p.FeePlanInstallment.FeePlan.StudentId == studentId &&
                       p.FeePlanInstallment.FeePlan.AcademicYearId == academicYearId)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<PaymentDto>>(payments);
    }

    public async Task<PaymentDetailsDto> CreateAsync(CreatePaymentDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        // Validate installment exists
        var installment = await _context.FeePlanInstallments
            .Include(fpi => fpi.FeePlan)
                .ThenInclude(fp => fp.Student)
                    .ThenInclude(s => s.User)
            .Include(fpi => fpi.FeePlan)
                .ThenInclude(fp => fp.AcademicYear)
            .FirstOrDefaultAsync(fpi => fpi.Id == dto.FeePlanInstallmentId, cancellationToken);

        if (installment == null)
            throw new InvalidOperationException("Fee plan installment not found");

        // Validate payment amount doesn't exceed installment amount
        var totalPaid = await _context.Payments
            .Where(p => p.FeePlanInstallmentId == dto.FeePlanInstallmentId)
            .SumAsync(p => p.Amount, cancellationToken);

        if (totalPaid + dto.Amount > installment.Amount)
            throw new InvalidOperationException($"Payment amount exceeds remaining balance. Remaining: {installment.Amount - totalPaid}");

        // Create payment
        var payment = new Payment
        {
            FeePlanInstallmentId = dto.FeePlanInstallmentId,
            Amount = dto.Amount,
            PaymentDate = dto.PaymentDate,
            PaymentMethod = dto.PaymentMethod,
            ReferenceNumber = dto.ReferenceNumber,
            Notes = dto.Notes,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync(cancellationToken);

        // Update installment status if fully paid
        var newTotalPaid = totalPaid + dto.Amount;
        if (newTotalPaid >= installment.Amount)
        {
            installment.Status = FeePlanStatus.PAID;
            await _context.SaveChangesAsync(cancellationToken);
        }
        else if (installment.DueDate < DateTime.UtcNow.Date && installment.Status == FeePlanStatus.PENDING)
        {
            installment.Status = FeePlanStatus.OVERDUE;
            await _context.SaveChangesAsync(cancellationToken);
        }

        return await GetByIdAsync(payment.Id, cancellationToken)
            ?? throw new InvalidOperationException("Failed to retrieve created payment");
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var payment = await _context.Payments
            .Include(p => p.FeePlanInstallment)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (payment == null)
            return false;

        payment.IsDeleted = true;
        payment.DeletedAt = DateTime.UtcNow;
        payment.DeletedBy = deletedBy;

        await _context.SaveChangesAsync(cancellationToken);

        // Recalculate installment status
        var installment = payment.FeePlanInstallment;
        var totalPaid = await _context.Payments
            .Where(p => p.FeePlanInstallmentId == installment.Id && !p.IsDeleted)
            .SumAsync(p => p.Amount, cancellationToken);

        if (totalPaid >= installment.Amount)
        {
            installment.Status = FeePlanStatus.PAID;
        }
        else if (installment.DueDate < DateTime.UtcNow.Date)
        {
            installment.Status = FeePlanStatus.OVERDUE;
        }
        else
        {
            installment.Status = FeePlanStatus.PENDING;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<byte[]> GeneratePaymentPdfAsync(int paymentId, string? language = null, CancellationToken cancellationToken = default)
    {
        var payment = await _context.Payments
            .Include(p => p.FeePlanInstallment)
                .ThenInclude(fpi => fpi.FeePlan)
                    .ThenInclude(fp => fp.Student)
                        .ThenInclude(s => s.User)
            .Include(p => p.FeePlanInstallment)
                .ThenInclude(fpi => fpi.FeePlan)
                    .ThenInclude(fp => fp.AcademicYear)
            .Include(p => p.FeePlanInstallment)
                .ThenInclude(fpi => fpi.FeePlan)
                    .ThenInclude(fp => fp.FeePlanItems)
                        .ThenInclude(fpi => fpi.Fee)
            .FirstOrDefaultAsync(p => p.Id == paymentId, cancellationToken);

        if (payment == null)
            throw new InvalidOperationException("Payment not found");

        var student = payment.FeePlanInstallment.FeePlan.Student;
        var academicYear = payment.FeePlanInstallment.FeePlan.AcademicYear;
        var installment = payment.FeePlanInstallment;
        var feePlan = payment.FeePlanInstallment.FeePlan;

        // Get school information
        var schoolInfo = await _schoolInfoService.GetSchoolInfoAsync();
        
        // Load logo image asynchronously before generating PDF
        var logoBytes = await LoadLogoImageAsync(schoolInfo?.LogoUrl);

        // Calculate remaining balance
        var totalPaid = await _context.Payments
            .Where(p => p.FeePlanInstallmentId == installment.Id && !p.IsDeleted)
            .SumAsync(p => p.Amount, cancellationToken);
        var remainingBalance = Math.Max(0, installment.Amount - totalPaid);

        // Determine language (default to English if not specified)
        var lang = string.IsNullOrWhiteSpace(language) ? "en" : language.ToLower();
        if (lang != "ar" && lang != "en") lang = "en"; // Default to English if invalid

        // Translation dictionary
        var translations = new Dictionary<string, Dictionary<string, string>>
        {
            ["en"] = new Dictionary<string, string>
            {
                ["PaymentReceipt"] = "PAYMENT RECEIPT",
                ["ReceiptNo"] = "Receipt No",
                ["Date"] = "Date",
                ["Time"] = "Time",
                ["StudentInformation"] = "STUDENT INFORMATION",
                ["StudentName"] = "Student Name",
                ["StudentNumber"] = "Student Number",
                ["AcademicYear"] = "Academic Year",
                ["InstallmentPaymentDetails"] = "INSTALLMENT & PAYMENT DETAILS",
                ["InstallmentNumber"] = "Installment Number",
                ["DueDate"] = "Due Date",
                ["PaymentMethod"] = "Payment Method",
                ["ReferenceNumber"] = "Reference Number",
                ["FeeItems"] = "FEE ITEMS",
                ["AmountSummary"] = "AMOUNT SUMMARY",
                ["InstallmentAmount"] = "Installment Amount",
                ["TotalPaid"] = "Total Paid",
                ["RemainingBalance"] = "Remaining Balance",
                ["Status"] = "Status",
                ["FullyPaid"] = "FULLY PAID",
                ["PaidAmount"] = "PAID AMOUNT",
                ["Notes"] = "NOTES",
                ["TaxNumber"] = "Tax Number",
                ["CommercialRegister"] = "Commercial Register",
                ["GeneratedOn"] = "Generated on",
                ["ComputerGenerated"] = "This is a computer-generated receipt. No signature required.",
                ["Of"] = "of",
                ["Cash"] = "Cash",
                ["BankTransfer"] = "Bank Transfer",
                ["CreditCard"] = "Credit Card",
                ["Online"] = "Online"
            },
            ["ar"] = new Dictionary<string, string>
            {
                ["PaymentReceipt"] = "إيصال الدفع",
                ["ReceiptNo"] = "رقم الإيصال",
                ["Date"] = "التاريخ",
                ["Time"] = "الوقت",
                ["StudentInformation"] = "معلومات الطالب",
                ["StudentName"] = "اسم الطالب",
                ["StudentNumber"] = "رقم الطالب",
                ["AcademicYear"] = "السنة الدراسية",
                ["InstallmentPaymentDetails"] = "تفاصيل القسط والدفع",
                ["InstallmentNumber"] = "رقم القسط",
                ["DueDate"] = "تاريخ الاستحقاق",
                ["PaymentMethod"] = "طريقة الدفع",
                ["ReferenceNumber"] = "رقم المرجع",
                ["FeeItems"] = "بنود الرسوم",
                ["AmountSummary"] = "ملخص المبلغ",
                ["InstallmentAmount"] = "مبلغ القسط",
                ["TotalPaid"] = "إجمالي المدفوع",
                ["RemainingBalance"] = "الرصيد المتبقي",
                ["Status"] = "الحالة",
                ["FullyPaid"] = "مدفوع بالكامل",
                ["PaidAmount"] = "المبلغ المدفوع",
                ["Notes"] = "ملاحظات",
                ["TaxNumber"] = "الرقم الضريبي",
                ["CommercialRegister"] = "السجل التجاري",
                ["GeneratedOn"] = "تم الإنشاء في",
                ["ComputerGenerated"] = "هذا إيصال تم إنشاؤه آلياً. لا يتطلب توقيع.",
                ["Of"] = "من",
                ["Cash"] = "نقداً",
                ["BankTransfer"] = "تحويل بنكي",
                ["CreditCard"] = "بطاقة ائتمان",
                ["Online"] = "أونلاين"
            }
        };

        var t = translations[lang];
        var isRtl = lang == "ar"; // Right-to-left for Arabic

        // Generate PDF using QuestPDF
        QuestPDF.Settings.License = LicenseType.Community;

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.2f, PdfUnit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Arial)); // Better for Arabic

                // Header with School Information
                page.Header()
                    .PaddingBottom(5f)
                    .Column(column =>
                    {
                        // School Logo and Name Row
                        column.Item().Row(row =>
                        {
                            // For RTL, swap positions: School info first, then logo/title
                            if (isRtl)
                            {
                                // School Name and Details (on right side for RTL)
                                row.RelativeItem(3).Column(schoolCol =>
                                {
                                    schoolCol.Item().Text(schoolInfo?.SchoolName ?? "School Management System")
                                        .FontSize(14)
                                        .Bold()
                                        .FontColor(Colors.Blue.Darken3)
                                        .AlignRight();

                                if (schoolInfo != null)
                                {
                                    if (!string.IsNullOrEmpty(schoolInfo.ShortName))
                                    {
                                        schoolCol.Item().PaddingTop(1f).Text(schoolInfo.ShortName)
                                            .FontSize(9)
                                            .FontColor(Colors.Grey.Darken1)
                                            .AlignRight();
                                    }

                                    // School Address
                                    var addressParts = new List<string>();
                                    if (!string.IsNullOrEmpty(schoolInfo.City)) addressParts.Add(schoolInfo.City);
                                    if (!string.IsNullOrEmpty(schoolInfo.District)) addressParts.Add(schoolInfo.District);
                                    if (!string.IsNullOrEmpty(schoolInfo.StreetName)) addressParts.Add(schoolInfo.StreetName);

                                    if (addressParts.Any())
                                    {
                                        schoolCol.Item().PaddingTop(1f).Text(string.Join(", ", addressParts))
                                            .FontSize(7)
                                            .FontColor(Colors.Grey.Darken1)
                                            .AlignRight();
                                    }

                                    // Contact Information
                                    var contactInfo = new List<string>();
                                    if (!string.IsNullOrEmpty(schoolInfo.Phone)) contactInfo.Add($"Tel: {schoolInfo.Phone}");
                                    if (!string.IsNullOrEmpty(schoolInfo.Email)) contactInfo.Add($"Email: {schoolInfo.Email}");
                                    if (!string.IsNullOrEmpty(schoolInfo.Website)) contactInfo.Add($"Web: {schoolInfo.Website}");

                                    if (contactInfo.Any())
                                    {
                                        schoolCol.Item().PaddingTop(1f).Text(string.Join(" | ", contactInfo))
                                            .FontSize(6)
                                            .FontColor(Colors.Grey.Medium)
                                            .AlignRight();
                                    }

                                    // Date and Time
                                    schoolCol.Item().PaddingTop(2f).Column(dateCol =>
                                    {
                                        dateCol.Item().Text($"{t["Date"]}: {payment.PaymentDate:dd/MM/yyyy}")
                                            .FontSize(8)
                                            .AlignRight();
                                        dateCol.Item().Text($"{t["Time"]}: {payment.PaymentDate:HH:mm}")
                                            .FontSize(8)
                                            .AlignRight();
                                    });
                                }
                            });

                                // School Logo (for RTL)
                                row.RelativeItem(2).Column(logoCol =>
                                {
                                    if (logoBytes != null && logoBytes.Length > 0)
                                    {
                                        logoCol.Item().Height(40f).AlignCenter().Image(logoBytes);
                                    }
                                    else
                                    {
                                        logoCol.Item().Height(40f).AlignCenter().Text("Logo")
                                            .FontSize(8)
                                            .FontColor(Colors.Grey.Medium);
                                    }

                                    // Receipt Title
                                    logoCol.Item().PaddingTop(5f).Column(titleCol =>
                                    {
                                        titleCol.Item().Text(t["PaymentReceipt"])
                                            .FontSize(16)
                                            .Bold()
                                            .FontColor(Colors.Blue.Darken2)
                                            .AlignRight();

                                        titleCol.Item().PaddingTop(2f).Text($"{t["ReceiptNo"]}: {payment.ReferenceNumber ?? $"PAY-{payment.Id:D6}"}")
                                            .FontSize(9)
                                            .FontColor(Colors.Grey.Darken1)
                                            .AlignRight();
                                    });
                                });
                            }
                            else
                            {
                                // School Logo (LTR layout)
                                row.RelativeItem(2).Column(logoCol =>
                                {
                                    if (logoBytes != null && logoBytes.Length > 0)
                                    {
                                        logoCol.Item().Height(60f).AlignCenter().Image(logoBytes);
                                    }
                                    else
                                    {
                                        logoCol.Item().Height(60f).AlignCenter().Text("Logo")
                                            .FontSize(10)
                                            .FontColor(Colors.Grey.Medium);
                                    }

                                    // Receipt Title
                                    logoCol.Item().PaddingTop(10f).Column(titleCol =>
                                    {
                                        titleCol.Item().Text(t["PaymentReceipt"])
                                            .FontSize(22)
                                            .Bold()
                                            .FontColor(Colors.Blue.Darken2);

                                        titleCol.Item().PaddingTop(3f).Text($"{t["ReceiptNo"]}: {payment.ReferenceNumber ?? $"PAY-{payment.Id:D6}"}")
                                            .FontSize(11)
                                            .FontColor(Colors.Grey.Darken1);
                                    });
                                });

                                // School Name and Details (on right side for LTR)
                                row.RelativeItem(3).Column(schoolCol =>
                                {
                                    schoolCol.Item().Text(schoolInfo?.SchoolName ?? "School Management System")
                                        .FontSize(18)
                                        .Bold()
                                        .FontColor(Colors.Blue.Darken3)
                                        .AlignRight();

                                    if (schoolInfo != null)
                                    {
                                        if (!string.IsNullOrEmpty(schoolInfo.ShortName))
                                        {
                                            schoolCol.Item().PaddingTop(2f).Text(schoolInfo.ShortName)
                                                .FontSize(11)
                                                .FontColor(Colors.Grey.Darken1)
                                                .AlignRight();
                                        }

                                        // School Address
                                        var addressParts = new List<string>();
                                        if (!string.IsNullOrEmpty(schoolInfo.City)) addressParts.Add(schoolInfo.City);
                                        if (!string.IsNullOrEmpty(schoolInfo.District)) addressParts.Add(schoolInfo.District);
                                        if (!string.IsNullOrEmpty(schoolInfo.StreetName)) addressParts.Add(schoolInfo.StreetName);

                                        if (addressParts.Any())
                                        {
                                            schoolCol.Item().PaddingTop(3f).Text(string.Join(", ", addressParts))
                                                .FontSize(8)
                                                .FontColor(Colors.Grey.Darken1)
                                                .AlignRight();
                                        }

                                        // Contact Information
                                        var contactInfo = new List<string>();
                                        if (!string.IsNullOrEmpty(schoolInfo.Phone)) contactInfo.Add($"Tel: {schoolInfo.Phone}");
                                        if (!string.IsNullOrEmpty(schoolInfo.Email)) contactInfo.Add($"Email: {schoolInfo.Email}");
                                        if (!string.IsNullOrEmpty(schoolInfo.Website)) contactInfo.Add($"Web: {schoolInfo.Website}");

                                        if (contactInfo.Any())
                                        {
                                            schoolCol.Item().PaddingTop(2f).Text(string.Join(" | ", contactInfo))
                                                .FontSize(7)
                                                .FontColor(Colors.Grey.Medium)
                                                .AlignRight();
                                        }

                                        // Date and Time
                                        schoolCol.Item().PaddingTop(5f).Column(dateCol =>
                                        {
                                            dateCol.Item().Text($"{t["Date"]}: {payment.PaymentDate:dd/MM/yyyy}")
                                                .FontSize(10)
                                                .AlignRight();
                                            dateCol.Item().Text($"{t["Time"]}: {payment.PaymentDate:HH:mm}")
                                                .FontSize(10)
                                                .AlignRight();
                                        });
                                    }
                                });
                            }
                        });

                        // Divider Line
                        column.Item().PaddingTop(8f).LineHorizontal(1f).LineColor(Colors.Grey.Lighten1);
                    });

                page.Content()
                    .PaddingVertical(0.5f, PdfUnit.Centimetre)
                    .Column(column =>
                    {
                        // Student Information Section - with bordered box
                        column.Item().PaddingBottom(8f).Border(1f).BorderColor(Colors.Grey.Lighten2)
                            .Background(Colors.Grey.Lighten5).Padding(8f).Column(studentCol =>
                        {
                            var studentInfoText = studentCol.Item().PaddingBottom(5f).Text(t["StudentInformation"])
                                .FontSize(11)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);
                            if (isRtl) studentInfoText.AlignRight();

                            studentCol.Item().Row(row =>
                            {
                                if (isRtl)
                                {
                                    row.RelativeItem(2).Text(student.User.FullName)
                                        .FontSize(10)
                                        .Bold()
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["StudentName"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["StudentName"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignLeft();
                                    row.RelativeItem(2).Text(student.User.FullName)
                                        .FontSize(10)
                                        .Bold()
                                        .AlignLeft();
                                }
                            });

                            studentCol.Item().PaddingTop(5f).Row(row =>
                            {
                                if (isRtl)
                                {
                                    row.RelativeItem(2).Text(student.StudentNumber)
                                        .FontSize(10)
                                        .Bold()
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["StudentNumber"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["StudentNumber"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignLeft();
                                    row.RelativeItem(2).Text(student.StudentNumber)
                                        .FontSize(10)
                                        .Bold()
                                        .AlignLeft();
                                }
                            });

                            studentCol.Item().PaddingTop(5f).Row(row =>
                            {
                                if (isRtl)
                                {
                                    row.RelativeItem(2).Text(academicYear.Name)
                                        .FontSize(10)
                                        .Bold()
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["AcademicYear"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["AcademicYear"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignLeft();
                                    row.RelativeItem(2).Text(academicYear.Name)
                                        .FontSize(10)
                                        .Bold()
                                        .AlignLeft();
                                }
                            });
                        });

                        // Divider
                        column.Item().PaddingVertical(5f).LineHorizontal(1f).LineColor(Colors.Blue.Lighten3);

                        // Installment & Payment Details Section - with bordered box
                        column.Item().PaddingTop(3f).Border(1f).BorderColor(Colors.Grey.Lighten2)
                            .Background(Colors.Grey.Lighten5).Padding(8f).Column(detailsCol =>
                        {
                            var detailsText = detailsCol.Item().PaddingBottom(5f).Text(t["InstallmentPaymentDetails"])
                                .FontSize(11)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);
                            if (isRtl) detailsText.AlignRight();

                            detailsCol.Item().Row(row =>
                            {
                                if (isRtl)
                                {
                                    row.RelativeItem(2).Text($"#{installment.Number} {t["Of"]} {feePlan.InstallmentsCount}")
                                        .FontSize(10)
                                        .Bold()
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["InstallmentNumber"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["InstallmentNumber"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignLeft();
                                    row.RelativeItem(2).Text($"#{installment.Number} {t["Of"]} {feePlan.InstallmentsCount}")
                                        .FontSize(10)
                                        .Bold()
                                        .AlignLeft();
                                }
                            });

                            detailsCol.Item().PaddingTop(5f).Row(row =>
                            {
                                if (isRtl)
                                {
                                    row.RelativeItem(2).Text(installment.DueDate.ToString("dd/MM/yyyy"))
                                        .FontSize(10)
                                        .Bold()
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["DueDate"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["DueDate"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignLeft();
                                    row.RelativeItem(2).Text(installment.DueDate.ToString("dd/MM/yyyy"))
                                        .FontSize(10)
                                        .Bold()
                                        .AlignLeft();
                                }
                            });

                            detailsCol.Item().PaddingTop(5f).Row(row =>
                            {
                                var paymentMethodText = payment.PaymentMethod.ToString();
                                var translatedPaymentMethod = t.ContainsKey(paymentMethodText) ? t[paymentMethodText] : paymentMethodText;
                                
                                if (isRtl)
                                {
                                    row.RelativeItem(2).Text(translatedPaymentMethod)
                                        .FontSize(10)
                                        .Bold()
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["PaymentMethod"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["PaymentMethod"]}:")
                                        .FontSize(10)
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignLeft();
                                    row.RelativeItem(2).Text(translatedPaymentMethod)
                                        .FontSize(10)
                                        .Bold()
                                        .AlignLeft();
                                }
                            });

                            if (!string.IsNullOrEmpty(payment.ReferenceNumber))
                            {
                                detailsCol.Item().PaddingTop(5f).Row(row =>
                                {
                                    if (isRtl)
                                    {
                                        row.RelativeItem(2).Text(payment.ReferenceNumber)
                                            .FontSize(10)
                                            .Bold()
                                            .AlignRight();
                                        row.RelativeItem().Text($"{t["ReferenceNumber"]}:")
                                            .FontSize(10)
                                            .FontColor(Colors.Grey.Darken2)
                                            .AlignRight();
                                    }
                                    else
                                    {
                                        row.RelativeItem().Text($"{t["ReferenceNumber"]}:")
                                            .FontSize(10)
                                            .FontColor(Colors.Grey.Darken2)
                                            .AlignLeft();
                                        row.RelativeItem(2).Text(payment.ReferenceNumber)
                                            .FontSize(10)
                                            .Bold()
                                            .AlignLeft();
                                    }
                                });
                            }
                        });

                        // Divider
                        column.Item().PaddingVertical(5f).LineHorizontal(1f).LineColor(Colors.Blue.Lighten3);

                        // Fee Plan Items Section (if available) - Table style
                        if (feePlan.FeePlanItems.Any())
                        {
                            column.Item().PaddingTop(3f).Border(1f).BorderColor(Colors.Grey.Lighten2).Column(itemsCol =>
                            {
                                // Header row with background
                                itemsCol.Item().Background(Colors.Blue.Lighten4).Padding(5f).Text(t["FeeItems"])
                                    .FontSize(10)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken3);
                                
                                var headerAlign = itemsCol.Item().Background(Colors.Blue.Lighten4).Padding(5f).Text(t["FeeItems"])
                                    .FontSize(10)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken3);
                                if (isRtl) headerAlign.AlignRight();

                                // Fee items with alternating row colors
                                var itemIndex = 0;
                                foreach (var item in feePlan.FeePlanItems)
                                {
                                    var bgColor = itemIndex % 2 == 0 ? Colors.White : Colors.Grey.Lighten5;
                                    itemsCol.Item().Background(bgColor).Padding(5f).Row(row =>
                                    {
                                        var feeName = lang == "ar" && !string.IsNullOrEmpty(item.Fee.NameAr) 
                                            ? item.Fee.NameAr 
                                            : item.Fee.NameEn;
                                        if (isRtl)
                                        {
                                            row.RelativeItem().Text($"{item.Amount:C}")
                                                .FontSize(9)
                                                .Bold()
                                                .AlignRight();
                                            row.RelativeItem(3).Text($"{feeName} •")
                                                .FontSize(9)
                                                .AlignRight();
                                        }
                                        else
                                        {
                                            row.RelativeItem(3).Text($"• {feeName}")
                                                .FontSize(9)
                                                .AlignLeft();
                                            row.RelativeItem().Text($"{item.Amount:C}")
                                                .FontSize(9)
                                                .Bold()
                                                .AlignRight();
                                        }
                                    });
                                    itemIndex++;
                                }
                                
                                // Total row
                                itemsCol.Item().Background(Colors.Blue.Lighten4).Padding(5f).Row(row =>
                                {
                                    if (isRtl)
                                    {
                                        row.RelativeItem().Text($"{feePlan.TotalAmount:C}")
                                            .FontSize(10)
                                            .Bold()
                                            .FontColor(Colors.Blue.Darken3)
                                            .AlignRight();
                                        row.RelativeItem(3).Text("المجموع الكلي")
                                            .FontSize(10)
                                            .Bold()
                                            .FontColor(Colors.Blue.Darken3)
                                            .AlignRight();
                                    }
                                    else
                                    {
                                        row.RelativeItem(3).Text("Total")
                                            .FontSize(10)
                                            .Bold()
                                            .FontColor(Colors.Blue.Darken3)
                                            .AlignLeft();
                                        row.RelativeItem().Text($"{feePlan.TotalAmount:C}")
                                            .FontSize(10)
                                            .Bold()
                                            .FontColor(Colors.Blue.Darken3)
                                            .AlignRight();
                                    }
                                });
                            });

                            // Divider
                            column.Item().PaddingVertical(5f).LineHorizontal(1f).LineColor(Colors.Blue.Lighten3);
                        }

                        // Amount Summary Section - Highlighted box
                        column.Item().PaddingTop(3f).Border(1f).BorderColor(Colors.Blue.Darken1)
                            .Background(Colors.Blue.Lighten5).Padding(8f).Column(summaryCol =>
                        {
                            var summaryText = summaryCol.Item().PaddingBottom(5f).Text(t["AmountSummary"])
                                .FontSize(11)
                                .Bold()
                                .FontColor(Colors.Blue.Darken3);
                            if (isRtl) summaryText.AlignRight();

                            summaryCol.Item().PaddingTop(2f).Row(row =>
                            {
                                if (isRtl)
                                {
                                    row.RelativeItem().Text($"{installment.Amount:C}")
                                        .Bold()
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["InstallmentAmount"]}:")
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["InstallmentAmount"]}:")
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignLeft();
                                    row.RelativeItem().Text($"{installment.Amount:C}")
                                        .Bold()
                                        .AlignRight();
                                }
                            });

                            summaryCol.Item().PaddingTop(2f).Row(row =>
                            {
                                if (isRtl)
                                {
                                    row.RelativeItem().Text($"{totalPaid:C}")
                                        .Bold()
                                        .FontColor(Colors.Green.Darken2)
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["TotalPaid"]}:")
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["TotalPaid"]}:")
                                        .FontColor(Colors.Grey.Darken2)
                                        .AlignLeft();
                                    row.RelativeItem().Text($"{totalPaid:C}")
                                        .Bold()
                                        .FontColor(Colors.Green.Darken2)
                                        .AlignRight();
                                }
                            });

                            if (remainingBalance > 0)
                            {
                                summaryCol.Item().PaddingTop(2f).Row(row =>
                                {
                                    if (isRtl)
                                    {
                                        row.RelativeItem().Text($"{remainingBalance:C}")
                                            .Bold()
                                            .FontColor(Colors.Red.Darken2)
                                            .AlignRight();
                                        row.RelativeItem().Text($"{t["RemainingBalance"]}:")
                                            .FontColor(Colors.Grey.Darken2)
                                            .AlignRight();
                                    }
                                    else
                                    {
                                        row.RelativeItem().Text($"{t["RemainingBalance"]}:")
                                            .FontColor(Colors.Grey.Darken2)
                                            .AlignLeft();
                                        row.RelativeItem().Text($"{remainingBalance:C}")
                                            .Bold()
                                            .FontColor(Colors.Red.Darken2)
                                            .AlignRight();
                                    }
                                });
                            }
                            else
                            {
                                summaryCol.Item().PaddingTop(2f).Row(row =>
                                {
                                    if (isRtl)
                                    {
                                        row.RelativeItem().Text(t["FullyPaid"])
                                            .Bold()
                                            .FontColor(Colors.Green.Darken2)
                                            .AlignRight();
                                        row.RelativeItem().Text($"{t["Status"]}:")
                                            .FontColor(Colors.Grey.Darken2)
                                            .AlignRight();
                                    }
                                    else
                                    {
                                        row.RelativeItem().Text($"{t["Status"]}:")
                                            .FontColor(Colors.Grey.Darken2)
                                            .AlignLeft();
                                        row.RelativeItem().Text(t["FullyPaid"])
                                            .Bold()
                                            .FontColor(Colors.Green.Darken2)
                                            .AlignRight();
                                    }
                                });
                            }

                            // Paid Amount Highlight - Large and prominent
                            summaryCol.Item().PaddingTop(5f).Border(2f).BorderColor(Colors.Green.Darken2)
                                .Background(Colors.Green.Lighten5).Padding(8f).Row(row =>
                            {
                                if (isRtl)
                                {
                                    row.RelativeItem().Text($"{payment.Amount:C}")
                                        .FontSize(18)
                                        .Bold()
                                        .FontColor(Colors.Green.Darken3)
                                        .AlignRight();
                                    row.RelativeItem().Text($"{t["PaidAmount"]}:")
                                        .FontSize(12)
                                        .Bold()
                                        .FontColor(Colors.Green.Darken3)
                                        .AlignRight();
                                }
                                else
                                {
                                    row.RelativeItem().Text($"{t["PaidAmount"]}:")
                                        .FontSize(12)
                                        .Bold()
                                        .FontColor(Colors.Green.Darken3)
                                        .AlignLeft();
                                    row.RelativeItem().Text($"{payment.Amount:C}")
                                        .FontSize(18)
                                        .Bold()
                                        .FontColor(Colors.Green.Darken3)
                                        .AlignRight();
                                }
                            });
                        });

                        // Notes Section - with border
                        if (!string.IsNullOrWhiteSpace(payment.Notes))
                        {
                            column.Item().PaddingTop(8f).Border(1f).BorderColor(Colors.Grey.Lighten2)
                                .Background(Colors.Grey.Lighten5).Padding(8f).Column(notesCol =>
                            {
                                var notesTitleText = notesCol.Item().PaddingBottom(3f).Text(t["Notes"])
                                    .FontSize(10)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken2);
                                if (isRtl) notesTitleText.AlignRight();

                                var notesContentText = notesCol.Item().Text(payment.Notes)
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Darken3);
                                if (isRtl) notesContentText.AlignRight();
                            });
                        }
                        
                        // Reference Number Section
                        if (!string.IsNullOrEmpty(payment.ReferenceNumber))
                        {
                            column.Item().PaddingTop(5f).Row(row =>
                            {
                                var refText = row.RelativeItem().Text($"{t["ReferenceNumber"]}: {payment.ReferenceNumber}")
                                    .FontSize(7)
                                    .FontColor(Colors.Grey.Medium);
                                if (isRtl) refText.AlignRight();
                                else refText.AlignCenter();
                            });
                        }

                        // School Footer Information
                        if (schoolInfo != null)
                        {
                            column.Item().PaddingTop(15f).Column(footerCol =>
                            {
                                if (!string.IsNullOrEmpty(schoolInfo.TaxNumber))
                                {
                                    footerCol.Item().Text($"{t["TaxNumber"]}: {schoolInfo.TaxNumber}")
                                        .FontSize(7)
                                        .FontColor(Colors.Grey.Medium)
                                        .AlignCenter();
                                }

                                if (!string.IsNullOrEmpty(schoolInfo.CommercialRegisterNumber))
                                {
                                    footerCol.Item().PaddingTop(2f).Text($"{t["CommercialRegister"]}: {schoolInfo.CommercialRegisterNumber}")
                                        .FontSize(7)
                                        .FontColor(Colors.Grey.Medium)
                                        .AlignCenter();
                                }
                            });
                        }
                    });

                page.Footer()
                    .PaddingTop(5f)
                    .Column(column =>
                    {
                        column.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);
                        column.Item().PaddingTop(3f).AlignCenter().Text(t["ComputerGenerated"])
                            .FontSize(7)
                            .FontColor(Colors.Grey.Medium)
                            .Italic();
                    });
            });
        })
        .GeneratePdf();

        return pdfBytes;
    }
}
