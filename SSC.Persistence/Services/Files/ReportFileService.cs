using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SSC.Application.Features.Laboratory.Reports.DTOs;
using SSC.Application.Interfaces.Files;
using SSC.Application.ResultPattern;
using SSC.Persistence.Options;

namespace SSC.Persistence.Services.Files
{
    public sealed class ReportFileService : IReportFileService
    {
        private readonly FileStorageSettings _settings;
        private readonly string _rootPath;

        public ReportFileService(
            IOptions<FileStorageSettings> options,
            IHostEnvironment environment)
        {
            _settings = options.Value;
            _rootPath = ResolveRootPath(environment.ContentRootPath, _settings.RootPath);
        }

        public async Task<Result<StoredReportFileDto>> StoreLabReportAsync(
            Stream content,
            string originalFileName,
            string contentType,
            long fileSize,
            CancellationToken cancellationToken = default)
        {
            if (fileSize <= 0)
            {
                return Result<StoredReportFileDto>.Fail("File is required.", statusCode: 400);
            }

            var maxBytes = _settings.MaxFileSizeMb <= 0
                ? 10L * 1024L * 1024L
                : _settings.MaxFileSizeMb * 1024L * 1024L;

            if (fileSize > maxBytes)
            {
                return Result<StoredReportFileDto>.Fail($"File exceeds the {_settings.MaxFileSizeMb} MB limit.", statusCode: 400);
            }

            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            var allowedExtensions = _settings.AllowedExtensions
                .Select(item => item.ToLowerInvariant())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(extension) || !allowedExtensions.Contains(extension))
            {
                return Result<StoredReportFileDto>.Fail("Unsupported report file type.", statusCode: 400);
            }

            if (!IsAllowedContentType(extension, contentType))
            {
                return Result<StoredReportFileDto>.Fail("Report file content type does not match the allowed upload types.", statusCode: 400);
            }

            var safeOriginalName = Path.GetFileName(originalFileName);
            var isPdf = extension == ".pdf";
            var storageFolder = Path.Combine(_rootPath, _settings.LabReportsPath, DateTimeOffset.UtcNow.ToString("yyyyMMdd"));
            Directory.CreateDirectory(storageFolder);

            var storedFileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = GetSafeFullPath(storageFolder, storedFileName);

            await using (var fileStream = File.Create(fullPath))
            {
                await content.CopyToAsync(fileStream, cancellationToken);
            }

            var relativePath = Path.GetRelativePath(_rootPath, fullPath).Replace('\\', '/');

            return Result<StoredReportFileDto>.Ok(new StoredReportFileDto
            {
                FileName = storedFileName,
                OriginalFileName = safeOriginalName,
                RelativePath = relativePath,
                ContentType = isPdf ? "application/pdf" : contentType,
                FileSize = fileSize,
                ConversionPending = !isPdf
            }, isPdf
                ? "Report PDF stored successfully."
                : "Report file stored. PDF conversion is pending provider/package approval.");
        }

        public async Task<Result<LabReportFileDto>> ReadLabReportAsync(
            string relativePath,
            string downloadFileName,
            string contentType,
            CancellationToken cancellationToken = default)
        {
            var fullPath = GetSafeFullPath(_rootPath, relativePath);
            if (!File.Exists(fullPath))
            {
                return Result<LabReportFileDto>.Fail("Report file was not found.", statusCode: 404);
            }

            var bytes = await File.ReadAllBytesAsync(fullPath, cancellationToken);
            return Result<LabReportFileDto>.Ok(new LabReportFileDto
            {
                Content = bytes,
                FileName = Path.GetFileName(downloadFileName),
                ContentType = contentType
            });
        }

        private static string ResolveRootPath(string contentRootPath, string configuredRoot)
        {
            var root = string.IsNullOrWhiteSpace(configuredRoot) ? "uploads" : configuredRoot;
            return Path.GetFullPath(Path.IsPathRooted(root)
                ? root
                : Path.Combine(contentRootPath, root));
        }

        private static string GetSafeFullPath(string rootPath, string relativeOrFileName)
        {
            var fullPath = Path.GetFullPath(Path.Combine(rootPath, relativeOrFileName));
            var root = Path.GetFullPath(rootPath);

            if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Invalid file path.");
            }

            return fullPath;
        }

        private static bool IsAllowedContentType(string extension, string contentType)
        {
            if (string.IsNullOrWhiteSpace(contentType) ||
                contentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return extension switch
            {
                ".pdf" => contentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase),
                ".jpg" or ".jpeg" => contentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase),
                ".png" => contentType.Equals("image/png", StringComparison.OrdinalIgnoreCase),
                _ => false
            };
        }
    }
}
