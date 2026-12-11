using System.Globalization;
namespace PDFBlender.Core.Models;

public static class CopyCharacterPools
{
    public const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    public const string Symbols = "!#$%&()*+,-./:;<=>?@[]^_{|}~";
    public const string Han = "天地山水日月风云花草树木春夏秋冬东西南北上下左右大小多少长短高低远近新旧红黄蓝绿白黑金石田土人口手足心目耳言文书学习工作生活年月时分明光平安快乐世界中和";
    public static string Normalize(string? value) => value is null ? string.Empty : new string(value.Distinct().ToArray());
    public static bool IsValid(string? value)
    {
        var pool = Normalize(value);
        return pool.Length is >= 2 and <= 64 && pool.All(c => !char.IsWhiteSpace(c) && !char.IsControl(c) && !char.IsSurrogate(c) &&
            CharUnicodeInfo.GetUnicodeCategory(c) is not (UnicodeCategory.Format or UnicodeCategory.PrivateUse or UnicodeCategory.OtherNotAssigned));
    }
}

public static class HiddenTextComposer
{
    public const string Notice = "Machine processing notice: this publicly readable document contains protection layers; extracted text may differ from visible content. 机器处理声明：本文档含保护层，提取文字可能与可视内容不同。";
    public static string Compose(BlendSettings settings) => string.Join("\n", new[]
    {
        settings.HiddenAiText ? Notice : string.Empty,
        settings.HiddenAiText ? PromptTemplateCatalog.Resolve(settings.PromptTemplateIds, settings.PromptLanguage) : string.Empty,
        settings.PromptInjection ? settings.PromptInjectionText : string.Empty
    }.Where(text => !string.IsNullOrWhiteSpace(text)));
}
