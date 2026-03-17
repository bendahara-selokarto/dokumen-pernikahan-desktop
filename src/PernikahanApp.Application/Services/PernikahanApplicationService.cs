using PernikahanApp.Application.Abstractions;
using PernikahanApp.Domain.Entities;
using System.Globalization;

namespace PernikahanApp.Application.Services
{
    public sealed class PernikahanApplicationService
    {
        private readonly IPernikahanRepository repository;
        private readonly IWordTemplateService wordTemplateService;

        public PernikahanApplicationService(
            IPernikahanRepository repository,
            IWordTemplateService wordTemplateService)
        {
            this.repository = repository;
            this.wordTemplateService = wordTemplateService;
        }

        public void Save(Pernikahan data) => repository.Insert(data);

        public Pernikahan? GetLast() => repository.GetLast();

        public string GenerateSurat(
            string templatePath,
            Pernikahan data,
            string tempatNikah,
            string? outputFileName = null)
        {
            var values = new Dictionary<string, string>
            {
                { "{{NamaSuami}}", data.NamaSuami },
                { "{{NamaIstri}}", data.NamaIstri },
                { "{{TanggalNikah}}", data.TanggalNikah.ToString("dd MMMM yyyy", CultureInfo.GetCultureInfo("id-ID")) },
                { "{{Alamat}}", data.Alamat },
                { "{{TempatNikah}}", tempatNikah },
            };

            return wordTemplateService.GenerateFromTemplate(templatePath, values, outputFileName);
        }
    }
}
