
using SalesApis.Services.Interfaces;

namespace SalesApis.Services;

public class PaymentProofService(
    IConfiguration configuration)
    : IPaymentProofService
{
    private const long MaxFileSize =
        5 * 1024 * 1024;

    private readonly string _storagePath =
        Path.GetFullPath(
            configuration["Storage:PaymentProofPath"]
            ?? throw new InvalidOperationException(
                "Payment proof storage is not configured."));


    // ================= SAVE FILE =================

    public async Task<string> SaveAsync(IFormFile file)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (file.Length <= 0)
        {
            throw new ArgumentException(
                "Uploaded file is empty.");
        }

        if (file.Length > MaxFileSize)
        {
            throw new ArgumentException(
                "Maximum file size is 5 MB.");
        }

        var extension = Path.GetExtension(
            file.FileName).ToLowerInvariant();

        if (extension is not
            (".jpg" or ".jpeg" or ".png" or ".pdf"))
        {
            throw new ArgumentException(
                "Only JPG, PNG and PDF files are allowed.");
        }

        await ValidateSignatureAsync(file, extension);

        Directory.CreateDirectory(_storagePath);

        var fileName =
            $"{Guid.NewGuid():N}{extension}";

        var filePath = Path.Combine(
            _storagePath,
            fileName);

        try
        {
            await using var stream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None);

            await file.CopyToAsync(stream);

            return fileName;
        }
        catch
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            throw;
        }
    }


    // ================= DELETE FILE =================

    public Task DeleteAsync(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return Task.CompletedTask;

        if (fileName != Path.GetFileName(fileName))
        {
            throw new ArgumentException(
                "Invalid file name.");
        }

        var filePath = Path.Combine(
            _storagePath,
            fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }


    // ================= VALIDATE SIGNATURE =================

    private static async Task ValidateSignatureAsync(
        IFormFile file,
        string extension)
    {
        await using var stream =
            file.OpenReadStream();

        var header = new byte[8];

        int bytesRead = await stream.ReadAtLeastAsync(
            header,
            header.Length,
            throwOnEndOfStream: false);

        bool valid = extension switch
        {
            ".jpg" or ".jpeg" =>
                bytesRead >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF,

            ".png" =>
                bytesRead >= 8 &&
                header.SequenceEqual(
                    new byte[]
                    {
                        0x89, 0x50, 0x4E, 0x47,
                        0x0D, 0x0A, 0x1A, 0x0A
                    }),

            ".pdf" =>
                bytesRead >= 5 &&
                header.Take(5).SequenceEqual(
                    new byte[]
                    {
                        0x25, 0x50, 0x44,
                        0x46, 0x2D
                    }),

            _ => false
        };

        if (!valid)
        {
            throw new ArgumentException(
                "File content does not match its extension.");
        }
    }
}
