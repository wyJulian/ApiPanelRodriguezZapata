using System.Globalization;
using Application.IServices;
using ApiPanelRodriguezZapata.Settings;
using Microsoft.Extensions.Options;

namespace ApiPanelRodriguezZapata.Services
{
    public class PdfStorage : IPdfStorage
    {
        private readonly PdfSetting _setting;
        private readonly ILogger<PdfStorage> _logger;

        public PdfStorage(IOptions<PdfSetting> setting, ILogger<PdfStorage> logger)
        {
            _setting = setting.Value;
            _logger = logger;
        }

        public async Task<string> SaveAsync(string folder, Stream content)
        {
            var month = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Bogota")).ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var relativePath = $"{folder}/{month}/{Guid.NewGuid():N}.pdf";
            var fullPath = Resolve(relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            try
            {
                await using var file = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await content.CopyToAsync(file);
            }
            catch
            {
                Delete(relativePath);
                throw;
            }

            return relativePath;
        }

        public Stream? Open(string relativePath)
        {
            var fullPath = Resolve(relativePath);
            return File.Exists(fullPath) ? new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read) : null;
        }

        public void Delete(string relativePath)
        {
            try
            {
                var fullPath = Resolve(relativePath);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning(ex, "The PDF {Path} could not be deleted.", relativePath);
            }
        }

        private string Resolve(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(_setting.RootPath))
            {
                throw new InvalidOperationException("Pdfs:RootPath is not configured.");
            }

            var root = Path.GetFullPath(_setting.RootPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            var fullPath = Path.GetFullPath(Path.Combine(root, relativePath));
            if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("The PDF path is outside the configured folder.");
            }

            return fullPath;
        }
    }
}
