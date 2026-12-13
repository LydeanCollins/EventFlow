using Presentation.Services.DocumentGeneration;
using Presentation.Services.DocumentGeneration.Interface;

namespace Presentation.Services.DocumentGeneration.Factory
{
    public class EventDocumentFactory
    {
        public IDocumentGenerator CreateGenerator(string documentType) 
        { 
            switch (documentType.ToLower())
            {
                case "poster":
                    return new PosterGenerator();
                case "programme":
                    return new ProgrammeGenerator();
                default:
                    throw new ArgumentException($"Invalid document type: {documentType}");
            }
        }
    }
}
