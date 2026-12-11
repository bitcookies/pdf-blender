# v1.2.0 implementation verification

## Scope and compatibility

Four additional copy modes, letter casing, seven optional hidden templates, template language, page-boundary placement, shared preview and optional watermark opacity/font size. Schema 13 and schema 11/12 migrations are retained. Fourteen preset definitions, small configuration cards, five slots, README files and runtime dependencies are unchanged.

## Completed local checks

- Release solution build succeeded. Existing NU1902/NU1903 advisories for transitive System.Security.Cryptography.Pkcs 8.0.1 remain; no dependency versions were changed.
- Release regression suite: 78 passed, zero failed/skipped. Coverage includes new character pools, casing, pixel equality, geometry, extraction, hidden content boundaries and watermark output changes, in addition to existing cancellation/collision/large-page regressions.
- Isolated WPF editor sessions rendered English/Chinese in light/dark appearance at minimum content width. All new settings and multiple selected template IDs survived editor save, and the preview equaled the shared content composer. No real AppData configurations were read or written by this harness.
- Six synthetic variants were generated using the standalone local tool; see [the manual AI protocol](ai-reading-evaluation.md). No cloud upload or AI-effectiveness evaluation was performed.
- Configuration card source and README files were checked against the original checkout and remain unchanged.

## Release gates

Multi-architecture static packaging and x64 installed-app smoke results are recorded after the final package build below. A successful static check or isolated editor harness does not certify installed-app behavior, manual external-reader copying, WACK, or execution on x86/ARM64 hardware.

## Package checks before the notification icon follow-up

- Final Store upload: publish/installer/PDFBlender.Package_1.2.0.0_x86_x64_ARM64_bundle.msixupload, 327786932 bytes.
- SHA-256: 762888DF38E7346B79DFC86E94759B4CCCF00B9F87273AAB730EB45DB46ECFD6.
- Final mode 2 static verifier passed for x86, x64 and ARM64: identity/version, resources, licenses, assets, SHA-256 blocks, native PE architectures and matching symbols.
- Final x64 local-test package passed SignTool signing and trust verification: publish/local-test/PDFBlender.Package_1.2.0.0_x64_LocalTest.msix. Portable output is publish/portable.
- Isolated schema 11/12 migration and schema 13 normalization checks preserved configuration identities, metadata, selected configuration and slots. No real AppData files were accessed by these checks.
- Installed x64 smoke is NOT completed: this PowerShell 7 environment cannot load the Appx deployment module (Operation is not supported on this platform, 0x80131539). No Windows PowerShell 5 workaround or removal/reset of the existing app/configurations was used. WACK and cloud/manual AI trials were not performed.

## Remaining installed-app smoke

Close any running app, open the signed local-test MSIX in Windows App Installer and choose Install/Update. Do not uninstall or clear configurations to force replacement. Verify existing configurations/slots survive; save/reopen all new parameters; process the synthetic PDFs; test cancellation and batch outputs; check Chinese/English and light/dark appearance, then restart and verify persistence. Record the result before treating the release gate as passed.

## Notification follow-up and pre-commit review

The notification icon was reduced from 20 to 16 with an 18-pixel layout box aligned to the title row. Five notification kinds were rendered and checked in light/dark appearance; icon/title centers and title/message/progress left edges aligned. The application built successfully and the portable output was refreshed. The user subsequently reported local testing passed; the tested distribution was not specified, so this does not establish the outstanding installed-MSIX smoke gate.

The Store and signed local-test packages above predate this notification-only change. Their hashes remain evidence for those artifacts; rebuild packages before submitting the latest source. The full pre-commit Release regression run passed all 78 tests with zero failures/skips. Existing transitive dependency advisories remain unchanged. No cloud AI evaluation, installation, WACK or package publishing was performed during this review.
