using Common.Models;

namespace Presentation.Services.PosterLayouts.Interfaces
{
    public interface IPosterLayoutStrategy
    {
        byte[] GeneratePoster(Event eventItem);
    }
}
