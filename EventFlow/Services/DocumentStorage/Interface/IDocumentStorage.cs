using System.Reflection.Metadata.Ecma335;

namespace Presentation.Services.DocumentStorage.Interface
{
    public interface IDocumentStorage
    {
        string SaveDocument(byte[] pdfBytes, string fileName);
    }
}
