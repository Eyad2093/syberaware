namespace IBT.Application.Features.Admin.DTOs
{

    public record BatchImportDto(string CsvData);

    public record BatchImportResultDto(
        int TotalProcessed,
        int SuccessCount,
        int ErrorCount,
        List<string> CreatedUsers,
        List<string> Errors);
}