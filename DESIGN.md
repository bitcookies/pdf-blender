# PDF Blender Design Overview

Status: v1.2.0 implementation baseline
Detailed requirements: `SPEC.md`  
Architecture boundaries: `ARCHITECTURE.md`  
Interface and localization: `INTERFACE.md`

## Product Direction

PDF Blender helps authors publish documents that remain readable to everyone while making direct copying, OCR-based reuse, and image extraction less convenient. It is not a DRM or encryption product, and it must never promise that copying is impossible. Readability and accurate rendering take priority over resistance to automated reuse.

The product uses a hands-on Blender metaphor: users add configurations to five slots, select one on Home, and blend PDFs with its settings. Presets are optional starting points copied into editable configurations. Slots are alternatives, not processing stages or security levels. The application should feel like a focused Windows utility with a recognizable identity.

## Product Shape

The home screen is a compact single-window tool. It centers the PDF drop/browse action and keeps the recurring path short: select a file, select a Blend level, then blend. Theme and language are software settings, not home-screen workflow controls. Detailed processing options live in Configuration; Settings contains theme, language, notification, storage, and runtime preferences.

## Visual System

The shared font family is Segoe UI with Microsoft YaHei UI, Microsoft YaHei and Noto Sans SC fallbacks. Keep the type scale compact: 24 px for page titles, 13–14 px for body controls, and 11–12 px for supporting text. Use an 8/12/16/24 spacing rhythm, restrained corner radii and thin borders. Configuration icons use solid colored circles with white glyphs, consistent with the preset page and circular color choices. Light mode uses a neutral light-gray background with white surfaces; dark mode uses deep gray surfaces with readable contrast. The coral accent is derived from the logo and remains a focused action color.

Use small translucent surfaces only where they improve hierarchy. Do not rely on continuous blur or custom window chrome. The WPF-UI `FluentWindow` and `TitleBar` provide the shell controls while retaining standard Windows behavior for high-DPI sizing, resizing, and accessibility.

The application runs as a Per-Monitor V2 aware WPF process. Layout remains in device-independent pixels, uses layout rounding and device-pixel snapping, and refreshes the visual tree when a window moves between monitors or the display scale changes. Raster assets use high-quality bitmap scaling; source assets should be supplied at a size that remains sharp at 200% and 300% scale.

## Home Layout

The main window is 820×600 with a 760×540 minimum. It uses WPF-UI `NavigationView` in `LeftFluent` mode, fixed to a 74 px rail with no pane expansion. Home and Configuration occupy the main group; Settings occupies the footer group. The title bar and rail share a shell surface (`#F3F3F3` light, `#1F1F1F` dark); the content surface uses `#F9F9F9` light / `#272727` dark and has a 12 px top-left radius with square remaining corners. Cards use `#FDFDFD` light / `#323232` dark. Home contains a bordered PDF drop/browse surface with local preview and file summary, a five-slot Blend rail, a Configuration shortcut, and processing feedback. The Blend action becomes Cancel during processing. Output is automatic beside the source; theme and language controls live in Settings.

## Blend Level Rail

`BlendLevelRail` is a data-driven WPF control backed by a snapped `Slider` with five fixed positions. Each occupied position displays its configuration identity; empty positions are unavailable and skipped during selection. It supports mouse and keyboard selection, an edit request and localized intensity information. First run has five empty positions and requires an explicitly added configuration before processing.

## Settings and Preferences

Settings contains System/Light/Dark appearance, System/English/Simplified Chinese language, a storage-folder shortcut, Allow multiple instances (off by default), in-app notifications, notification sound selection/preview and optional Windows completion notifications. In-app notifications and sound default on; Windows notifications default off. A per-user mutex enforces the single-instance startup policy. Configuration cards own their feature values. Preferences and configurations are stored separately under the roaming AppData folder named PDF Blender; malformed or out-of-range values fall back to safe defaults.

The preset catalog contains nine functional and five common presets documented in SPEC.md. A copied preset is an ordinary editable configuration with its own identity and settings. GAN is absent from the current preset catalog and its model flag is rejected by validation.

The application uses the pinned `WPF-UI` 4.3.0 package for Fluent controls, themes, and icons. PDF processing remains in the existing Core/Pdf projects; the UI dependency does not alter output or protection semantics.

## Interaction Patterns

The shell follows the Microsoft Store compact navigation pattern using WPF-UI `NavigationView` and the neutral light/dark palette. PDF Blender uses a coral/red accent derived from its logo. A scoped WPF-UI item template provides consistent four-corner hover and active surfaces plus the red selection indicator; navigation state is driven by `SelectionChanged` rather than visual-tree inspection. Pages fade in with a short vertical translation, while WPF-UI owns buttons, cards, dialogs, and snackbars. Transitions respect Windows client-area animation and render-tier settings.

Processing feedback appears in the page status area and in a right-aligned stack of up to three Toast notifications. Toasts support information, success, warning, error, and progress states without logging document content.

## Content Width and Page Geometry

Normalize Content Width makes visual content the selected width and derives its height from the original aspect ratio. A 1000-by-210 drawing can become 210-by-44.1 while a 210-by-297 page stays 210-by-297. This must not force A4, equal page heights, crop, or stretch. Content width is distinct from the physical PDF page size; the UI and output model must preserve that distinction.

## Processing Design

Processing chooses a native PDF editing path unless Flatten is explicitly enabled. Native layout and watermarks preserve page content objects. Flatten renders and rebuilds pages as images, optionally adding copy layers and image effects. Its effective DPI is reduced when needed to keep source and output within the per-page pixel budget, while preserving physical dimensions. Readability remains the priority. Processing is local, asynchronous, cancellable, reports progress, and removes temporary output on failure or cancellation. Source files and existing outputs are never overwritten.

`PDFBlender.Pdf` uses PDFsharp 6.2.4 for PDF writing/editing, PdfPig 0.1.16 for explicit copy-layer character positions, and PDFtoImage 5.4.0/PDFium/SkiaSharp for local rendering. See ARCHITECTURE.md for font handling and cancellation limits. Settings contains the collapsible About section with product version, links, license, feedback and developer information. Real-document quality validation remains a release gate. External research material is not included in the source tree or release package.

## Deferred Direction

GAN/adversarial neural processing, keyed watermarking, secret management, cloud processing and guaranteed copying/extraction prevention remain outside the current implementation. Copy replacement, independent text-layout perturbation, advisory permissions, reusable configurations, batch processing, conservative image effects and hidden prompt text are implemented. Hidden text cannot force arbitrary AI systems to comply and must never be marketed as doing so.

## Store and Operations

The sole release channel is Microsoft Store, packaged as MSIX with the reserved identity recorded in `SPEC.md`. Store delivery handles application updates. A portable build is for development/testing only. The WPF shell should start promptly and defer heavy PDF initialization until required. The UI supports system/light/dark themes and Simplified Chinese/English. WPF's mature .NET desktop stack avoids a Windows App SDK runtime dependency; use HWND interop only behind isolated adapters where necessary because hosted controls have airspace constraints.

## Configuration Cards and Editing

The Configuration page is ordered as five fixed Home blend slots, a separator, and one "Blend configurations" section. Slots and list cards are 72 px high. Empty slots show a centered Add icon above a slot-specific drop label. Occupied cards retain their existing layout: a 28 px solid colored circular icon at the upper left, a circular action at the upper right, and a footer with the name on the left and short ID pill on the right. No feature summary or intensity label is shown inside these small cards.

The list uses five compact columns. Configurations already in slots are dimmed and show a checkmark; they cannot be dragged again from the list. Other cards expose a menu (or lock icon for a locked configuration). Slots expose a remove action. Dragging preserves slot replacement behavior and uses a short opacity/scale animation. Preset selection uses larger two-column cards with circular icons, descriptions, intensity pills and Add buttons.

Feature rows use progressive disclosure in the nested editor page. A disabled feature remains compact; enabling it reveals only its own details. A locked configuration cannot be edited or deleted.

Configuration metadata includes ShortId, ColorKey and IconKey. Schema 13 migrates schema 11/12 configurations and slot assignments rather than clearing them; see ARCHITECTURE.md for migration and fallback behavior. Creation, preset selection and editing use nested pages with BreadcrumbBar; delete confirmation remains a ContentDialog.
