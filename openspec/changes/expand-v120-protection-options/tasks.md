# Tasks
## 1. Implementation
- [x] 1.1 Implement compatible settings, copy pools, hidden composition and watermark parameters; verify new regression tests and update current documentation.
- [x] 1.2 Extend existing editor with localized controls and shared preview; verify save/reopen and light/dark Chinese/English rendering without card changes.
## 2. Release validation
- [x] 2.1 Update version to 1.2.0, prepare six synthetic AI samples and manual protocol, and pass Release regression/build checks.
- [ ] 2.2 Build and statically verify multi-architecture MSIX and complete x64 installed-app smoke.

Release evidence: docs/v120-verification.md. Final three-architecture static checks, signed x64 trust checks and portable publish passed. The final task remains unchecked because installed-app smoke could not run: PowerShell 7 cannot load the Appx deployment module (0x80131539). No existing app/configuration was removed or reset. The signed test MSIX is available for the remaining manual installed-app check; do not archive as release-complete yet.

Pre-commit follow-up: the user reported local testing passed after the notification icon adjustment. All 78 Release regressions passed again. The portable output includes the notification adjustment; the previously verified MSIX artifacts do not, and must be rebuilt before submission. The installed-MSIX gate remains unverified because the user's tested distribution was not specified.
