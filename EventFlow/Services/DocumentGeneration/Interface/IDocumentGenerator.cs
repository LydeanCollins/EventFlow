using Common.Models;
using Presentation.Services.PosterLayouts.Interfaces;

namespace Presentation.Services.DocumentGeneration.Interface
{
    public interface IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null);

    }
}
