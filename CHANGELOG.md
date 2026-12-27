## 2026-12-26 - Compact Overview and setup (2.0.0.23)

- **Updated Overview.** Server info bar controls and their preview sit beside capture status on wide windows, and stack when space is limited.
- **Updated Setup Wizard.** Choices share space when available. Navigation stays visible as the choices scroll in a short window.

## 2026-12-04 - DTR commands (2.0.0.21)

- **Added DTR commands.** Use `/krangler dtron` or `/krangler dtroff` to show or hide this plugin's server info bar entry.

2026-11-28 - 2.0.0.19 - Backdrop resource cleanup

- **Fixed backdrop cleanup.** Krangler releases its backdrop while interface fonts load or fail to load.

2026-11-28 - 2.0.0.18 - Shared UI update

- Use the finalized AethertekUI 0.3.7 release for on-demand fonts and backdrops.

2026-11-27 - 2.0.0.17 - Lower interface memory

- Load Krangler's font atlas when its windows open and release it when they close.
- Keep backdrop renderers and UI sound resources scoped to the features that use them.

2026-11-22 - 2.0.0.16 - Portable interface fonts

- **Updated interface fonts.** Dalamud loads bundled fonts on Windows and Wine.

2026-11-12 - 2.0.0.15 - Highlight contrast

- Add a saved Highlight contrast control in Appearance and the Colour menu, defaulting to 50%, with translated captions and help.

2026-11-09 - 2.0.0.14 - Shared UI library update

- Update shared text controls and glass rendering to the reviewed AethertekUI 0.3.1 baseline.
- The shared-library rollout to other existing plugins is in progress.

2026-10-29 - Shared appearance and Glasswork backgrounds (2.0.0.13)

- Add native styling and movement/resize lock controls to titlebars, Settings and /kr or /krangler commands: style [on|off], lock and unlock. Preserve privacy leases, native identities, storage, fonts and opacity/fade.
- Use shared Glasswork only on structural backgrounds, with independent style blur choices and 75% Frost initially enabled for Glassmorphism. Add Waves, all three Lights effects, Image mode and a native image picker. Screenshot pause starts off and is available in Colour and Transparency.
- Ship the adapter Glasswork DLLs and MIT notice. Isolated checks remain separate from game/GPU, detached-window and screenshot acceptance.

2026-10-26 - 2.0.0.12 - Approved material styles and colour controls

- Add Glassmorphism, Spatial and Cyberpunk across Main, Setup, appearance popups and font status while retaining Auto, Picker and LCARS. Preserve native controls, IDs, drafts, title actions and the seven existing font roles.
- Add independent material palettes, LCARS Background and three bar colours, individual/current-palette resets, and Glass animation, numeric speed and three separately editable wave colours. Keep wave choices editable with animation off and save through the existing configuration.
- Translate the new controls in all fifteen catalogs and pin CI to the published AethertekUI revision used by the integration.

2026-10-23 - LCARS appearance (unreleased)

- Add LCARS after Auto and Picker, with segmented Main/Setup headers, framed overview panels, readable selected navigation, outlined native actions and blue checkboxes. Retain all eight pages, rule drafts and wizard gates.
- Add default-muted UI tones shared by Appearance and the titlebar speaker, with owned playback cleanup and one preview cue. Preserve Picker values and existing save behavior; translate the new controls in all fifteen catalogs.
- Pin the consumer workflow to the published AethertekUI baseline. Keep the current plugin version unchanged.

2026-10-20 - Independent UI colours

- Add Auto (default) and Picker in Colour and Settings, with independent Background, Controls and Text choices. Preserve the existing automatic palette, saved manual choices, native controls and unrelated settings. Translate the editor in every supported language.

2026-10-15 - Randomized identities and appearances (I569/I570)

- Default randomized mode refreshes generated names, worlds, titles, FC tags and random appearances when activated or changing areas, and keeps them stable between those events. Names settings retains selectable legacy deterministic results; explicit names, rules and fixed presets retain their choices.
- Restore existing name surfaces and original looks before changing the transient selection seed. No identity seed is saved; translate the single control and help in all supported languages.

2026-10-11 - Native titlebar status (I536)

- Show effective privacy enablement and name/chat states in native main and setup titles. Keep concise state and available numeric progress when detailed wording is off; hover retains full details.
- Add saved Show titlebar status and Detailed titlebar status controls in Appearance, both enabled by default. Preserve native window identities, geometry and title actions.
- Use the packaged plugin icon in settings and auxiliary titlebars. Translate the new controls and status labels in every supported language.

2026-10-11 - Native titlebar appearance shortcuts (I532)

- Add Language, Compact, Transparency and Colour to applicable native window titlebars through AethertekUI. Reuse current editors and save routes, retain main visibility preferences and grouped Settings, remove the moved body shortcuts and their unused spacing, and preserve existing action order, title clipping, motion, opacity and release versions.

2026-10-10 - Compact defaults and main appearance controls (I521)

- Apply Compact on once, with main Compact and Transparency controls hidden. Keep density, transparency and independent visibility choices in Appearance settings; preserve later choices, opacity, automation and unknown saved fields. Advance the release from 2.0.0.4 to 2.0.0.5.

2026-10-09 - Tight compact list grids (I503/I509)


- Use adjacent compact rows in player identity rules, retaining rule editors, row actions, column identities and scrolling.

2026-10-09 - Separate XA Slave log-tools shortcut (I512)

- Add Open XA Slave log tools beside the existing manual support exporter when XA Slave is loaded. The new action opens Utility > XA Mods only; preserve the Copy / ZIP button, its handler and cap warning. No automatic cleanup, provider loading or settings changes.

2026-10-09 - Manual Dalamud support log export (I506)

- Add Copy / ZIP Dalamud log and Open Export Folder to the existing settings/support interface. At 100 MiB or above, warn that logging may have stopped and recent activity may be missing; require another explicit click to export. Exports stay local and can be shared or removed manually. Preserve saved settings and release versions.

2026-10-08 - GitHub Actions shared-library repair

- Build against published AethertekUI main so current shared APIs are available. Retain repository-specific read-only SSH deploy keys, which do not expire, and disabled credential persistence. Publish library APIs before consumer changes.

2026-10-07 - Packaged image branding and operator guidance (I500/I497/I499)

- Use the existing packaged icon in Main branding/titlebars with aspect-ratio fitting and a stable reserved box. Preserve native titlebar controls, saved geometry, motion and complete-window opacity.
- Refresh concise README guidance for appearance, focus fade, titlebar shortcuts and this plugin's existing setup/automation controls.
- Probe the optional Hindi menu caption once per existing font generation. Disable only that choice with an ASCII caption when unavailable; retain selected-catalog checks and show explicit ASCII Hindi failure status with a saved Use English action (I499).

# Krangler Changelog

## Unreleased - Button sizing (I491)

- Use font-aware Toolbar sizing for ordinary buttons and reduce Setup Wizard and icon-guide action heights to their full text/icon content. Preserve fonts, native IDs/actions, requested widths and small/dense controls.
- Current Debug/x64 compilation passes. Final actual-product native checks pass 9329 assertions across 16 focused scenes and 96 pointer activations, with integer exit 0 in all 1 routes. Coverage uses English/Hindi captions, original exercised font roles, both densities, 100/150 percent scale and enlarged text; game/GPU acceptance remains separate.

## Unreleased - CJK atlas construction

- Request a 4096 x 4096 managed atlas and merge one bundled Noto CJK face per font role for the selected language, including Simplified and Traditional Chinese aliases. Preserve existing font sizes, glyph ranges, Windows and symbol fonts, and font lifecycle.

## Unreleased - Native titlebar shortcuts

- Add Appearance, Open Setup Wizard and the existing master toggle to the native titlebar. Retain all body controls, disable-time cache cleanup, native identities and the non-collapsible window flag. Reserve native icon space when repainting the translated title.

## Unreleased - Quiet party-list scanning

- Remove routine party-list scan, mapping and replacement diagnostics and their unused tracking fields. Preserve the one-second scan cadence, text-node matching and replacement behavior, genuine errors and other lifecycle messages.

## Unreleased - GitHub Actions dependency alignment

- Pin the existing AethertekUI Actions checkout to published revision `6c193cf06ac67f954c549cafc2033ac0efdd630a`, which includes the Hindi text host and renderer. This fixes missing-text-API compilation after a consumer is published before its library; local workflow validation and hosted build results are separate.

## Unreleased - Hindi UI text

- Append Hindi after the fourteen existing language choices with all 239 catalog entries translated, including displayed authored service and diagnostic templates. Shape Devanagari through a consumer-owned text host across the complete main/setup/font-status lifecycle, retaining native glyph checks for other scripts and original font-role heights.
- Route measurement, custom captions, tooltips and single-line editing together through the shared text bridge. Preserve native IDs, raw preset names and values, configuration/plugin versions and runtime actions. Game-rendered DTR/SeString text remains outside the ImGui shaping bridge; no actual multiline editor is used by the current windows.
- Current-source Debug x64 compilation passes without warnings or errors. The focused HelloFellowHuman/Krangler probe passes 2,751 assertions, verifying exact current library/resource bytes, native identities/actions, Hindi input height and upload-failure restoration. Game, GPU, managed-host and IME acceptance remain separate.

## Unreleased - Window appearance and transparency

- Add the Window appearance settings section with retained colour, compact and language controls, independent main-window visibility preferences, and a main transparency switch. Save opacity/fade preferences through the existing configuration: 100% normal, automatic 50% after ten unfocused seconds by default; clamp opacity to 10 to 100% and delay to nonnegative values. Apply opacity once after native End and motion restoration for each window tree, including chrome, owned content and images. Build/configuration checks and game acceptance remain separate.


## 2026-10-05 - Rounded window chrome and native minimize (source adoption)

- Adopt rounded chrome for Main and SetupWizard while retaining both windows' NoCollapse; add animated native minimize/restore only to the font status window. Preserve control identities, layout, saved geometry and actions.
- Compilation, native interaction and game acceptance for this source adoption remain pending verification.

## 2026-10-03 - UI adoption (local-only, unpublished)

- Add Vietnamese, Brazilian Portuguese, Indonesian, Polish and Turkish through the existing keyed resources and appearance preferences. Preserve the original nine language choices and order, raw names and values, native control identities, runtime behavior and configuration version.
- Verify all fourteen embedded catalogs and actual translation helpers, a clean Debug x64 build, and seven-role glyph coverage plus native selection/save/restore for the five additions in regular and compact density at scales 1 and 1.5. Managed-atlas readiness, full-window visuals and game acceptance remain pending.
- Preserve empty and numbered service arguments, formatted values and leading zeroes during localization; typed UI values keep selected-culture formatting.
- Keep custom self names, imported preset names, source tokens, paths and exception details opaque; translate authored follower reasons and diagnostic booleans by their source/template positions.
- Show the unchanged assembly version in the main native title, measure sidebar labels and complete DTR editor groups, and retain readable field minima with pane scrolling. Native inputs retain their original IDs and omitted-step behavior.
- Implemented the approved regular/compact sidebar and Overview panels, with retained native control identities and the existing three-step setup draft/apply behavior.
- Stabilize the retained setup wizard's native auto-fit width and reserve the full fractional final-button extent. Native navigation ink and IDs, short-viewport scrolling, draft-only editing, Cancel and fresh-draft reopening are verified across all fourteen locales in regular/compact density at scales 1 and 1.5; managed-host and game acceptance remain pending.
- Added shared compact, accent and language preferences through the existing save path, managed Segoe UI weights with host CJK/symbol coverage, and relative decorative colour roles. Safety gates and semantic status colours remain independent.
- Completed nine embedded language resource sets, including setup text, tooltips and follower status messages. Imported names, command tokens and runtime logs retain their original values.
- Arranged enabled/disabled DTR icon controls and the guide link horizontally, with wrapping at narrower widths; retained the native icon, code, mode and guide control identities. Long translated controls and Amongus replacement rows adapt to available space.
- Added the local AethertekUI reference and artifact payload without changing version 1.1.0.2 or configuration version 2. Debug/Release compilation and local packaging are verified; host font readiness, live interactions and game visual acceptance remain pending.


## 2026-10-02 - Build and release repair

- Pin GitHub builds to SDK 10.0.201 and pass the downloaded Dalamud library path. Restore and build plugin projects with matching configuration, platform and runtime; stop on restore failure.
- Keep build tokens read-only and release writes in a separate job. Use packaged manifest versions for untagged releases.
- Local launchers build the plugin directly in the pinned environment and return its exit status.

## Unreleased

- Build only the plugin project in GitHub Actions so test and regression projects do not block production artifacts.

- Added runtime-only DAD privacy lease IPC that temporarily forces name and chat krangling to include self, with exact-token ownership, status, stale-owner replacement, and no configuration changes.
- Added a first-run, reopenable three-step setup wizard for core privacy, self-display, and DTR choices.
- Added configuration v2 and the 32-row `Racism` tab for exact race/clan/gender Hide or Replace rules, including deterministic sanitation and self opt-out.
- Added local actor/nameplate suppression with owned restoration, plus rule-aware nameplate, party-list, target, focus-target, and identity-last appearance replacement hooks.
- Rewrote the README, manifests, and Aethertek copy around Krangler's current local-only features and limitations; Glamourer is no longer listed as a requirement.

## v0.0.0.1 — 2026-03-23

### Initial Release
- **Plugin structure**: Full Dalamud plugin with csproj, solution, manifest, icon
- **Krangle Names**: Nameplate text replacement for all visible player characters using exercise-word randomization
- **DTR Bar**: Click-to-toggle enable/disable with text/icon/icon+text modes
- **Main Window**: Full UI with master toggle, per-feature checkboxes, Glamourer status display
- **Ko-fi integration**: Donation button in upper right of main window
- **KrangleService**: Stable hash-based name randomization with caching (from VERMAXION pattern)
- **AppearanceService**: Race/gender/appearance randomization data generation (stub for Phase 2)
- **GlamourerIPC**: Glamourer availability detection with 5-second cache (stub for Phase 2)
- **Commands**: `/krangler` to open UI, `/kr [on|off]` to toggle
- **Configuration**: Persistent settings for all toggles and DTR bar options
- **Documentation**: README, how-to-import-plugins.md, project plan, knowledge base
