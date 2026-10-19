using PDFBlender.Core.Processing;
using System.Buffers.Binary;
using System.Text;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace PDFBlender.Pdf;

// Resolve installed Windows fonts locally; no font files are redistributed.
internal sealed class PdfFontResolver : IFontResolver
{
    private static readonly object Gate = new();
    private static readonly object CarrierGate = new();
    private static readonly Dictionary<int, char> CarrierCharacters = new();
    private const string CarrierPool = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!#$%&()*+,./:;=?@[\\]^_{|}~-";
    public static void EnsureInitialized()
    {
        lock (Gate)
            GlobalFontSettings.FontResolver ??= new PdfFontResolver();
    }

    public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic) =>
        new(familyName switch
        {
            "BlenderCjk" => "simhei.ttf",
            "BlenderSymbols" => "seguisym.ttf",
            "BlenderExtendedCjk" => "SimsunExtG.ttf",
            "BlenderCarrier" => "arial.ttf",
            _ => "arial.ttf"
        });

    public byte[] GetFont(string faceName)
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), faceName);
        if (!File.Exists(path)) throw new PdfProcessingException("pdfFont");
        var bytes = File.ReadAllBytes(path);
        CheckEmbeddingPermissions(bytes);
        return bytes;
    }

    public static (string Text, int[] UnicodeCodePoints, string? Family) PrepareText(string text, double size)
    {
        var runes = text.EnumerateRunes().ToArray();
        var needsCarrier = runes.Any(rune =>
        {
            try { _ = ForText(rune.ToString(), size); return false; }
            catch (PdfProcessingException) { return true; }
        });
        if (!needsCarrier) return (text, runes.Select(rune => rune.Value).ToArray(), null);
        var rendered = new StringBuilder(runes.Length);
        foreach (var rune in runes) rendered.Append(CarrierFor(rune.Value));
        return (rendered.ToString(), runes.Select(rune => rune.Value).ToArray(), "BlenderCarrier");
    }

    private static char CarrierFor(int codePoint)
    {
        lock (CarrierGate)
        {
            if (CarrierCharacters.TryGetValue(codePoint, out var carrier)) return carrier;
            if (CarrierCharacters.Count >= CarrierPool.Length) throw new PdfProcessingException("pdfFont");
            carrier = CarrierPool[CarrierCharacters.Count];
            CarrierCharacters.Add(codePoint, carrier);
            return carrier;
        }
    }
    private static void CheckEmbeddingPermissions(byte[] font)
    {
        if (font.Length < 12) throw new PdfProcessingException("pdfFont");
        var count = BinaryPrimitives.ReadUInt16BigEndian(font.AsSpan(4, 2));
        for (var i = 0; i < count; i++)
        {
            var entry = 12 + i * 16;
            if (entry + 16 > font.Length) throw new PdfProcessingException("pdfFont");
            if (!font.AsSpan(entry, 4).SequenceEqual("OS/2"u8)) continue;
            var offset = BinaryPrimitives.ReadUInt32BigEndian(font.AsSpan(entry + 8, 4));
            if (offset > int.MaxValue || offset + 10 > font.Length) throw new PdfProcessingException("pdfFont");
            var restrictions = BinaryPrimitives.ReadUInt16BigEndian(font.AsSpan((int)offset + 8, 2));
            // Restricted embedding, no-subsetting, and bitmap-only fonts cannot be used by this subset writer.
            if ((restrictions & (0x0002 | 0x0100 | 0x0200)) != 0) throw new PdfProcessingException("pdfFont");
            return;
        }
    }

    public static XFont ForText(string text, double size, string? familyOverride = null)
    {
        EnsureInitialized();
        var visible = string.Concat(text.Where(c => !char.IsControl(c)));
        var families = familyOverride is not null ? new[] { familyOverride } : text.Any(c => c >= 0x2e80)
            ? new[] { "BlenderCjk", "BlenderExtendedCjk", "BlenderLatin", "BlenderSymbols" }
            : new[] { "BlenderLatin", "BlenderCjk", "BlenderExtendedCjk", "BlenderSymbols" };
        foreach (var family in families)
        {
            try
            {
                var font = new XFont(family, size, XFontStyleEx.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
                if (GlyphHelper.GlyphIndicesFromString(visible, font).All(glyph => glyph.GlyphIndex != 0)) return font;
            }
            catch (PdfProcessingException) { }
            catch (Exception ex) when (ex is not OutOfMemoryException and not OperationCanceledException)
            {
                throw new PdfProcessingException("pdfFont", ex);
            }
        }
        throw new PdfProcessingException("pdfFont");
    }
}
