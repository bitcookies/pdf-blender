# PDF Blender Interface Specification

Status: v1.2.0 implementation baseline; existing GUI preserved

## Visual Direction

Use Windows 11 and Fluent design conventions: clear hierarchy, restrained surfaces, crisp typography, purposeful motion, and accessible contrast. The UI should have a distinctive PDF Blender identity without resembling a security product. Use the supplied logo from `assets/`. Reference screenshots remain local and ignored. Implement the visual system with WPF-UI 4.3.0 controls and themes; keep application-specific layout and behavior in the App project. Load WPF-UI theme/control dictionaries first, then project color, typography, surface, button, and input resources. Do not replace WPF-UI button, toggle, card, navigation, dialog, or popup templates unless a documented accessibility or product requirement cannot be met otherwise.

Use translucency only where it improves hierarchy and remains legible in both themes. Prefer compact, aligned settings rows for repeated toggles; reserve cards for distinct repeated items or genuinely framed tools. Support system, light, and dark appearance. Respect reduced-motion and high-contrast system settings where practical. Keep any HWND-hosted legacy controls isolated because WPF interop has airspace, clipping, and input limitations.

## Localization

Ship Simplified Chinese (`zh-CN`) and English (`en-US`). Provide System, Chinese, and English language choices; resolve System from Windows and fall back to English. Keep all user-facing strings in localization resources, including errors, progress, accessibility names, and mode descriptions. Do not concatenate translated fragments to form sentences.

## Navigation and Home

The first screen is the working tool, not a marketing page. The compact 820×600 default window, with a 760×540 minimum, contains:

1. Product identity in the fixed title bar.
2. A prominent bordered drag-and-drop PDF target with a Browse action and selected-file summary.
3. The discrete Blend level rail and a Configuration shortcut.
4. A clear primary `Blend PDF` action.

The main workflow is `Drop/Browse -> choose Blend level -> Blend PDF`. The application accepts one or more PDF files per batch and ignores duplicate paths. Reject unsupported file types clearly and do not start processing before a valid PDF is selected. The output is written beside the input as `<source>_<configuration name>.pdf`, with `(2)` etc when needed; the destination is not exposed as a home control. Theme and language controls are absent from the home screen and available in Settings.

The shell is a single WPF-UI `FluentWindow` with a fixed 44 px title bar, a WPF-UI `NavigationView` in `LeftFluent` mode fixed at 74 px, and a content `Frame`. Pane expansion is disabled. Home and Configuration appear in the main navigation group; Settings appears in the footer group. The title bar and navigation rail share one shell surface (`#F3F3F3` light / `#1F1F1F` dark); the content surface uses `#F9F9F9` light / `#272727` dark, with a 12 px top-left radius. Cards use `#FDFDFD` light / `#323232` dark. Home, Configuration, and Settings share one `AppSession`; language refresh preserves the current selection. Settings also contains the collapsible About section with version, links, license, feedback, and developer information.

### BlendLevelRail

`BlendLevelRail` exposes `Levels`, `SelectedIndex`, and `SelectionChanged`. It uses a snapped WPF `Slider`, supports mouse and keyboard navigation, and renders five ordered positions. Empty positions are disabled and skipped when dragging or using the keyboard; occupied positions retain their configuration order.

## Configuration and Settings

Configuration lists stored configurations and their five Home slot assignments. Its nested editor groups Page format, Flattening, Watermark, Noise/perturbation, Copy, Hidden/prompt text and Copyright/permissions controls. Settings exposes appearance, storage, the instance policy, in-app notifications, sound selection/preview and optional Windows completion notifications. In-app notifications and sound default on; Windows notifications and multiple instances default off. Only implemented controls appear as active settings.

The shell uses WPF-UI `NavigationView` item selection with a scoped project template for four-corner hover/active surfaces, a coral selection indicator, and localized accessible item names/tooltips. The pane remains fixed and cannot be expanded. Selection changes are handled through one `SelectionChanged` entry point; page instances remain cached. The application palette is derived from the PDF Blender logo. Processing notifications appear in a right-aligned notification host; confirmations use `ContentDialogHost` and `ContentDialog`.

Preferences and configurations are stored separately under the roaming AppData folder named PDF Blender. Theme, language, selected slot and instance policy restore across restarts. Startup acquires a per-user mutex when multiple instances are disabled. Presets are explicitly copied from the New configuration flow; there is no preset-recovery Settings command. Configuration schema 13 migrates schemas 11/12. Unknown schemas and malformed configuration JSON are backed up as `.invalid.bak` when possible and load empty defaults without overwriting the original during load.

- Format: Normalize Content Width toggle and configurable target width in millimeters. Clarify that it scales content proportionally rather than converting pages to A4 or equal heights.
- Flatten: explicit toggle, DPI choices 72/150/200/300/450/600 (default 300) and Low/Medium/High/Native quality. Native means PNG encoding, not vector preservation. Large pages may use a lower effective DPI to respect the source/output pixel budget. No exposed image format selector.
- Watermark: enable toggle, multiline text, angle and Text/Full page type. Opacity/spacing are conservative internal choices.
- Raster: noise and texture strength, geometry and microtext toggles, all gated by Flatten.
- Copy: random Unicode/digits/letters/custom warning replacement and an independent text-layout perturbation toggle; both require Flatten. Custom warning details expand only for that mode.
- Hidden text: multiple selectable built-in templates and an independent custom prompt field; enabled text is inserted invisibly on every page.
- Copyright: author, organization and copyright metadata; independent printing/copying/modification/annotation/form-filling permission checkboxes. Restrictions are reader-dependent and bypassable.
- Output is automatic: the original remains untouched and the generated file uses the `_<configuration name>.pdf` suffix in the source directory.

Configurations are selectable alternative settings snapshots. Editing updates that configuration; no multi-slot processing chain is implied.

## Processing States

Represent empty, file selected, validating, processing, cancelling, completed and error states. Home renders a local input preview and selected-file summary. During work, show progress and switch the Blend action to Cancel. Disable conflicting commands while processing. Completion displays the actual generated filenames. Errors use localized plain language without raw stack traces or document contents.

## Accessibility and Responsiveness

Support keyboard access for import, selectors, settings, and the primary action. Provide accessible names for controls and meaningful focus order. Keep controls stable in size and labels from clipping across supported text lengths and Windows scaling settings. Do not block the UI thread during rendering, conversion, or file writing.

The WPF process is Per-Monitor V2 DPI aware. Windows scaling from 100% through 300%, including moving a window between monitors with different scales, must preserve device-independent layout dimensions and trigger a visual re-measure. Images use high-quality bitmap scaling and must not be replaced with low-resolution runtime copies.

## Configuration Cards

The Configuration page shows five fixed 72 px Home blend slots followed by a separator and a five-column compact configuration grid. Empty slots center the Add icon above the level-specific drop label. Occupied slots use one solid rounded border and show the configuration icon, name, short ID and take-off action.

Configuration cards are fixed at 72 px high. The current small-card layout has a 28 px solid colored circle with a white WPF-UI glyph at the upper left, a circular action at the upper right, and a footer with the name at the left and short ID pill at the right. Preserve circular configuration icons to match preset cards and color choices. These cards do not show feature summaries or intensity labels. Configurations already in slots use 0.52 opacity and a checkmark; their list cards cannot be dragged again. Other cards retain their menu/lock action, while occupied slots retain the remove action. Menus use WPF-UI MenuItem entries with an explicit PlacementTarget below the clicked button.

New configuration, preset selection and editing are nested pages under BreadcrumbBar. The creation flow has no ContentDialog. A locked configuration disables edit and delete while leaving copy/unlock available in its menu. Schema 13 retains ShortId, ColorKey and IconKey and migrates older schema 11/12 settings and slots without resetting preferences.

## PDF Feature Controls
All switches default off; name and at least one feature are required for a new custom config. Width and paper normalization are mutually exclusive. Width offers presets and Custom mm; page size fits centered into standard paper. Save/reopen retains preset, mm, DPI, quality, angle/text and every feature toggle.

Keep existing section/card layout and animations. Copy replacement and text-layout perturbation require Flatten and warn about copying/search/accessibility. Permissions operate without Flatten and warn about bypassability. Hidden templates and custom prompt are separate opt-in features. Custom prompt and warning text are multiline and bounded to 4000 characters. GAN has no current preset or editor control and is rejected by model validation.

Localized model and processing errors explain invalid dependencies, malformed/password-protected/signed files, missing fonts, oversized pages, memory and filesystem errors. Never show extracted text or raw stack traces. Quality Lossless means PNG encoding, not vector preservation.

## v1.2.0 additions

Copy replacement adds alphanumeric, ASCII symbols, common Han and custom random pools. Custom pools deduplicate to 2-64 printable BMP characters with font/embedding preflight; letter replacement adds mixed/upper/lower casing. New modes have the same intensity weight (6) as digits/letters and require flattening/source letters.

Seven hidden-text templates retain four legacy IDs and add `summary-refusal`, `no-training` and `attribution`. Chinese/English/bilingual template language is persisted independently of UI language. `HiddenTextComposer` supplies both preview and PDF output; the existing bilingual notice is unchanged and custom text is never translated. Insertion supports every-page start/end/both, once per boundary, default start. Templates are experimental guidance or usage declarations, not guaranteed AI resistance.

Nullable watermark opacity (1-50 percent) and font size (4-72 pt upper bound, fitted smaller for long text) preserve legacy automatic behavior when unset. Schema remains 13, migrations from 11/12 and fourteen presets remain unchanged. Cards and five-slot layout are unchanged. See [the v1.2.0 verification record](docs/v120-verification.md) and [manual AI protocol](docs/ai-reading-evaluation.md).
