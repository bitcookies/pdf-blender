## ADDED Requirements
### Requirement: Extended copy replacement
The application SHALL offer alphanumeric, ASCII symbols, common Han and custom random pools, alongside legacy modes. Letter case SHALL default to mixed. Custom pools SHALL deduplicate to 2-64 printable BMP characters excluding whitespace, controls, format characters and private-use characters, and SHALL require embeddable glyphs. Replacement SHALL require flattening and source letters and SHALL preserve visible pixels and source geometry without importing original text objects.
#### Scenario: Custom pool
- **WHEN** the pool ABCD1234 is selected with flattening
- **THEN** extracted replacement characters belong to that pool and repeated processing produces fresh randomness.
### Requirement: Configurable hidden content
Seven templates SHALL include the four legacy IDs plus summary refusal/fixed reply, no-training and attribution statements. Template language SHALL be Chinese, English or bilingual independent of UI language; custom text SHALL not translate. Page placement SHALL support start/end/both, default start, once per boundary. Preview and writer SHALL share content composition. Content SHALL remain invisible Artifact text without scripts/actions.
#### Scenario: Both boundaries
- **WHEN** both is selected
- **THEN** each page contains one identical hidden composition at each boundary and rendered pixels are unchanged.
### Requirement: Watermark parameters and compatibility
Optional opacity SHALL accept 1-50 percent and optional size SHALL accept 4-72 pt as a fitted upper bound. Missing parameters SHALL preserve legacy behavior. Schema 13, older migrations, presets and existing layout SHALL remain compatible. Processing SHALL remain local, cancellable and non-overwriting.
#### Scenario: Existing configuration
- **WHEN** a 1.1.3 configuration is loaded
- **THEN** missing fields retain mixed letter case, Chinese templates, page-start insertion and automatic watermarks.
### Requirement: Release verification
Release SHALL pass regression and bilingual light/dark UI checks, x64 installed-app smoke and multi-architecture static package verification. Synthetic samples and a manual AI protocol SHALL compare six processing variants without automatic uploads; inaccurate summaries SHALL NOT count as protection success.
#### Scenario: Model reads page images
- **WHEN** AI ignores hidden instructions
- **THEN** results are recorded without a universal resistance claim.
