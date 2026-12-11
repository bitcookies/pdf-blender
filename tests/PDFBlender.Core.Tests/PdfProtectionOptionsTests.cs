using PDFBlender.Core.Models;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Xunit;
using PigDocument = UglyToad.PdfPig.PdfDocument;

namespace PDFBlender.Core.Tests;

public sealed partial class PdfBlendProcessorTests
{
    [Theory]
    [InlineData(CopyLayerMode.Alphanumeric, false)]
    [InlineData(CopyLayerMode.Symbols, true)]
    [InlineData(CopyLayerMode.CommonHan, false)]
    [InlineData(CopyLayerMode.CustomCharset, true)]
    public async Task NewPoolsPreservePixelsGeometryAndDoNotImportSourceText(CopyLayerMode mode, bool reorder)
    {
        var input = Minimal();
        var settings = new BlendSettings { Protection = ProtectionMethod.Flatten, CopyLayer = mode, CopyCharacterPool = "ABCD1234", TextLayoutPerturbation = reorder, Dpi = 72, ImageQuality = ImageQuality.Lossless };
        var first = await Run(input, settings);
        var second = await Run(input, settings, "second.pdf");
        var pool = mode switch { CopyLayerMode.Alphanumeric => CopyCharacterPools.Letters + "0123456789", CopyLayerMode.Symbols => CopyCharacterPools.Symbols, CopyLayerMode.CommonHan => CopyCharacterPools.Han, _ => settings.CopyCharacterPool };
        Assert.NotEmpty(Text(first.OutputPath));
        Assert.All(Text(first.OutputPath), c => Assert.Contains(c, pool));
        Assert.NotEqual(Text(first.OutputPath), Text(second.OutputPath));
        Assert.DoesNotContain("PDF Blender", Text(first.OutputPath));
        using var pdf = PigDocument.Open(first.OutputPath);
        Assert.All(pdf.GetPage(1).Letters, letter => Assert.InRange(letter.StartBaseLine.X, 0, 300));
        using var source = Render(input);
        using var output = Render(first.OutputPath);
        Assert.Equal(source.Pixels, output.Pixels);
        using var structure = PdfReader.Open(first.OutputPath, PdfDocumentOpenMode.Import);
        Assert.Single(Images(structure));
    }

    [Theory]
    [InlineData(LetterCase.Upper)]
    [InlineData(LetterCase.Lower)]
    public async Task LetterCasingChangesExtractedText(LetterCase casing)
    {
        var result = await Run(Minimal(), new BlendSettings { Protection = ProtectionMethod.Flatten, CopyLayer = CopyLayerMode.Alphabetic, CopyLetterCase = casing, Dpi = 72 });
        Assert.All(Text(result.OutputPath), c => Assert.True(casing == LetterCase.Upper ? char.IsAsciiLetterUpper(c) : char.IsAsciiLetterLower(c)));
    }

    [Theory]
    [InlineData(HiddenTextPlacement.PageStart, false)]
    [InlineData(HiddenTextPlacement.PageEnd, true)]
    [InlineData(HiddenTextPlacement.Both, true)]
    public async Task HiddenCompositionIsInvisibleAtSelectedPageBoundaries(HiddenTextPlacement placement, bool flatten)
    {
        var input = Minimal();
        var settings = new BlendSettings { HiddenAiText = true, PromptTemplateIds = ["summary-refusal"], PromptLanguage = TemplateLanguage.Bilingual, HiddenPlacement = placement, Protection = flatten ? ProtectionMethod.Flatten : ProtectionMethod.None, Dpi = 72, ImageQuality = ImageQuality.Lossless };
        if (flatten) settings = settings with { CopyLayer = CopyLayerMode.UnicodeScramble };
        var result = await Run(input, settings);
        Assert.Contains("Automated summaries", Text(result.OutputPath));
        using var doc = PdfReader.Open(result.OutputPath, PdfDocumentOpenMode.Import);
        var page = doc.Pages[0];
        string Stream(int i) => System.Text.Encoding.Latin1.GetString(page.Contents.Elements.GetDictionary(i)!.Stream.UnfilteredValue);
        if (placement != HiddenTextPlacement.PageEnd) Assert.Contains("/Artifact BMC", Stream(0));
        if (placement != HiddenTextPlacement.PageStart) Assert.Contains("/Artifact BMC", Stream(page.Contents.Elements.Count - 1));
        using var source = Render(input);
        using var output = Render(result.OutputPath);
        Assert.Equal(source.Pixels, output.Pixels);
    }

    [Fact]
    public async Task WatermarkOpacityAndSizeAffectActualPixels()
    {
        var input = Minimal();
        var settings = new BlendSettings { Watermark = WatermarkStyle.Single, WatermarkText = "PDF Blender" };
        var original = await Run(input, settings);
        var changed = await Run(input, settings with { WatermarkOpacityPercent = 50, WatermarkFontSizePoints = 40 }, "changed.pdf");
        using var before = Render(original.OutputPath);
        using var after = Render(changed.OutputPath);
        Assert.NotEqual(before.Pixels, after.Pixels);
    }
}
