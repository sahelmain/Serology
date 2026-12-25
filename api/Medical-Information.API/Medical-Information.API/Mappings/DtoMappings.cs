using Medical_Information.API.Models.Domain;
using Medical_Information.API.Models.DTO;

namespace Medical_Information.API.Mappings;

// Map only the fields used by the controllers. Do not recursively walk entity relationships.
internal static class DtoMappings
{
    public static AdminDTO ToDto(this Admin admin) => new()
    {
        Username = admin.Username,
        Firstname = admin.Firstname,
        Lastname = admin.Lastname,
        Email = admin.Email,
        Initials = admin.Initials,
        Students = admin.Students?.ToList() ?? [],
        Reports = admin.Reports?.ToList() ?? []
    };

    public static StudentDTO ToDto(this Student student) => new()
    {
        StudentID = student.StudentID,
        Username = student.Username,
        Email = student.Email,
        Firstname = student.Firstname,
        Lastname = student.Lastname,
        Initials = student.Initials,
        Reports = student.Reports?.ToList() ?? [],
        Admins = student.Admins?.ToList() ?? []
    };

    public static AdminQCLotDTO ToDto(this AdminQCLot lot) => new()
    {
        AdminQCLotID = lot.AdminQCLotID,
        QCName = lot.QCName,
        LotNumber = lot.LotNumber,
        OpenDate = lot.OpenDate,
        ClosedDate = lot.ClosedDate,
        ExpirationDate = lot.ExpirationDate,
        FileDate = lot.FileDate.GetValueOrDefault(),
        IsActive = lot.IsActive,
        Department = lot.Department,
        Qualitative = lot.Qualitative,
        Analytes = lot.Analytes?.Select(item => item.ToDto()).ToList() ?? [],
        Reports = lot.Reports?.Select(report => report.ToDto()).ToList() ?? []
    };

    public static StudentReportDTO ToDto(this StudentReport report) => new()
    {
        ReportID = report.ReportID,
        StudentID = report.StudentID,
        AdminQCLotID = report.AdminQCLotID,
        QCName = report.QCName,
        CreatedDate = report.CreatedDate,
        AnalyteInputs = report.AnalyteInputs?.ToList() ?? []
    };

    public static AnalyteDTO ToDto(this Analyte item) => new()
    {
        AnalyteID = item.AnalyteID,
        AnalyteName = item.AnalyteName,
        AnalyteAcronym = item.AnalyteAcronym,
        UnitOfMeasure = item.UnitOfMeasure,
        MinLevel = item.MinLevel,
        MaxLevel = item.MaxLevel,
        Mean = item.Mean,
        StdDevi = item.StdDevi,
        Type = item.Type,
        // Preserve the existing JSON null when the optional range is absent.
        ExpectedRange = item.ExpectedRange!,
        TiterMin = item.TiterMin,
        TiterMax = item.TiterMax,
        AdminQCLotID = item.AdminQCLotID
    };

    public static Analyte ToDomain(this AddAnalyteRequestDTO request) => new()
    {
        AnalyteName = request.AnalyteName,
        AnalyteAcronym = request.AnalyteAcronym,
        UnitOfMeasure = request.UnitOfMeasure,
        MinLevel = request.MinLevel,
        MaxLevel = request.MaxLevel,
        Mean = request.Mean,
        StdDevi = request.StdDevi,
        AdminQCLotID = request.AdminQCLotID
    };

    public static Analyte ToDomain(this AddAnalyteWithListDTO request) => new()
    {
        AnalyteName = request.AnalyteName,
        AnalyteAcronym = request.AnalyteAcronym,
        UnitOfMeasure = request.UnitOfMeasure,
        MinLevel = request.MinLevel,
        MaxLevel = request.MaxLevel,
        Mean = request.Mean,
        StdDevi = request.StdDevi,
        Type = request.Type,
        ExpectedRange = request.ExpectedRange,
        TiterMin = request.TiterMin,
        TiterMax = request.TiterMax
    };

    public static AnalyteInput ToDomain(this AnalyteInputDTO input) => new()
    {
        ReportID = input.ReportID,
        AnalyteName = input.AnalyteName,
        AnalyteValue = input.AnalyteValue,
        Comment = input.Comment,
        CreatedDate = input.CreatedDate
    };

    public static StudentReport ToDomain(this AddStudentReportDTO request) => new()
    {
        StudentID = request.StudentID,
        AdminQCLotID = request.AdminQCLotID,
        CreatedDate = request.CreatedDate.GetValueOrDefault(),
        QCName = request.QCName
    };

    public static AdminQCLot ToDomain(this UpdateAdminQCLotDTO request) => new()
    {
        OpenDate = request.OpenDate.GetValueOrDefault(),
        ClosedDate = request.ClosedDate,
        ExpirationDate = request.ExpirationDate.GetValueOrDefault(),
        FileDate = request.FileDate,
        Analytes = request.Analytes?.ToList() ?? []
    };
}
