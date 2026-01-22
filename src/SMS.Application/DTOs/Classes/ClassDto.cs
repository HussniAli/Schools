namespace SMS.Application.DTOs.Classes;

public class ClassDto
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public int GradeId { get; set; }
    public string GradeName { get; set; } = string.Empty;
    public int? RoomNumber { get; set; }
    public int MaxCapacity { get; set; }
    public int CurrentEnrollment { get; set; }
}

public class CreateClassDto
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public int GradeId { get; set; }
    public int? RoomNumber { get; set; }
    public int MaxCapacity { get; set; } = 30;
}

public class UpdateClassDto : CreateClassDto
{
    public int Id { get; set; }
}


