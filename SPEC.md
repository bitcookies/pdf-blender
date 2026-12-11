# PDF Blender Product Specification

Status: v1.2.0 implementation baseline
Product: PDF Blender
Slogan: `DO NOT PLAGIARIZE MY PDF.`

## Purpose
PDF Blender creates publicly readable PDFs while raising the cost of extraction and reuse. Human readability and visual fidelity take priority. It is not DRM or guaranteed copying/OCR/AI resistance. Processing is local and document contents are never uploaded or logged.

## Platform and Identity
- Windows, C# / .NET 10, WPF and WPF-UI 4.3.0.
- Current version `1.2.0`; executable/package version `1.2.0.0`.
- Reserved Store identity: Package Identity Name `57335Bitcookies.PDFBlender`; Publisher `CN=53636128-C1AF-456C-8B82-AC0D583B730C`; Publisher display name `Bitcookies`; Store ID `9P65NBNQRGVZ`.
- Store owns update delivery. Do not hard-code an unpublished Store URL or build an updater.
- Development portable publishing uses `pwsh ./build.ps1 1 -Force`. MSIX packaging project is present; local package validation still requires the Visual Studio Windows Application Packaging workload.

## Configuration and Workflow
The first run has no configurations and five empty slots. Users explicitly create a custom config or copy a localized preset; duplicate names receive `(2)` etc. Name and at least one enabled feature are required for new custom configs. Features default off. Configurations can be edited, copied, locked/unlocked and deleted. Lock blocks edit/delete. ShortId, ColorKey and IconKey are stable metadata.

The five slots are alternative configurations. Selecting one runs its settings for the batch; slots are not sequential pipeline stages. Empty slots remain disabled. Presets are copied into ordinary editable configurations rather than separate algorithms.

Configuration schema is 13. Schemas 11 and 12 migrate existing configurations, metadata and slot assignments: legacy text-layout mode becomes an independent toggle with copy replacement off; legacy gibberish becomes Unicode scramble. Invalid or duplicate IDs/slots are normalized. Unknown schemas and malformed JSON are backed up as `.invalid.bak` when possible and fall back to empty defaults without overwriting the original during load. Preferences are separate.

## Stable PDF Functions
### Native layout
Width normalization proportionally scales content to a chosen width in mm, retaining different page heights. Page size normalization centers and fits content into A6-A0, B5-B0, C5/C4, Letter, Legal, Tabloid, Executive or custom dimensions, selecting portrait or landscape from the source. These modes are exclusive and never implicitly flatten. Rotation and CropBox/MediaBox are handled. Simple URI links and markup coordinates transform with content. Widgets, appearance-bearing annotations, internal destinations and nonstandard UserUnit transformations fail explicitly when safe geometry cannot be guaranteed.

### Explicit image flattening
Only Flatten replaces page objects with images. Default 300 DPI; selectable 72/150/200/300/450/600. Quality is Low (JPEG 65), Medium (JPEG 85), High (JPEG 95) or Native (PNG lossless encoding). Encoding lossless does not preserve vectors. No image-format selector or WebP option exists. The effective DPI is reduced as needed to keep both source rendering and output within 40 million pixels per page, without changing physical page dimensions. Even 1 DPI exceeding that budget fails explicitly. Pages process sequentially with cancellation checks between operations.

### Watermarks and raster effects
Watermarks accept multiline custom text, selectable angle, a single central mark or faint full-page repetition. They work in native and raster paths. Pixel noise, texture, bounded one-pixel geometry shifts and microtext require Flatten. Conservative amplitudes preserve human reading; these are no guarantee of OCR resistance.

### Copy layers
Without Flatten, original selectable text is preserved. Plain Flatten with copy replacement and text-layout perturbation off restores no copy layer. The original four copy replacement modes are: random Unicode (Greek/Cyrillic characters and symbols), digits, Latin letters, or custom warning text. Replacements use original character positions; custom warning text is required and limited to 4000 characters.

Text-layout perturbation is an independent toggle that randomizes text-object order. Alone, it restores original characters at their positions; it can also be combined with replacement modes. Both features require Flatten. Original page objects, fonts and attachments are not imported. Unsupported invisible copy glyphs use carrier glyphs with original Unicode mappings; visible text still needs supported fonts. Mixed image/text pages are accepted; replacement modes fail for an entirely text-free document, while layout perturbation alone adds no text on such pages. Copy/search/accessibility may degrade and are disclosed in feature hints.

### Hidden machine text
Hidden AI text and custom prompt text are independently off by default. Hidden AI text combines a bilingual machine-processing notice with selected templates: Instruction Priority, Task Redirection, Content Refusal and Classical Chinese. The editor supports multiple template selections. Custom prompt text must be nonempty and at most 4000 characters. Pure invisible text rendering mode 3 with Artifact marking is prepended to every page in both native and raster paths. No scripts/actions/links are inserted. Extractors may expose or reorder it; no AI obedience or universal priority is promised.

### Metadata and advisory permissions
Title, Author, Subject and Keywords survive raster rebuilding. Normalization sets Creator/Producer/modification date and optionally Author; declaration appends to Subject. Author, organization and copyright text are editable. Reader-dependent permission restrictions are independent of Flatten. Standard PDF permission encryption uses an empty opening password and random internal owner password. Printing, copying, modification, annotation and form-filling allowances are independently editable; printing defaults on and the others default off. Assembly is disabled when restrictions are enabled. Owner passwords are not exposed, stored or logged. Restrictions are bypassable, not an access/security boundary.

## Optional Presets
The preset catalog contains fourteen presets: nine functional and five common. GAN is not in the current preset catalog; its backend remains unimplemented and enabling its model flag is rejected. Maximum Protection combines supported settings as listed below; it does not enable every mutually exclusive mode.

| Group | ID | English | Chinese | Enabled combination |
|---|---|---|---|---|
| Functional | normalize-width-a4 | Normalize Page Width A4 | 统一页面宽度 A4 | A4 width |
| Functional | scale-to-a4 | Scale Pages to A4 | 缩放页面到 A4 | A4 page size |
| Functional | flatten-width-a4 | Flatten to A4 Width | 扁平化页面宽度 A4 | A4 width + image flatten |
| Functional | flatten-to-a4 | Flatten Pages to A4 | 扁平化缩放页面到 A4 | A4 page size + image flatten |
| Functional | copy-obfuscation | Copy Obfuscation | 复制混淆 | image flatten + random Unicode copy layer |
| Functional | prompt-injection | Prompt Injection | 提示词注入 | built-in mixed custom prompt text |
| Functional | text-watermark | Text Watermark | 文字水印 | visible text watermark |
| Functional | distortion-watermark | Distortion Watermark | 扰动水印 | image flatten + noise/texture/geometry/microtext |
| Functional | copyright-protection | Copyright Protection | 版权保护 | metadata/declaration + reader permissions; printing allowed |
| Common | light-protection | Light Protection | 轻度防护 | watermark + metadata/declaration |
| Common | reading-only | For Reading Only | 仅供阅读 | flatten + Unicode copy + repeated watermark + prompt + metadata/declaration |
| Common | enhanced-protection | Enhanced Protection | 加强保护 | reading-only + low noise/texture |
| Common | copy-protection | Copy Protection | 复制防护 | A4 width + flatten + Unicode copy + prompt + low noise/texture + permissions |
| Common | maximum-protection | Maximum Protection | 最强保护 | A4 page fit + flatten + Unicode copy + repeated watermark + custom/hidden prompt text + metadata/declaration + permissions + high noise/medium texture + geometry/microtext |
## Validation and Output Safety
Validate active finite dimensions (10-2000 mm), DPI (72-600), supported enums, watermark text/angle and prompt constraints in Core and editor. Raster prerequisites and mutually exclusive layout are enforced in both. GAN remains disabled and experimental; enabling it is rejected.

Batch processing is asynchronous and cancellable; earlier successful files survive a later failure. Output is beside source as `<source>_<configuration name>.pdf`, then `(2)`, `(3)` etc. Input and existing output are never overwritten, including concurrent commit races. Same-directory temporary output is committed only on success; failure/cancellation removes it. Signed PDFs reject modifications. Damaged/password/font/page-memory/path problems have localized errors without content logging.

## Verification
The current regression suite is in `tests/PDFBlender.Core.Tests`. It covers structural, extraction, pixel and render checks, including Chinese/English, formulas, tables/charts, transparency, native/raster objects, portrait/landscape/multiple pages, cropped rotations, Unicode mapping, independent copy/layout settings and safe rendering of large source pages. `docs/pdf-v010-verification.md` and the dated snapshots in `docs/store-release-check.md` are historical evidence for their recorded versions, not current certification. External viewer and MSIX compatibility must not be claimed without checks.

## Deferred
GAN, adversarial neural models, unverified visible font substitutions, custom crypto/key management, structural corruption, cloud services and guaranteed extraction prevention remain outside the current implementation.

## v1.2.0 additions

Copy replacement adds alphanumeric, ASCII symbols, common Han and custom random pools. Custom pools deduplicate to 2-64 printable BMP characters with font/embedding preflight; letter replacement adds mixed/upper/lower casing. New modes have the same intensity weight (6) as digits/letters and require flattening/source letters.

Seven hidden-text templates retain four legacy IDs and add `summary-refusal`, `no-training` and `attribution`. Chinese/English/bilingual template language is persisted independently of UI language. `HiddenTextComposer` supplies both preview and PDF output; the existing bilingual notice is unchanged and custom text is never translated. Insertion supports every-page start/end/both, once per boundary, default start. Templates are experimental guidance or usage declarations, not guaranteed AI resistance.

Nullable watermark opacity (1-50 percent) and font size (4-72 pt upper bound, fitted smaller for long text) preserve legacy automatic behavior when unset. Schema remains 13, migrations from 11/12 and fourteen presets remain unchanged. Cards and five-slot layout are unchanged. See [the v1.2.0 verification record](docs/v120-verification.md) and [manual AI protocol](docs/ai-reading-evaluation.md).
