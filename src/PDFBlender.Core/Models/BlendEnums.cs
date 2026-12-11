namespace PDFBlender.Core.Models;

public enum ProtectionMethod
{
    None,
    Flatten
}

public enum NoiseStrength
{
    Off,
    Low,
    Medium,
    High
}

public enum WatermarkStyle
{
    None,
    Single,
    Repeated,
    Text = Single,
    FullPage = Repeated
}

public enum CopyLayerMode
{
    Preserve,
    UnicodeScramble,
    TextLayoutPerturbation,
    ReplaceWithGibberish,
    CustomWarning,
    Numeric,
    Alphabetic,
    Alphanumeric,
    Symbols,
    CommonHan,
    CustomCharset
}

public enum PageSizePreset
{
    Original,
    A5,
    A4,
    A3,
    A2,
    Letter,
    Legal,
    Custom,
    A6,
    A1,
    A0,
    B5,
    B4,
    B3,
    B2,
    B1,
    B0,
    C5,
    C4,
    Tabloid,
    Executive
}

public enum TextureStrength
{
    Off,
    Low,
    Medium,
    High
}

public enum ImageQuality
{
    Compact,
    Standard,
    High,
    Lossless
}

public enum LetterCase { Mixed, Upper, Lower }
public enum TemplateLanguage { Chinese, English, Bilingual }
public enum HiddenTextPlacement { PageStart, PageEnd, Both }
