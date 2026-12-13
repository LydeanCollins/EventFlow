using Common.Models;
using Microsoft.AspNetCore.Mvc;
using Presentation.Services.DocumentGeneration.Factory;
using Presentation.Services.DocumentStorage.Interface;
using Presentation.Services.PosterLayouts;

namespace Presentation.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        private readonly IDocumentStorage _documentStorage;
        private readonly EventDocumentFactory _documentFactory;
        public DocumentGenerationService(IDocumentStorage documentStorage, EventDocumentFactory documentFactory)
        {
            _documentStorage = documentStorage;
            _documentFactory = documentFactory;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _documentStorage.SaveDocument(pdfBytes, fileName);
        }

        public byte[] GenerateDocument(Event eventItem, string documentType, [FromServices] DocumentGenerationService documentService, string? layout = null)
        {
            var generator = _documentFactory.CreateGenerator(documentType);
            if (documentType.ToLower() == "poster")
            {
                if (layout == "minimal")
                {
                    return generator.Generate(eventItem, new MinimalLayoutStrategy());
                }
                else if (layout == "professional")
                {
                    return generator.Generate(eventItem, new ProfessionalLayoutStrategy());
                }
                else if (layout == "conference")
                {
                    return generator.Generate(eventItem, new ConferenceLayoutStrategy());
                }
                else
                {
                    throw new ArgumentException($"Invalid layout type: {layout}. Valid options are 'minimal', 'professional', or 'conference'.");
                }
            }
            else if (documentType.ToLower() == "programme")
            {
                return generator.Generate(eventItem);
            }

            return generator.Generate(eventItem);   
        }
        
    }
}

