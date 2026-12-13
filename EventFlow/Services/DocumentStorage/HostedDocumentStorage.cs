using Presentation.Services.DocumentStorage.Interface;

namespace Presentation.Services.DocumentStorage
{
    public class HostedDocumentStorage : IDocumentStorage
    {
        private readonly IWebHostEnvironment _environment;
        public HostedDocumentStorage(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            string directory = Path.Combine(_environment.WebRootPath, "documents");

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string filePath = Path.Combine(directory, fileName);

            File.WriteAllBytes(filePath, pdfBytes);

            return $"/documents/{fileName}";
        }
    }
}
