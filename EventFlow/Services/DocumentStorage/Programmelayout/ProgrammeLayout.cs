using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Presentation.Services.ProgrammeLayouts
{
    public class ProgrammeLayout
    {
        public byte[] GenerateProgramme(Event eventItem)
        {
            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);

                    page.Header()
                        .Background("#131D2E")
                        .Padding(20)
                        .Column(header =>
                        {
                            header.Item()
                                .Text("EVENT PROGRAMME")
                                .FontSize(12)
                                .FontColor("#9EAFFF");

                            header.Item()
                                .Text(eventItem.Title)
                                .FontSize(32)
                                .Bold()
                                .FontColor(Colors.White);

                            header.Item()
                                .Text(eventItem.Category)
                                .FontSize(14)
                                .FontColor(Colors.White);
                        });

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Spacing(12);

                            column.Item()
                                .Text("Event information")
                                .FontSize(22).Bold();

                            column.Item()
                                .Text(eventItem.Description)
                                .FontSize(12);

                            column.Item()
                                .Text($"Date: {eventItem.Date:dd MMMM yyyy, HH:mm}");

                            column.Item()
                                .Text($"Venue: {eventItem.Venue}");

                            column.Item()
                                .Text($"Organised by: {eventItem.Organiser}");

                            column.Item()
                                .Text($"Admission: €{eventItem.TicketPrice:F2}");

                            column.Item().LineHorizontal(1);

                            column.Item()
                                .Text("Session timetable")
                                .FontSize(22).Bold();

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                table.Header(header =>
                                {
                                    foreach (var heading in new[]
                                    {
                                        "Session", "Speaker",
                                        "Start", "End", "Room"
                                    })
                                    {
                                        header.Cell()
                                            .Background("#131D2E")
                                            .Padding(8)
                                            .Text(heading)
                                            .FontColor(Colors.White)
                                            .Bold();
                                    }
                                });

                                foreach (var session in eventItem.Sessions
                                    .OrderBy(s => s.StartTime))
                                {
                                    table.Cell().Padding(8)
                                        .Text(session.Title);

                                    table.Cell().Padding(8)
                                        .Text(session.Speaker);

                                    table.Cell().Padding(8)
                                        .Text(session.StartTime.ToString("dd MMM, HH:mm"));

                                    table.Cell().Padding(8)
                                        .Text(session.EndTime.ToString("dd MMM, HH:mm"));

                                    table.Cell().Padding(8)
                                        .Text(session.Room);
                                }
                            });

                            if (!eventItem.Sessions.Any())
                            {
                                column.Item()
                                    .Text("No sessions scheduled.")
                                    .Italic();
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("Generated by EventFlow")
                        .FontSize(10);
                });
            }).GeneratePdf();

            return pdf;
        }
    }
}