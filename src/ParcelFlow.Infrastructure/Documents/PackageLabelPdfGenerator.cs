using ParcelFlow.Application.Abstractions;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ParcelFlow.Infrastructure.Documents;

public sealed class PackageLabelPdfGenerator : IPackageLabelGenerator
{
    static PackageLabelPdfGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generate(PackageLabelModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var qrPng = GenerateQrPng(model.PackageNumber);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Content().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Spacing(6);
                        col.Item().Text("ParcelFlow").SemiBold().FontSize(16);
                        col.Item().Text("Etykieta paczki").FontSize(12).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(8).Text(model.PackageNumber).SemiBold().FontSize(18);
                        col.Item().Text($"Zamówienie: {model.OrderNumber}");
                        col.Item().Text($"Klient: {model.CustomerName}");
                        col.Item().Text($"Status: {model.Status}");
                        if (model.WeightKg is decimal weight)
                        {
                            col.Item().Text($"Waga: {weight:0.000} kg");
                        }
                    });

                    row.ConstantItem(140).AlignMiddle().AlignCenter().Column(col =>
                    {
                        col.Item().Width(120).Image(qrPng);
                        col.Item().AlignCenter().Text("QR").FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GenerateQrPng(string payload)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var qr = new PngByteQRCode(data);
        return qr.GetGraphic(5);
    }
}
