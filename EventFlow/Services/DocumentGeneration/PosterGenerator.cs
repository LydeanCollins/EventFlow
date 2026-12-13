using Common.Models;
using Presentation.Services.DocumentGeneration.Interface;
using Presentation.Services.PosterLayouts.Interfaces;

namespace Presentation.Services.DocumentGeneration
{
    public class PosterGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            if (layoutStrategy == null)
            {
                throw new ArgumentNullException(nameof(layoutStrategy));
            }

            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}
