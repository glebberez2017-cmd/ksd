using DocumentFormat.OpenXml.Wordprocessing;
using Ksd.BLL.DTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QDoc = QuestPDF.Fluent.Document;

namespace Ksd.BLL.Services;

public static class PayrollPdf
{
    public static string Save(PayrollDto report, DateTime from, DateTime to)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        using (var font = File.OpenRead(@"C:\Windows\Fonts\arial.ttf"))
        {
            QuestPDF.Drawing.FontManager.RegisterFont(font);
        }

        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "КСД", "Отчёты");
        Directory.CreateDirectory(folder);

        var path = Path.Combine(folder,
            $"Ведомость_{from:yyyyMMdd}_{to:yyyyMMdd}.pdf");

        QDoc.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().Text("Ведомость оплаты курьера").FontSize(16).Bold();
                    col.Item().Text("Курьер: " + report.CourierName);
                    col.Item().Text($"Период: {from:dd.MM.yyyy} — {to:dd.MM.yyyy}");
                    col.Item().PaddingBottom(10);
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.ConstantColumn(70);
                        c.ConstantColumn(50);
                        c.RelativeColumn();
                        c.ConstantColumn(45);
                        c.ConstantColumn(40);
                        c.ConstantColumn(40);
                        c.ConstantColumn(60);
                    });

                    table.Header(h =>
                    {
                        foreach (var title in new[]
                            { "Дата", "Заказ", "Адрес", "Грузов", "Км", "Коэф.", "Оплата" })
                        {
                            h.Cell().Background("#2C3E50").Padding(4)
                                .Text(title).FontColor(Colors.White).FontSize(9);
                        }
                    });

                    foreach (var row in report.Rows)
                    {
                        Cell(table, row.DeliveredAt.ToLocalTime().ToString("dd.MM.yyyy"));
                        Cell(table, row.OrderId.ToString());
                        Cell(table, row.Address);
                        Cell(table, row.CargoCount.ToString());
                        Cell(table, row.DistanceKm.ToString("N1"));
                        Cell(table, row.Coefficient.ToString("N2"));
                        Cell(table, row.Pay.ToString("N2"));
                    }
                });

                page.Footer().AlignRight()
                    .Text($"Итого: {report.Total:N2} ₽").FontSize(13).Bold();
            });
        }).GeneratePdf(path);
        return path;
    }

    private static void Cell(TableDescriptor table, string text)
    {
        table.Cell().BorderBottom(0.5f).BorderColor("#D5D8DC")
            .Padding(4).Text(text).FontSize(9);
    }
}