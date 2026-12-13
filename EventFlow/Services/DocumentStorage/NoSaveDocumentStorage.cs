using Presentation.Services.DocumentStorage.Interface;
using System.Buffers.Text;
using System.Collections;

namespace Presentation.Services.DocumentStorage
{
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return Convert.ToBase64String(pdfBytes);
        }
    }
}
