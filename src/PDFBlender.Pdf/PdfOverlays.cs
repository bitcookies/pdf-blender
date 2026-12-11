using System.Security.Cryptography;
using System.Text;
using PDFBlender.Core.Models;
using PDFBlender.Core.Processing;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PigPage = UglyToad.PdfPig.Content.Page;

namespace PDFBlender.Pdf;

internal static class PdfOverlays
{
    public static void Watermark(PdfPage page, BlendSettings settings, PdfTextWriter writer)
    {
        if (settings.Watermark == WatermarkStyle.None && !settings.MicroTextPattern) return;
        using var graphics = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
        var width = page.Width.Point;
        var height = page.Height.Point;
        if (settings.Watermark != WatermarkStyle.None)
        {
            var alpha = settings.WatermarkOpacityPercent is double opacity ? (int)Math.Round(opacity * 255 / 100) : settings.Watermark == WatermarkStyle.Repeated ? 24 : 45;
            var brush = new XSolidBrush(XColor.FromArgb(alpha, 140, 60, 65));
            var lines = settings.WatermarkText.Replace("\r", "").Split('\n');
            var size = settings.WatermarkFontSizePoints ?? Math.Clamp(width / (settings.Watermark == WatermarkStyle.Repeated ? 42 : 26), 8, 26);
            var font = PdfFontResolver.ForText(settings.WatermarkText, size);
            var measured = lines.Max(line => graphics.MeasureString(line, font).Width);
            if (measured > width * .8)
            {
                size *= width * .8 / measured;
                font = PdfFontResolver.ForText(settings.WatermarkText, size);
            }
            void Draw(double x, double y)
            {
                var state = graphics.Save();
                graphics.TranslateTransform(x, y);
                graphics.RotateTransform(settings.WatermarkAngle);
                for (var i = 0; i < lines.Length; i++)
                    writer.DrawString(page, graphics, lines[i], font, brush, new XPoint(-graphics.MeasureString(lines[i], font).Width / 2, i * size * 1.3));
                graphics.Restore(state);
            }
            if (settings.Watermark == WatermarkStyle.Single) Draw(width / 2, height / 2);
            else
                for (var y = -height / 8; y < height * 1.2; y += Math.Max(72, height / 5))
                    for (var x = -width / 4; x < width * 1.2; x += Math.Max(120, width / 2)) Draw(x, y);
        }
        if (settings.MicroTextPattern)
        {
            var font = PdfFontResolver.ForText("PDF", 1.5);
            var brush = new XSolidBrush(XColor.FromArgb(16, 70, 70, 70));
            for (var y = 8d; y < height; y += 36)
                for (var x = 8d; x < width; x += 80)
                    writer.DrawString(page, graphics, "PDF", font, brush, new XPoint(x, y));
        }
    }

    public static void HiddenStatements(PdfPage page, BlendSettings settings, PdfTextWriter writer)
    {
        var text = HiddenTextComposer.Compose(settings);
        if (string.IsNullOrWhiteSpace(text)) return;
        var positions = settings.HiddenPlacement == HiddenTextPlacement.Both ? new[] { true, false } : new[] { settings.HiddenPlacement == HiddenTextPlacement.PageStart };
        foreach (var prepend in positions)
        WriteInvisible(page, prepend, true, graphics =>
        {
            var font = PdfFontResolver.ForText(text, .5);
            var y = 1d;
            foreach (var line in text.Replace("\r", "").Split('\n'))
            {
                writer.DrawString(page, graphics, line, font, XBrushes.Black, new XPoint(1, y));
                y += .7;
            }
        });
    }

    public static int CopyLayer(PdfPage page, PigPage source, PageLayout layout, CopyLayerMode mode, bool perturbLayout, string customText, CancellationToken token, PdfTextWriter writer, LetterCase letterCase = LetterCase.Mixed, string characterPool = "")
    {
        var letters = source.Letters.Where(letter => !string.IsNullOrEmpty(letter.Value)).ToArray();
        if (letters.Length == 0) return 0;
        if (perturbLayout || mode == CopyLayerMode.TextLayoutPerturbation)
        {
            for (var i = letters.Length - 1; i > 0; i--)
            {
                var j = RandomNumberGenerator.GetInt32(i + 1);
                (letters[i], letters[j]) = (letters[j], letters[i]);
            }
        }
        WriteInvisible(page, false, false, graphics =>
        {
            foreach (var letter in letters)
            {
                token.ThrowIfCancellationRequested();
                var text = mode switch
                {
                    CopyLayerMode.Preserve or CopyLayerMode.TextLayoutPerturbation => letter.Value,
                    CopyLayerMode.UnicodeScramble or CopyLayerMode.ReplaceWithGibberish => RandomText(letter.Value.Length, "αβγδεζηθκλμνξπρστυφχψωабвгдежзийклмнопрстуфхцчшщэюя¤§¶"),
                    CopyLayerMode.Numeric => RandomText(letter.Value.Length, "0123456789"),
                    CopyLayerMode.Alphabetic => RandomText(letter.Value.Length, letterCase switch { LetterCase.Upper => "ABCDEFGHIJKLMNOPQRSTUVWXYZ", LetterCase.Lower => "abcdefghijklmnopqrstuvwxyz", _ => CopyCharacterPools.Letters }),
                    CopyLayerMode.Alphanumeric => RandomText(letter.Value.Length, CopyCharacterPools.Letters + "0123456789"),
                    CopyLayerMode.Symbols => RandomText(letter.Value.Length, CopyCharacterPools.Symbols),
                    CopyLayerMode.CommonHan => RandomText(letter.Value.Length, CopyCharacterPools.Han),
                    CopyLayerMode.CustomCharset => RandomText(letter.Value.Length, CopyCharacterPools.Normalize(characterPool)),
                    CopyLayerMode.CustomWarning => customText,
                    _ => throw new PdfProcessingException("validationMode")
                };
                var point = letter.StartBaseLine;
                var end = letter.EndBaseLine;
                var x = layout.OffsetX + point.X * layout.Scale;
                var y = layout.OffsetY + (layout.SourceHeight - point.Y) * layout.Scale;
                var size = Math.Clamp(letter.PointSize * layout.Scale, .5, 300);
                var prepared = PdfFontResolver.PrepareText(text, size);
                var renderedText = prepared.Text;
                var font = PdfFontResolver.ForText(renderedText, size, prepared.Family);
                var measuredWidth = graphics.MeasureString(renderedText, font).Width;
                var targetWidth = Math.Max(.1, Math.Sqrt(Math.Pow(end.X - point.X, 2) + Math.Pow(end.Y - point.Y, 2)) * layout.Scale);
                var state = graphics.Save();
                graphics.TranslateTransform(x, y);
                graphics.RotateTransform(-Math.Atan2(end.Y - point.Y, end.X - point.X) * 180 / Math.PI);
                graphics.ScaleTransform(targetWidth / Math.Max(.1, measuredWidth), 1);
                writer.DrawString(page, graphics, renderedText, font, XBrushes.Black, new XPoint(0, 0), prepared.UnicodeCodePoints);
                graphics.Restore(state);
            }
        });
        return letters.Length;
    }

    private static string RandomText(int count, string alphabet) => new(Enumerable.Range(0, count).Select(_ => alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)]).ToArray());

    private static void WriteInvisible(PdfPage page, bool prepend, bool artifact, Action<XGraphics> draw)
    {
        using (var graphics = XGraphics.FromPdfPage(page, prepend ? XGraphicsPdfPageOptions.Prepend : XGraphicsPdfPageOptions.Append)) draw(graphics);
        var stream = page.Contents.Elements.GetDictionary(prepend ? 0 : page.Contents.Elements.Count - 1) ?? throw new PdfProcessingException("pdfFailed");
        var bytes = stream.Stream.UnfilteredValue;
        var operators = Encoding.Latin1.GetString(bytes).Replace("BT\n", "BT\n3 Tr\n");
        var prefix = artifact ? "q\n/Artifact BMC\n" : "q\n";
        var suffix = artifact ? "\nBT 0 Tr ET\nEMC\nQ\n" : "\nBT 0 Tr ET\nQ\n";
        stream.Elements.Remove("/Filter");
        stream.Stream.Value = Encoding.Latin1.GetBytes(prefix + operators + suffix);
    }
}
