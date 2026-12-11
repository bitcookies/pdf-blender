# Design
## Context
Existing Core/Pdf/App layers and schema 13 are retained. See proposal.md.
## Goals / Non-Goals
Add controls within existing feature rows. No new algorithms for vision resistance, dependencies, network access, preset or card redesign.
## Decisions
Append enum values; missing JSON fields retain legacy defaults. Settings equality/hash and editor snapshots include every field. Shared Core text composition drives preview and invisible PDF output. New custom pools are BMP printable characters, deduplicated to 2-64, with font preflight; built-in Han characters are a fixed common-character pool. Nullable watermark parameters preserve legacy auto values. Insert hidden content once at each chosen boundary per page.
## Risks / Trade-offs
AI may ignore instructions or read images; only local structure/pixel claims are gates. Glyph embedding restrictions fail explicitly. New enum values are not a promise of downgrade compatibility.
## Migration Plan
Keep schema 13 and schema 11/12 migrations, old enum values and fourteen presets unchanged. Version 1.2.0/1.2.0.0; preserve Store identity. Manual AI experiments use synthetic samples only.
