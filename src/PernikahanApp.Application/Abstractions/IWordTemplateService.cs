namespace PernikahanApp.Application.Abstractions
{
    public interface IWordTemplateService
    {
        string GenerateFromTemplate(
            string templatePath,
            IReadOnlyDictionary<string, string> values,
            string? outputFileName = null);
    }
}
