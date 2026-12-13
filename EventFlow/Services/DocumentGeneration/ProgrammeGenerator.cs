using Common.Models;
using Presentation.Services.DocumentGeneration.Interface;
using Presentation.Services.PosterLayouts.Interfaces;
using Presentation.Services.ProgrammeLayouts;

namespace Presentation.Services.DocumentGeneration
{
    public class ProgrammeGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            var ProgrammeLayout = new ProgrammeLayout();

            return ProgrammeLayout.GenerateProgramme(eventItem);

        }
    }
}