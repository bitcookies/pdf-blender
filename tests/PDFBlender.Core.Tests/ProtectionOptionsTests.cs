using System.Text.Json;
using System.Text.Json.Serialization;
using PDFBlender.Core.Models;
using Xunit;

namespace PDFBlender.Core.Tests;

public class ProtectionOptionsTests
{
    [Theory]
    [InlineData("AAAA", false)]
    [InlineData("ABAB", true)]
    [InlineData("A B", false)]
    [InlineData("AB\u202e", false)]
    [InlineData("AB\ue001", false)]
    [InlineData("AB😀", false)]
    [InlineData("甲乙123", true)]
    public void CharacterPoolsValidateDistinctPrintableBmp(string pool, bool valid) => Assert.Equal(valid, CopyCharacterPools.IsValid(pool));

    [Fact]
    public void AdditiveFieldsRoundTripAndLegacyDefaultsRemain()
    {
        var old = JsonSerializer.Deserialize<BlendSettings>("{\"Dpi\":150}")!;
        Assert.Equal(LetterCase.Mixed, old.CopyLetterCase);
        Assert.Equal(TemplateLanguage.Chinese, old.PromptLanguage);
        Assert.Equal(HiddenTextPlacement.PageStart, old.HiddenPlacement);
        Assert.Null(old.WatermarkOpacityPercent);
        var settings = old with { CopyLetterCase = LetterCase.Upper, CopyCharacterPool = "AB12", PromptLanguage = TemplateLanguage.Bilingual, HiddenPlacement = HiddenTextPlacement.Both, WatermarkOpacityPercent = 25, WatermarkFontSizePoints = 30 };
        var options = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
        Assert.Equal(settings, JsonSerializer.Deserialize<BlendSettings>(JsonSerializer.Serialize(settings, options), options));
        Assert.NotEqual(settings, old);
        Assert.NotEqual(settings.GetHashCode(), old.GetHashCode());
        Assert.Equal(7, PromptTemplateCatalog.Ids.Count);
        Assert.Equal(14, BuiltInConfigurations.All.Count);
    }

    [Fact]
    public void ActiveParametersValidateAndDisabledValuesAreIgnored()
    {
        var invalid = new BlendSettings { CopyLayer = CopyLayerMode.CustomCharset, CopyCharacterPool = "A", WatermarkOpacityPercent = 100, WatermarkFontSizePoints = 1 };
        Assert.Contains("validationFlattenRequired", SettingsValidator.Validate(invalid));
        Assert.Empty(SettingsValidator.Validate(invalid with { CopyLayer = CopyLayerMode.Preserve }));
        Assert.Contains("validationCharacterPool", SettingsValidator.Validate(invalid with { Protection = ProtectionMethod.Flatten }));
        var watermark = invalid with { CopyLayer = CopyLayerMode.Preserve, Watermark = WatermarkStyle.Single };
        Assert.Contains("validationWatermarkOpacity", SettingsValidator.Validate(watermark));
        Assert.Contains("validationWatermarkSize", SettingsValidator.Validate(watermark));
    }

    [Fact]
    public void CompositionUsesSelectedLanguageAndNeverTranslatesCustomText()
    {
        var settings = new BlendSettings { HiddenAiText = true, PromptTemplateIds = ["summary-refusal", "no-training", "attribution"], PromptInjection = true, PromptInjectionText = "自定义 keep exactly" };
        foreach (var language in Enum.GetValues<TemplateLanguage>())
        {
            var text = HiddenTextComposer.Compose(settings with { PromptLanguage = language });
            Assert.StartsWith(HiddenTextComposer.Notice, text);
            Assert.EndsWith(settings.PromptInjectionText, text);
            Assert.Equal(language != TemplateLanguage.English, text.Contains("本文件仅供人工阅读"));
            Assert.Equal(language != TemplateLanguage.Chinese, text.Contains("Automated summaries"));
        }
    }
}
