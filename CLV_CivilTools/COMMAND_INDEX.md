## 2026-11-18 - Pipe stake check report
- UFLS-PIPE-STAKE-REPORT | Q1 > TOP CHECK > PIPE STAKE REPORT | Select check labels or their source points and export Excel.

## 2026-11-18 - Pipe stake label catalog-read protection and prompt order
- Workstation point selection succeeds, then measurement reports Part Family is invalid. Remove the direct dependency on the optional family display getter; guard family/description/size/name metadata and native wall-thickness reads.
- Material uses a recognized family first, then readable description/size text; unavailable metadata stays UNKNOWN. Required geometry reads still stop with field-specific native errors. No catalog repair or guessed geometry/thickness.
- Reorder initial prompts to pipe, alignment, point, text height, label location; Height defers until the next valid point. Remove the duplicate printed keyword list.
- Added regressions for throwing getters, missing thickness, metadata fallback/precedence and required-field diagnostics. Current production-linked tests passed 43/43; targeted native-reference compilation passed. The reported Civil drawing still needs a native retest.

## 2026-11-18 - Pipe information labels at staking check shots
- Add UFLS-PIPE-STAKE-LABEL under Q1 CHECK > INFO and TOP CHECK > LABEL, plus UFLS-PIPE-STAKE-REFRESH under TOP CHECK.
- Repeated COGO-label/marker, exact-number, AutoCAD POINT or location picks place MText with pipe name, native size/material, invert/outside top/wall and shot offset. No slope or start/end invert fields.
- Optional Civil alignment stationing is evaluated at the projected pipe location and formatted with station equations. Without alignment, explicitly show distance from pipe start. Offset remains shot-to-pipe centerline.
- Actual finite-arc projection supports curved pipes; endpoint clamps remain explicit warnings/distances. Native feet/inches reporting avoids the old dimension magnitude heuristics, and missing wall never becomes a zero-thickness roof.
- Snapshot metadata supports explicit refresh while retaining label placement/style/height; drawing fingerprint and source handles guard copied/deleted/missing sources. Source points/networks are read only.
- Existing info/comparison calculations and top-check table formats remain unchanged. See Docs/PIPE_STAKE_LABELS.md.
- All 33 production-linked math/format checks passed. Targeted native-reference compilation passed with an unchanged LayerStandards signature stub; full solution build and live Civil acceptance remain workstation checks.

## 2026-11-17 - Separate storm structure plan catalog
- Add SDINFO / SDIMPORT / SDADD / SDEDIT / SDINSERT / SDAPPLY / SDREFRESH / SDEXPORT and a STORM PLAN DATA button under UFLS Adjust.
- Separate storm JSON schema, DWG catalog, block snapshots, layer and pipe-end metadata; existing sewer files and commands remain unchanged.
- Support SDMH/SDDI identity (same number allowed across types), consultant source labels, round/rectangular dimensions, inlet opening length, source TC/TG elevations, review holds and manual entry.
- Preserve the existing network preview/matching/rollback behavior. Circular parts retain exact numeric/family resolution. Matching rectangular RCB pipes retain native parts; mismatched box dimensions stop. Rectangular inlet structure parts require manual sizing.
- Do not assign TC as rim/grate or apply unresolved holds/unknown top values. See Docs/STORM_STRUCTURE_INFO.md for schema, limitations and acceptance checks.
- Targeted Autodesk-reference compilation and independent input-data QA passed. Full solution build and native UI/network acceptance remain workstation tests. Project extraction files are delivered separately, not committed to the public source repository.

## 2026-11-16 - Aerial R8: retain the view through DMUI wrapper commands
- R7 workstation trace confirms DMUI_MAPREGISTERCMDSCMD continued, but DMUI_ZOOMEXTENTSCMD immediately canceled the session before the visible ZOOM Extents. Input release remained False.
- Replace the single registration-command allowance with an ordinal DMUI_ prefix allowance during this one import's bounded view guard. Both observed Map wrapper commands and other wrappers in that family now mark deferred activity rather than disposing the session.
- Preserve input release, other-command cancellation, drawing/new-load cancellation, the five-second minimum watch, two-second quiet interval and 60-second deadline. Folder/replacement/draw-order code is unchanged.
- Marker: [AERIAL-R8]. Retest with no input until settled; both DMUI commands should be logged as deferred activity, followed by the original site view. Then verify normal user pan/zoom, date replacement, and Map Base ordering.
- Targeted Autodesk-reference compilation passed. Full solution and live Civil 3D acceptance remain workstation checks; no native zoom pass is claimed.

## 2026-11-16 - Aerial R7: keep restoration through Map command registration
- Mark's R6 transcript explicitly records end=canceled by command DMUI_MAPREGISTERCMDSCMD before _ZOOM / _EXTENTS, with view-released=False. The command allowlist incorrectly ended the bounded view guard during Map's deferred registration step.
- Add that exact observed registration command to deferred native activity. It now logs the command and resets the quiet interval, preserving restoration through the following zoom/task-pane commands.
- Retain R6's five-second minimum watch, two-second quiet verification, input release, document/new-load cancellation and deadline. Grouping/replacement/draw-order code is unchanged.
- Runtime marker is [AERIAL-R7]. Retest without input until settled: registration must be logged as deferred command activity, not cancellation, followed by original-view restoration after ZOOM Extents.
- Targeted compilation against installed Autodesk references passed. Live Civil 3D acceptance and full solution build remain workstation checks.

## 2026-11-16 - Aerial R6 delayed zoom completion
- Q2 AERIAL / NM_AERIAL retain the original view while deferred Map ZOOM Extents and MW/MAPWSPACE commands drain.
- Internal NM_AERIAL_FINISH now performs later view-only verification without rerunning the Map refresh. Wait for [AERIAL-R6] settled before evaluating zoom; normally at least five seconds after the first finish.
- NM_AERIAL_STATE retains deferred command names, input release code, finish-applied, saved view and stop reason. User navigation releases restoration; no new operator command/button.
- Existing aerial folder/replacement behavior remains intact. Live acceptance pending.

## 2026-11-16 - Aerial R5 command-context completion
- **NM_AERIAL_FINISH** is an internal, request-token-bound completion command automatically queued by the loader; no new button or operator input is required. Wrong/stale tokens and other drawings are ignored.
- Q2/NM_AERIAL now attempt essential grouping/restore in the load command and no longer await a timer-owned completion task. The timer queues CAD finishing instead of editing the drawing directly.
- **NM_AERIAL_STATE** now includes the retained R5 stage/error/end trace and original viewport after session disposal. Live acceptance remains required; see Docs/Q2_GIS_AERIALS.md.

## 2026-11-16 - Aerial R4 input guard correction
- Q2 AERIAL uses a viewport captured before queuing the load command. Fixes the MSG.message property lookup that could cancel grouping and deferred restore.
- **NM_AERIAL_STATE** now includes lifecycle and view-release flags; load/state messages use **[AERIAL-R4]**. Existing command names and replacement/unload behavior remain.
- Aerial grouping and actual original-view restoration still require native acceptance on this revision; see Docs/Q2_GIS_AERIALS.md.

## 2026-11-16 - Aerial R3 completion and state diagnostic
- **NM_AERIAL_STATE** reports the actual loaded DLL, current viewport, Map group/layer names/labels/parents and native tree/draw order. New loads emit **[AERIAL-R3]** saved view and completion/failure evidence.
- Q2 AERIAL / NM_AERIAL now finalize after native completion/readiness rather than one idle turn. Date selection waits for that session, and unload cancels it.
- Replacements reuse one named group and avoid live-layer removal/reinsertion for ordering. Only verified empty containers are pruned. See Docs/Q2_GIS_AERIALS.md for native tests.

## 2026-11-16 - Aerial order and zoom follow-up
- Q2 AERIAL loading and NM_AERIAL now explicitly order Map Base first and Aerial Imagery last in native Groups/draw order, then check the result. No command rename or additional UI prompt.
- Palette loading runs in CAD command context. Temporary synchronous initialization precedes full saved-viewport restoration/readback; previous loading mode is restored. Unload functionality remains.
- Existing loaded aerials can be unloaded and reloaded once after updating to apply the corrected order. See Docs/Q2_GIS_AERIALS.md for acceptance checks.

## 2026-11-16 - Q2 GIS roadway and aerial unload
- **Q2 > GIS > ROADWAY > STREET NAMES** is above ADDRESS and runs existing **SURVEY-LABEL-ROADS**. Q4 LABEL access is retained.
- **NM_UNLOAD_AERIALS** is the new command used by Q2 AERIAL > Unload Aerials. Reports actual removals/no matches, handles tool groups and visible/resource identities, and forces a repaint/Regen. Retains shared FDO definitions and unrelated GIS layers.
- **NM_AERIAL** and palette loading now group actual imported layers even when internal names differ from the .layer filename. Document-bound view restoration replaces the stale global ZOOM hook. See Docs/Q2_GIS_AERIALS.md.

## 2026-11-10 - SSMH lettered identifiers
- SSMHADD and the manager accept 6A-style identifiers. SSMHEDIT and SSMHINSERT now use text selection and normalize case/leading zeros. No command aliases change.
- Canonical names use the existing numeric padding (6A becomes ...-SSMH-06A). Numeric-only records remain backward-compatible; see Docs/SEWER_MANHOLE_INFO.md for supported syntax and native acceptance checks.

## 2026-11-10 - SSMHAPPLY bounded direction fallback
- A unique native/plan IN or OUT pair can match up to 5 degrees beyond a compass-sector edge. Requires known directions/invert and exactly one same-role row on each side across the entire input. Larger differences or competing same-role rows do not get this fallback.
- Preview and completion explicitly warn when fallback is used; saved match evidence includes the measured difference. No new command or manual mapping step. Review both target part and invert, then verify native values after Apply.

## 2026-11-10 - SSMHAPPLY numeric pipe matching
- Matches existing pipe sizes by numeric PipeInnerDiameter and optional Material consistency rather than display-name formatting. Exact CLV family key distinguishes C900 from SDR35/PVC.
- Preview/diagnostic shows numeric parameters, units, resolved nominal size and Material; missing metadata is no longer presented as proof of a missing size. No new command or UI step. Existing native geometry/invert guards remain; live retest required.

## 2026-11-05 - Automatic sewer parts and sizes
- **SSMHAPPLY** now resolves each matched pipe's exact nominal diameter and CLV_PVC / CLV_C900 / CLV_RCP family, independently for every run. Supports PVC-to-C900-to-PVC runs initially modeled with a common default part.
- Structures retain their selected family and frame/opening diameter while swapping to the required inner/barrel size. No layer/style/input workflow changes.
- Completed preview includes target parts. Swaps precede invert application using new actual ID; opposite-end invert is retained. Missing/ambiguous definitions or conflicting data stop before edits. Earlier reference-only/no-swap entries below are historical and superseded; see Docs/SEWER_MANHOLE_INFO.md.

## 2026-11-05 - Curved sewer Apply support
- **SSMHAPPLY** now supports straight and curved circular gravity pipes. Curved direction matching uses the local WCS endpoint tangent, with the same START=OUT/END=IN convention.
- Applies a curved endpoint elevation through native PipeCurveGeometry while retaining its endpoint XY, opposite-end Z and plan bulge. Before commit, checks arc subtype/center/radius/endpoints/clockwise/sweep/bulge plus native geometry/part/connectivity guards.
- Fixes the reported straight-only refusal at structures 2/3. No assignment table, extra transfer-scope prompt, curve flattening or part swap. Prior straight-only documentation is superseded; see Docs/SEWER_MANHOLE_INFO.md for native curved-pipe tests.

## 2026-11-05 - Automatic sewer Apply
- **SSMHAPPLY** now goes from source-block/destination-structure picks directly to a completed automatic-match preview. No assignment table or transfer-scope prompt.
- Uses the requested downstream drawing convention **START=OUT / END=IN**, plus available plan compass direction matched against WCS outward pipe bearing. Unique role can match when direction is unavailable. Ambiguous/conflicting/unknown matches stay unchanged and are listed; missing plan pipes stay pending. Final reviewed confirmation remains.
- Fixes the straight-pipe runtime error by checking **Pipe.SubEntityType** directly rather than requesting the curved-only Curve2d property. CLV-Non Anno and existing catalog/block commands remain unchanged. Supersedes manual-mapping instructions below; see Docs/SEWER_MANHOLE_INFO.md.

## 2026-11-05 - Sewer Apply correction and CLV text style
- **SSMHAPPLY** no longer asks All/Rimonly or requires equal plan/native connection counts. Pick source block and destination structure, map each existing connected pipe to a plan connection (or explicitly leave it unchanged), review and confirm. Name/rim always apply; missing native pipes retain pending plan inverts. Zero-pipe structures are supported. Assigned unknown inverts, duplicate plan assignments and unselected mapping rows are refused.
- Preview and completion identify applied endpoints, pending plan connections and explicitly unchanged existing pipes; native name/rim values are reported.
- **SSMHINSERT / SSMHREFRESH** use existing **CLV-Non Anno** for new/refreshed info-block text. Refresh an older placed block to update its attribute references. Missing style requires loading the CLV template style; no fallback.
- Q1 ADJUST > SEWER PLAN DATA > MANHOLE INFO route and catalog/manual-entry commands are unchanged. This entry supersedes the initial All/Rimonly workflow below. See Docs/SEWER_MANHOLE_INFO.md for corrected native testing.

## 2026-11-05 - Sewer manhole plan information
Q1 > ADJUST > SEWER PLAN DATA > **MANHOLE INFO** opens **SSMHINFO**. One action per manager invocation.

| Command | Action |
|---|---|
| SSMHIMPORT | Preview and merge extracted JSON into the DWG catalog. |
| SSMHADD / SSMHEDIT | Add manual records or edit an existing manhole number. |
| SSMHINSERT | Choose a number, pick marker XY and text height; place an attributed snapshot block. |
| SSMHREFRESH | Preview old/new and refresh one block from its catalog record. |
| SSMHAPPLY | Pick a block and native structure; All (A) maps every connected pipe, Rimonly (R) transfers name/rim only. Review acknowledgement required. |
| SSMHEXPORT | Export the drawing catalog to JSON. |

Sewer only; names follow project-SSMH-01. Stores rim, structure BASE diameter, each pipe invert/direction/diameter/material/specification and provenance. Supports existing extraction JSON; unzip first. Unknown values remain unknown. Feet units, local editable structure and straight circular gravity pipes required for network transfer. Applies inverts at current pipe endpoints using actual native inner height. No assumed wall/center correction or automatic part swap. See Docs/SEWER_MANHOLE_INFO.md for persistence, refresh, cancellation and native tests.

## 2026-10-29 - Fixed 3D/2D conversion layers
- **PCT3DFROMPOINTS / PL3DFROMPOINTS** — Q3 > ROADWAY > POLYLINE TOOLS > **3D POLYLINE FROM POINTS**. No layer-name prompts: 3D output always uses **V-DTM~-GBRK** and kept original 2D traces use **Layer 0**. Earlier saved destination choices are ignored. Other conversion prompts and automatic matching remain unchanged.

## 2026-10-29 - 3D-from-points destination layers
- ROADWAY section label **GROUND GRID** replaces **GROUND GRID - TEST**; grid command names and behavior are unchanged.
- Palette location: **Q3 > ROADWAY > POLYLINE TOOLS > 3D POLYLINE FROM POINTS** (moved from MOVE POINTS).
- **PCT3DFROMPOINTS / PL3DFROMPOINTS** now defaults new 3D breaklines to **V-DTM~GBRK**, with an editable existing-layer name prompt. Keep defaults selected original 2D traces to separate **V-PNTC-TRACE-2D**, also editable. Destination choices are saved per drawing after successful creation. Replace skips the 2D destination. Existing DTM-layer properties are preserved; see Docs/POLYLINE_FROM_POINTS.md.

## 2026-10-29 - Automatic 3D polyline elevations
- **PCT3DFROMPOINTS / PL3DFROMPOINTS** — Q3 > ROADWAY > MOVE POINTS > **3D POLYLINE FROM POINTS**. Select one or more 2D traces; POINT/COGO elevations are found automatically in eligible model-space objects. Exact vertex XY shots take priority; the 0.001 drawing-unit fallback radius is adjustable. No manual point selection or surface required. Ambiguity or missing data aborts the entire selection; Keep is default, final Yes required. Creates native 3D polylines. See Docs/POLYLINE_FROM_POINTS.md.

## 2026-10-29 - 3D polyline from measured vertex points
- **PCT3DFROMPOINTS / PL3DFROMPOINTS** — Q3 > ROADWAY > MOVE POINTS > **3D POLYLINE FROM POINTS**. Select a straight-segment lightweight 2D trace and its AutoCAD POINT/COGO elevation objects; create a native 3D polyline using exact trace XY and measured Z at every vertex. Tolerance defaults to 0.001 drawing unit; missing/conflicting/reused point matches stop all conversion. Keep/Replace defaults Keep, final creation defaults No. No surface required; source points are never edited. Arc segments are refused. Existing PCT9 remains COGO-only and unchanged. See Docs/POLYLINE_FROM_POINTS.md; native acceptance pending.

## 2026-10-29 - Cloud views starter
Q3 > ROADWAY > CLOUD VIEWS - TEST:

| Button | Command | Behavior |
|---|---|---|
| PLAN + OBLIQUE | CGVIEWS | Save the current arrangement, choose focus XYZ, create left plan/right oblique panes. |
| SET FOCUS | CGFOCUS | Pick a new shared center from either active pane; confirm Z. Retains each pane's zoom and oblique direction. |
| ORBIT FOCUS | CGORBIT | Recenter, activate right pane and start native 3DORBITCTR about the shared focus. Esc ends orbit. |
| RECENTER | CGVIEWCENTER | Recenter both panes on the last focus without a new pick. |
| END VIEWS / RESTORE | CGVIEWEND | Restore the saved viewport arrangement; also recover a retained backup after reopening. |

Use Model tab; finish CGEND before entering, and CGVIEWEND before returning to grid tools. Ordinary navigation does not sync views. Focus Z is for viewing, not a surveyed extraction. See Docs/CLOUD_REVIEW_VIEWS.md. Native acceptance pending.

## 2026-10-28 - Match native-working Add Point cloud acquisition R12 candidate (unpublished)
- Based on R11 9fd85d162b0742d75be19765882c860a1e6dc9a4. User confirms Add Point in Slice snaps correctly in the same session while Move Point does not. Source comparison finds Move Point explicitly sets 3DOSMODE=1 immediately before its target prompt; Add Point Cloud uses OSMODE=0/3DOSMODE=128. The prior documentation-only NODE correction did not match this native-working cloud input path. R12 restores the working path rather than treating generic regular-NODE documentation as native acceptance.
- Point-center picker is not leaking its snap suppression: PickGridPoints finally restores OSMODE/3DOSMODE/ORTHOMODE before PickGridPoint returns, and Move Point then applies its own target-input settings. Neither command changes OSNAPCOORD. Both use OSNAPZ=0, ORTHOMODE=0 and SNAPMODE=0 at cloud pick; R12 additionally matches Add Point's explicit per-slice UCS reconstruction (axis/center/min-max elevation), converts returned target through that UCS, and restores the entry UCS/settings on success/error/cancel. No PLAN or view/crop operation is added.
- Removes the regular ObjectSnapMasks.Node requirement because Add Point's 3D cloud acquisition is not its OSMODE=8 path. Does not relax to a visual pick: still requires computed ObjectSnapped native input, rejects keyboard/script/cycling/aborted/app-filtered events, requires the active review cloud key-entity path and matching finite snap/computed/returned WCS coordinates. Exact original point XY/readback and metadata protections remain. If 3D cloud snapping lacks this conventional input evidence, Move Point refuses edits and reports the specific gap; Add Point itself still uses its existing glyph-dependent/visual fallback behavior and is not modified.
- Adds one R12 input-state line with actual OSMODE/3DOSMODE/OSNAPZ/OSNAPCOORD after setup, and includes key-path count/mask when source identity verification fails. PointMonitor only observes; it does not change snap settings or computed points. Its active gate, detach and all-settings cleanup remain. This establishes configuration parity, not a claim that native 3D cloud evidence is supported.
- Accepted R8/R9 restoration, R11 close guard, Delete Point, add-point commands and navigation are unchanged. Normal-close and Delete Undo outcomes have not been reported and are not claimed accepted. No security bypass or blocked executable rerun.
- Targeted grid/helper/palette compile against Autodesk/Civil 2026 assemblies passed with zero warnings/errors; patch checks passed. Native acceptance: compare Add Point and Move Point genuine cloud glyphs in same section, record R12 state line and any exact rejection. Successful Move Point must preserve exact WCS XY and use target Z in rotated Rows/Columns. Check blank/other-object/typed/hover-then-away rejection and Esc restores entry UCS/settings. If a genuine 3D cloud snap lacks ObjectSnapped/key-entity evidence, stop and return output rather than accepting guessed elevation. Finish End/Restore, verify cloud/styles, save/close normally; do not deliberately repeat the old crash sequence. Delete Undo and early-close veto remain separately unconfirmed.
## 2026-10-28 - NODE snap correction and close-time isolation R11 candidate (unpublished)
- Based on R10 1856d0b99935c5299bcfc75a064b5eeb1263a9dc. Native Move Z/Pick Z rejected twice; user then closed directly from active section without End/Restore and received Unhandled Access Violation Reading 0x0008 at A1D36545h. No stack/module establishes the faulting call. Delete Point was reported working; Undo remains unconfirmed. Owner explicitly authorized MOVE POINT button label; underlying CGMOVEZ remains elevation-only.
- Uses documented AutoCAD NODE OSMODE=8 and disables face 3D snaps with 3DOSMODE=1, replacing OSMODE=0/undocumented 3DOSMODE=128. Requires native NODE mask plus existing active-cloud key-entity and returned-point coordinate evidence; no silent visual fallback. Diagnostics distinguish uncomputed point, missing snap flag/history, rejected history flags, wrong mode, absent cloud identity and coordinate mismatch.
- Removes redundant ReferenceEquals(context.Document,d): temporary handler belongs only to the editor prompting; pre-mutation active-document guard remains. Borrowed context is inspected only within callback, neither retained nor disposed; retained evidence is a Point3d value/string. Finally disables callback before detach and attempts all saved-variable/selection cleanup even after a failure; cleanup failure blocks the point edit. Exact WCS XY/readback/metadata protections remain unchanged.
- Removes Civil database transactions/style erasure from DocumentToBeDestroyed. Adds a small review-lifetime BeginDocumentClose guard (early vetoable event): active review blocks close and tells the user to run END / RESTORE, then save/close. Guard does not restore cloud/styles/views or open any database objects in a close event; it is attached/detached with review marker handlers. Ordinary EndReview remains byte-identical. Destruction fallback keeps historical marker/view disposal; its exact native failure involvement remains unknown.
- Always End/Restore, verify full cloud and original surface styles, then save/close. R9 journal recovery via explicit CGEND remains unchanged. A drawing saved while reviewing can retain hidden styles/journals; reopen and run CGEND. There is no automatic surface restoration or save during destruction. This is risk isolation and an early close safeguard, not proof of a native crash repair.
- Surface helper, slicing/camera/navigation, add-point tools and Delete Point implementation remain unchanged. Existing Add Point Cloud mode retains prior snap setup outside this focused repair. No cloud crop construction, definition reload, native interop or security bypass.
- Final targeted source/palette compile against installed Autodesk/Civil 2026 references passed with zero warnings/errors. Patch whitespace/reverse-application checks passed. Native NODE/key-entity availability, cancellation/settings restoration, ordinary close and early-close-veto behavior remain acceptance items. No blocked executable rerun or native success claimed.
- Use a disposable copy: record XYZ, MOVE POINT near-point pick then genuine cloud NODE, verify exact XY/new Z; test blank/other-entity/typed/cancel inputs and snap-setting restoration. If rejected return full new reason; do not weaken verification. Finish End/Restore, verify cloud/styles, save and close normally once. Do not deliberately reproduce the old crash sequence. Existing crash details/stack may be collected without reproduction. Native early-close guard and Delete Undo require separate controlled acceptance before being relied upon.
## 2026-10-28 - Point elevation pick and single delete R10 candidate (unpublished)
- Based on accepted R9 56208e6439f8c9c323d74c681a32217c8ddfd308. CGMOVEZ now means PICK Z: one tagged point-center pick in the active side-on review section, then a verified snap to the active review cloud. The previous numeric relative-offset/multiple-point behavior is replaced. SET Z remains numeric absolute elevation. ADD POINT IN SLICE/ADD BREAKLINE POINT remain unchanged for additional highs/lows.
- PICK Z preserves exact original WCS X/Y, takes only the snapped WCS elevation, verifies exact coordinate readback before committing, retains original sampled Z/Added/job/row/column metadata and preserves Excluded status. COGO point number/description are not changed. No screen-up displacement, row/column sliding, RCS coordinate scaling, cloud crop, camera, navigation or surface changes.
- Native PointMonitor evidence must report a computed object snap, a single responsible key-entity path containing the active review-cloud ObjectId, finite native snap/computed coordinates agreeing within 1e-7 drawing unit, and a matching returned GetPoint converted from UCS to WCS. Keyboard/script/cycling/aborted/app-filtered events are rejected. A mere enabled 3D snap flag or nearby cloud is insufficient. Unsnapped/unverifiable clicks retry with no point changes; Enter/Esc cancels. If native cloud NODE snapping does not provide this evidence, PICK Z safely refuses edits; there is no silent Visual fallback. Existing ADD POINT Cloud mode remains its prior glyph-dependent behavior.
- CGDELETEPOINT / DELETE POINT uses the same single point-only picker: no Window or existing bulk preselection. Both new actions cap click radius at 12 pixels and retain projected-ambiguity rejection and Type All/Ground/Breakline filtering. Only eligible visible/unlocked tagged points in this review job/slice are considered. Delete removes exactly one DBPoint or one Civil CogoPoints.Remove(ObjectId); Exclude/Restore cannot restore a deletion. Use ordinary Undo to recover; native Undo acceptance is still required. Exclude remains the reversible review-status/layer choice and does not remove existing surface/group membership automatically.
- Revalidate model-space ownership/current tag/layer and refuse locked, survey, project or immovable COGO points; no automatic unlocking or project/survey operations. All point mutations use a command transaction. Snap/Ortho/grid-snap/OSNAPZ settings are restored and the temporary monitor removed on success/error/cancel; restoration attempts every saved variable and blocks the elevation edit if any restoration fails. Existing shared picker behavior is unchanged unless the new strict option is requested.
- Targeted build includes all ground-grid source, actual crop/view helpers, edited palette and actual published PalettePositionHelper against Autodesk/Civil 2026 assemblies. Zero warnings/errors. No blocked executable rerun or native acceptance claimed. Original CloudGridCommands/SurfaceDisplay/AddCommands/RestoreCommands/Markers/Math remain byte-identical to R9. Patch checks passed.
- Native test on a copy: in both rotated Rows and Columns at survey coordinates, note XYZ, PICK Z to a visible NODE glyph and verify exactly unchanged XY/new Z; check DBPoint and local tagged COGO, number/description/metadata/exclusion retained. Test unsnapped blank clicks, snapping another point/line, typed coordinates, hover-snap then click elsewhere, distant/ambiguous/coincident points, Type filters, Enter/Esc at each stage and restored system settings. If verified cloud evidence is unavailable, stop and return exact command message; do not weaken verification. Delete one ground/COGO point, verify other points/cloud/guide/labels outside that object untouched; Undo must restore entity/metadata/COGO identity, Redo remove only that point. Check excluded/off-slice/other-job/locked/survey/project point protections, no Window behavior or preselected bulk deletion. Finish with three review/end cycles proving R8 full-cloud and R9 surface restoration still work. No change to existing surface/breakline definitions is inferred from point deletion; review dependent Civil objects.
## 2026-10-28 - Temporary surface presentation R9 candidate (unpublished)
- Builds on native-tested R8 cf8f5ffe1e972569fcf13c66dd4869c81cc0b566. R8 cloud retirement, native cropping, camera and navigation are unchanged. Only surface-presentation hooks and a surface helper are added.
- Local editable Civil surfaces receive a private no-display style during review. Saves exact original/temporary style ObjectIds in per-surface CLV_CLOUD_GRID_SURFACE_DISPLAY_R9 Xrecords; shared original style definitions are never modified. Reference surfaces are skipped. A locked local surface layer aborts setup transactionally, including clone/source visibility changes.
- End/Restore completes the existing R8 cloud/view cleanup, then restores surface styles in a separate transaction. It restores only surfaces still using the assigned temporary style; explicit user style changes are preserved. Missing original styles, malformed records and locked/reference objects needing restoration stop the surface transaction with recovery records retained. Unlock and retry CGEND. Failure here does not roll back successful R8 cloud cleanup.
- Initial display-setup failure attempts surface-only recovery; existing tagged-cloud recovery remains CGEND. Starting a new review already calls CGEND cleanup first. Document destruction attempts surface-only restoration against that document database, without cloud commands or editor view changes. Failures are traced and journals retained. A drawing saved during review may retain journals despite in-memory close cleanup; reopen and run CGEND. This does not change R7/R8 cloud-close behavior.
- Private styles are erased only when unused. R9 uses a distinct journal key, so R7 legacy R6/V1 guards remain unchanged. Rolling back to R8 while R9 journals exist will not restore them; first complete R9 CGEND or use a pre-R9 drawing copy.
- Targeted Autodesk-reference compile passed with zero warnings/errors. No native acceptance or blocked test execution claimed. Native checklist: three review/end cycles with surfaces hidden/full cloud restored and exact prior styles returned; two surfaces with different styles; explicit style change during review retained; referenced surface skipped; locked layer before setup leaves no review changes; layer locked during review leaves recovery record, unlock/CGEND restores; cancelled selection/width changes no styles; saved/reopened review copy recovers styles via CGEND; closing another drawing does not restore this drawing's surfaces. Use disposable copies and preserve the R8 working baseline.
## 2026-10-28 - Repeated-cycle cleanup candidate R8 (unpublished)
- Based on published R7 4bd5320f3e7ad8a83999067117b12a40ea6e7109. Changes only EndReview cleanup ordering: validate tagged copy/source identities, clear the review copy's crop list and display flags, commit and regenerate while that copy still exists, then restore source visibility and erase the tagged copy. Source crop setters, placement, definition, files, scan visibility and point data are not edited.
- The intermediate transaction deliberately preserves tagged recovery identity/source visibility if reset or redraw fails. CGEND can retry. Source/copy/definition handles and crop counts are logged before reset. Shared native display/cache isolation is not guaranteed; this is an unverified lifetime hypothesis, not a confirmed diagnosis or recovery for an already restricted source.
- Keeps R7 native slicing, navigation, manual surface visibility, CGFULLCLOUD confirmation and R6 journal guards unchanged. No PointCloudCrop creation/readback, new native interop, viewport-only slicing or definition reload.
- Native acceptance on a disposable pre-R6 copy: use the confirmed palette sequence End / Restore (CGEND), then Restore Full Cloud (CGFULLCLOUD); the palette queues only the command, so capture the Yes/No response (default No); perform CGREVIEW, select Columns and .25, navigate disjoint slices, CGEND, inspect full cloud, then CGFULLCLOUD/Yes only if needed. Repeat three cycles. Capture the complete command history including R8 retire lines and CGCLOUDDIAG after the first visible failure; stop without saving if display remains restricted. Also cancel during review setup and verify CGEND cleanup; test a saved/reopened tagged-review copy separately. Original crops/transform/visibility and grid corrections must match before/after, including a source with preexisting crops.
- Targeted Autodesk-reference compile passed with zero warnings/errors. No native Civil 3D acceptance or console test execution is claimed. Windows Application Control denial is preserved; no blocked executable rerun or bypass.
## 2026-10-28 - Point-cloud rollback R7 (native acceptance pending)
- Selectively restores the ground-grid review behavior from 55f10898f92b19a1b5d82ecdea07ab62c0376d8c, the historical revision immediately before surface hiding and plan-mode Next/Back changes. Does not reset repository history or revert unrelated tools. Restores CloudGridCommands/Markers/RestoreCommands and baseline geometry tests; removes the five later review/crop/sync helper files.
- Removes R6 PointCloudCrop creation/readback/reconstruction from the review/recovery call paths after the reported native application crash following width entry. Exact faulting call is not established by the screenshot/log; no native crash fix is claimed from compilation.
- Adds CGRECOVERYCHECK (read-only journal audit) and guards grid/review/end/full-restore commands when saved R6 crop or temporary-surface journals remain. Prefer a pre-R6 drawing copy. Never invoke crashing R6 CGREVIEW to recover a drawing.
- Optional CGRECOVERDISPLAY supports only a saved originally-empty crop list: validates definition/placement/current count/flags, uses the baseline clearCropping/flag setters, restores verified surface styles, and archives journals rather than deleting them. It never creates/reads PointCloudCrop objects. Nonempty original crop snapshots, corrupt journals or changed state stop without a committed recovery; use a pre-R6 backup. Native visual recovery remains unverified.
- Returning limitations: surfaces must be hidden manually; Next/Back switches to section; CGFULLCLOUD has its original Yes/No default-No confirmation; clone-based review/native crop commands and the earlier repeated-cycle restore restriction/selection problems return. Existing COGO/editing features at the chosen baseline are retained.
- Targeted compilation and patch checks do not constitute native acceptance. Use a disposable pre-R6 drawing copy for the first slice/end test; do not run blocked test executables or change Windows security controls.

## 2026-10-28 - R6 finite cloud-crop repair candidate (native acceptance pending)
- R5 synchronized live/stored viewport state without changing the visible cloud. R6 no longer relies on viewport clipping for cloud restriction: it assigns one closed, finite PointCloudCrop polygon using documented Create(IntPtr.Zero)/addCroppingBoundary APIs. Camera setup and the prior UI improvements are preserved.
- Uses the existing source entity's temporary drawing-display crop state, with no shallow clone, attachment/definition replacement, RCS/RCP writes, or scan/region-visibility edits. This intentionally changes the selected entity's display crops during review; source-file data are not edited. It does not claim independent renderer/cache isolation.
- Before any crop, serializes every original boundary (type/inside/inversion/plane basis/vertices), display flags, definition handle and placement into a per-cloud Xrecord. Each replacement validates the previous expected state and updates its recovery journal in the same transaction. CGEND restores original crop objects/flags, validates readback, and removes only its journal. Missing/changed/corrupt state stops recovery without committing further crop changes and retains evidence.
- Converts finite WCS strips to native cloud coordinates using inverse translation/rotation/scale; validates the source transform against native/geometric bounds before modifying display. Handles the reported 3.280833 scale without changing drawing units. Generated polygons include the required repeated first vertex.
- Journal recovery participates in CGEND, error cleanup and document-close cleanup; saved/reopened journals are recoverable by CGEND. CGFULLCLOUD is guarded while review/journals remain, without adding a Yes/No confirmation. Grid points, COGO data, corrections and exclusions are retained.
- Native acceptance must prove visible slicing AND original display restoration over repeated disjoint slices, Rows/Columns, plan/section, cancellation and save/reopen. Compilation/readback alone is not acceptance. Viewport clips remain for ordinary geometry; finite endpoints now come from the cloud polygon. See the leading R6 acceptance notes.

## 2026-10-28 - Controlled viewport synchronization experiment R5 (native acceptance pending)
- New native report shows live front/back clips enabled at +/-0.125, atEye=false, orthographic, VIEWMODE=22 and full source/definition bounds. This does not reproduce the earlier restricted native entity, and it does not establish an incorrect camera angle.
- Adds optional CGVIEWSYNCTEST only; leaves CGREVIEW/CGSECTION camera, clipping arithmetic and the three independent UI changes unchanged. Logs live and stored camera/clip state plus Editor.ActiveViewportId and Database.CurrentViewportTableRecordId.
- Exports live tiled views with UpdateTiledViewportsInDatabase, verifies the active stored record matches, then reloads using UpdateTiledViewportsFromDatabase and regenerates. Stops without importing if export does not match; restores/re-synchronizes the original live view if reload changes it. No cloud or surface operation.
- This is a native experiment, not a confirmed repair or proof that the cloud renderer requires database synchronization. After testing, CGEND then CGVIEWSYNCTEST synchronizes the restored overview; do not save the clipped review view. Compare ordinary out-of-slab geometry with the cloud.

## 2026-10-28 - Review presentation and navigation revision (native acceptance pending)
- New reviews leave the attached cloud reference and its crop/display state unchanged: no clone, native POINTCLOUDCROP/UNCROP, source hiding, definition reload or detach. Section thickness uses editor front/back clipping. This avoids the old shared-reference crop path; it is a preventive change, not proof of the cause or recovery of an already restricted native cloud.
- CGPLAN shows the existing full-cloud presentation plus a transient cyan slice outline, centered on the active row/column. CGNEXT/CGBACK detect top plan view and retain plan/section mode and active slice; CGSECTION returns to the selected slice. Review starts at the selected point's populated row/column.
- Editable Civil surfaces receive a private no-display style during review, with original/temporary style ObjectIds saved in per-surface Xrecords. CGEND restores styles, preserves explicit user style changes, removes journals and attempts cleanup of unused private styles. Shared style definitions are not edited. Data-reference surfaces are skipped; locked surface layers abort setup transactionally. Failed setup/error cleanup and document close attempt restoration; CGEND supports saved/reopened journals.
- CGFULLCLOUD no longer asks Yes/No. Multiple visible clouds still require a numbered target choice; the review-active guard remains. Restore R3 otherwise retains the R2 reset and diagnostics. A cloud already restricted with crops=0/ShowCropped=False remains an unresolved native recovery case.
- Geometry/navigation console checks and targeted host compilation are available; native repeated-cycle, cancel, Undo/save/reopen and actual visual cloud acceptance remain required. No claim of native acceptance or full solution build. See Docs/CLOUD_GRID_TEST.md.

## 2026-10-27 - Explicitly turn cropped display off during full-cloud restore
- CGFULLCLOUD Restore R2 now calls clearCropping even with an empty crop list, sets ShowCropped=false and CroppingInverted=false, verifies zero remaining crop boundaries / cropped display off before committing, and prints the before/after crop state. Earlier restore only removed listed boundaries and left ShowCropped enabled; the user's R2 reports showed this remained true after reload.
- Keeps existing cloud handle/definition, location/rotation/scale, scan/region visibility, point edits and RCS data. No internal limit-box setters, native API interop, reattachment or definition replacement. View clipping is still disabled.
- Updated command compiles against AutoCAD references without WPF dependencies. Whether this resolves the reported persistent sliced display still requires native confirmation; diagnostic output and an independent blank-drawing attachment are the next checks if it persists.

## 2026-10-27 - Continue cloud diagnostics past missing optional objects
- Fixes CGCLOUDDIAG R1 aborting with eNullObjectId after stored viewport output. R2 guards null viewport/section-manager/definition IDs and isolates each report block and model object so an unavailable optional item does not suppress the cloud scan.
- R2 reports per-cloud crop flags, review tag, placement, elevation display settings, source/active file identities and bounds. The user's R1 output confirmed editor/stored viewport clipping off and VIEWMODE=0, but did not reach cloud data; the persistent sliced display cause remains unconfirmed.
- Diagnostic is read-only and compiled against AutoCAD references without WPF dependencies. Runtime verification on the affected drawing remains required; no cloud display repair is claimed by this change.

## 2026-10-27 - Optional COGO breakline points in slices
- Adds CGADDCOGO / Q3 ADD BREAKLINE POINT alongside native CGADDPOINT. Creates Civil 3D COGO points with a user-entered raw description (TC/FL/LP/custom), next-point-number settings and existing description-key/parameter matching, using the current Cloud/Visual pick and exact slice-line projection. No automatic breakline connections or new point styles/groups.
- BREAKLINE-COGO / BREAKLINE-EXCLUDED layers keep those entities separate from the lightweight ground POINTS layer. Tagged COGO points participate in review markers, initial review picking, world-Z edits, selection and exclusion/restoration; point number/description and added provenance persist. Unrelated survey points are ineligible.
- Point-only picking adds Type > All/Ground/Breakline (A/G/B) to distinguish coincident AutoCAD/COGO markers; W/T selects Window/Type. Changing type clears the current selection. Duplicate COGO description/XYZ is checked within the current job; coincident ground DBPoint / COGO identities are allowed. Exclusion layers do not remove COGO membership from Civil point groups or existing surfaces. Revised host sources and Q3 palette compile with core/WinForms/Autodesk references; native numbering, description keys, label styles, creation/Undo/reopen still require host acceptance. See Docs/CLOUD_GRID_TEST.md.

## 2026-10-27 - Diagnose persistent sliced cloud display
- Adds read-only CGCLOUDDIAG after a user reports CGFULLCLOUD still leaves a sliced display with no ribbon crop indication. Reports editor/stored viewport clipping, VIEWMODE, section manager/live section and model-space section objects, cloud identities/visibility/crop flags, review tags, layers and native/geometric/definition bounds.
- Existing CGEND already restores the saved UCS/view; this diagnostic distinguishes view clipping, live sections, wrong/remaining cloud references and further cloud display/cache restrictions before changing restoration behavior again. It does not reset limit boxes, scan/region visibility, live sectioning, references or source files.
- New diagnostic source compiles against AutoCAD references without WPF dependencies. Runtime F2 output from the affected drawing is needed to identify the remaining cause; no fix for that cause is claimed yet.

## 2026-10-27 - Supplemental slice points and visible section markers
- Adds CGADDPOINT / Q3 ADD POINT IN SLICE. Cloud NODE or Visual picks retain input world Z/along-line station and project transverse XY onto the active grid line. Creates native DBPoints on the job POINTS layer without sampling the TIN. Boundary/duplicate-XY checks, added-point provenance and opposite-direction nonmember indices support later editing/review without fictitious slices. Earlier additions survive Enter/Esc; snap/UCS settings restore.
- Adds CGPOINTSIZE / RESIZE POINTS. During review it sizes temporary view-facing circle/cross overlays, default 1% of view height, so markers remain visible in side view and follow zoom. Colors indicate sampled/accepted/adjusted/excluded states without changing native point display properties. Overlays clear in plan, at end, during document changes/close; outside review the button opens PTYPE.
- Geometry checks passed 35/35, including supplementary row/column projection, rotated large coordinates and direction membership. Revised host sources with actual crop/view helpers and Q3 palette compile with core/WinForms/Autodesk references. Full solution build and live snap/overlay/zoom/Undo/reopen behavior remain host acceptance checks. See Docs/CLOUD_GRID_TEST.md.

## 2026-10-27 - Direct full-cloud display restoration
- Adds CGFULLCLOUD and Q3 GROUND GRID - TEST > RESTORE FULL CLOUD for the reported invalid selection from POINTCLOUDUNCROP. Enumerates visible model-space PointCloudEx references directly; multiple clouds are chosen by numbered handle/layer list rather than native entity picking.
- Requires CGEND first if a tagged review copy remains. After explicit Yes, clears all crops on the chosen cloud via clearCropping, resets crop inversion, disables view front/back clipping and regenerates. Includes pre-review crops; keeps point geometry/status and source RCP/RCS data. Does not change hidden scans/regions or limit boxes. CGEND continues to preserve the source's prior crop state.
- New command compiled against Autodesk assemblies using core/WinForms references; full solution build, native crop recovery, locked-cloud behavior and multi-cloud selection remain workstation checks.

## 2026-10-27 - Fix ground-grid picker build reference failure
- Fixes the reported CloudGridEditing.cs CS7069 errors for System.Windows.Point / WindowsBase. Replaces Editor.PointToScreen calls with orthographic WCS-to-view projection using AutoCAD Matrix3d/Point2d and SCREENSIZE pixel scaling. Keeps the existing WinForms project, target framework and host references unchanged.
- Verified the previous picker fails when WPF references are absent and the revised host code plus actual crop/view helpers compiles with the same core/WinForms/Autodesk reference set. Full solution build and live rotated-view picking remain workstation acceptance checks. No change to relative world-Z editing, original-Z metadata or cloud handling.

## 2026-10-27 - Grid world-Z adjustment and point-only picking
- Q3 GROUND GRID - TEST adds MOVE Z (CGMOVEZ) and SELECT POINTS (CGSELECT). Relative offsets such as -0.04 modify native DBPoint world Z directly, independent of UCS/view, preserving exact XY, original sampled Z and excluded state. Selection supports multiple clicks and Window, with one job per operation and current-row restriction in section review; CGPLAN permits the current job across rows. No-review plan editing is supported.
- Initial CGREVIEW point selection, CGSETZ and CGTOGGLE now use point-center screen picking through the visible cloud. Picks bypass cloud/guide entities, respect point layers and orthographic view clipping, reject ambiguous projected centers, and restore snap/Ortho settings on cancel. No cloud locking or global selection setting changes; ordinary native selection remains unchanged. See Docs/CLOUD_GRID_TEST.md for host acceptance steps.
- Host code and Q3 palette compile against installed Autodesk assemblies; live picking, batch offsets, Undo and display behavior still require Civil 3D acceptance testing.

## 2026-10-27 - Ground grid / cloud slice starter
- Q3 ROADWAY adds GROUND GRID - TEST: CGRID, CGREVIEW, CGNEXT/CGBACK, CGPLAN/CGSECTION, CGSETZ, CGTOGGLE, CGACCEPT and CGEND. Uses an existing temporary TIN, straight closed boundary and rotated grid frame to create native AutoCAD POINTs at sampled XYZ, without COGO objects. Count confirmation, 10,000-candidate cap and out-of-surface skipping support small trials.
- Job-specific POINTS/EXCLUDED/GUIDES layers and lightweight original-Z/status metadata persist. Review uses a tagged cloud-reference clone and original-source visibility restoration; native crop commands operate on the clone only. Row/column navigation changes crop/view without resampling corrected elevations. CGEND is required before saving/closing; saved tagged copies support verified recovery. See Docs/CLOUD_GRID_TEST.md for limits and final breakline/POINT surface handoff.
- Geometry tests passed 25/25 and new host code compiled with actual Autodesk crop/view helpers. Full solution build and native cloud/crop/view/Undo/edit acceptance remain required. No automatic temporary/final surface creation, raw-return snapping or point-cloud accuracy guarantee is included in this starter.

## 2026-10-26 - Point inverse / record-to-survey comparison
- Adds POINTINVERSE / SURVEY-POINT-INVERSE and Q4 > MAPPING > TOOLS > POINT INVERSE. Pick FROM record/reference and TO surveyed/comparison COGO labels or markers, including dragged labels of coincident markers; exact point-number entry is available for overlapping labels. Reads actual point identities/coordinates, never label positions or nearest neighbors.
- WinForms PaletteSet presents both point records, horizontal offset, signed TO-minus-FROM N/E/Z differences, 3D distance, bearing, azimuth and grade. Supports keep-FROM/next, reverse, explicit refresh, clipboard report and dated snapshot AutoCAD table output. Uses the existing PalettePositionHelper. No ground/grid or unit conversion; source coordinates/elevations and Civil drawing unit convention are used.
- Missing elevation is N/A; coincident XY has undefined bearing/grade. Different coincident point identities are accepted; same-point double-picks are rejected. Temporary rings/line clear on hide/document changes; only INSERT TABLE creates persistent geometry. Tables are snapshots, not linked reports.
- Production calculation/report checks passed 45/45; new host/UI sources compile against installed AutoCAD/Civil 3D assemblies. Full solution build and native dragged-label, table, Undo and multi-document acceptance remain required. See Docs/POINT_INVERSE.md and Tests/PointInverse.Tests.

## 2026-10-21 - Sewer native representation payload S11-TAG-METADATA
- Supersedes the value-2 compatibility patch: the next reported circle F42 has Int32 value 3. Treat the native 1071 signed Int32 as opaque metadata rather than a fixed enum; no inner/outer/stub role or undocumented numeric range is inferred.
- Exact four-item code/type/application/version/self-handle validation, evaluated dynamic Circle ownership, native self-resolution, empty OD and absent leaf extension dictionary remain required. Capture/sign the actual integer and require clones to retain that exact value before removing only the proved native tag on new output. Source definitions remain untouched.
- Added regression coverage for the F42 case, values beyond 3 and Int32 boundaries, altered clone values, wrong types, unrelated XData, ownership and metadata failures. The production parser and tests compiled offline against installed .NET 8 reference assemblies with warnings as errors; 189/189 checks passed. Normal project restore was unavailable because NuGet could not be reached. Full plugin build and native Civil 3D geometry/OD/Undo/rerun tests remain required.
- Banner: 2026.10.21-S11-TAG-METADATA. Existing S10 stub/connection cleanup, storm processing, clipping tolerances and archive formats remain unchanged. Test on a disposable DWG copy; the reported preflight run applied no geometry or cleanup.

## 2026-10-21 - Sewer observed representation tag value 2
- Recognizes the reported AcDbBlockRepETag Int32 value 2 alongside 0 and 1 for verified dynamic circle leaves. Exact payload codes/types, evaluated owner, self-handle resolution, empty native OD and absent extension dictionary remain required. No ring or stub role is inferred from this integer.
- Clone verification preserves the actual source value and rejects changed values. Unknown values still require review. Fixes the first preflight rejection for L25-01338-SSMH-01/02 (leaf F41); the pipe endpoint reviews must be retested after those manholes can be planned.
- Stub/connection rules, storm behavior, geometry tolerances and archive formats are unchanged. Added regression coverage for value 2 source/clone acceptance, changed clone values and ownership/metadata guards.
- Static review completed; executable tests were blocked by denied .NET first-run sentinel access in the authoring environment. Full plugin build and native Civil 3D tests remain required on a disposable drawing copy.

## 2026-10-20 - Storm null connection recognition R6-CONNECTIONS
- Storm GIS PREP accepts a nonempty name ending exactly -CONN with exact UFLS-Null Structure PartSizeName, using the same role-conflict, identity, duplicate and coordinate checks as -STUB. These non-graphic source points remain retained and do not consume structure geometry.
- Fixes UnknownRole for L24-01007-STRM-80+67-CONN, which stopped ALL before managed pipe conversion. Genuine review items still block downstream processing.
- Open-wall gap exemption remains restricted to -STUB; connection names do not inherit it. No endpoint movement, tolerance, cleanup archive format, command alias or framework changes.
- Added production-linked regression coverage for the reported record, case/trim handling, duplicates, invalid coordinates, conflicts and rejection of connection gap exemption.
- Static review completed. C# tests, full plugin build and native Civil 3D rerun remain required; no .NET SDK or Autodesk host is available in the authoring workspace.

## 2026-10-13 - Verified sewer connection-point cleanup S10-CONNECTIONS
- Extends the approved source-point cleanup to unchanged, uniquely owned OpenConnectionEnd points with the exact sewer -CONN identity. Each requires a verified OD-named owned pipe endpoint and the same native-OD-only metadata gate. Unknown, unrelated, orphaned, edited or metadata-bearing points remain protected.
- Connection endpoints retain their original 1e-8 XYZ/radial-XY association rule; the STUB 0.10 XY allowance is never applied to connections. No pipe endpoint, wall, manhole geometry or native pipe OD is changed by cleanup.
- Complete original typed OD, source identity/XYZ and actual pipe endpoint links are archived/read back before erasure. Missing versus blank connection PartSizeName remains represented exactly in the typed payload. The new companion format explicitly records NullStub/Connection kind and OpenNullEnd/OpenConnectionEnd source role.
- Existing S9 V1 companion JSON and its V3 main-record digest are verified before conversion. The first actual connection cleanup atomically upgrades to companion V2 and main V4; all prior STUB records are retained. Older DLLs intentionally reject V4. Reverting only the DLL is insufficient: retain the pre-S10 DWG backup or Undo the entire cleanup transaction.
- Banner: 2026.10.13-S10-CONNECTIONS. Added production-linked kind/role, exact connection geometry, optional-part and archive-upgrade regression tests. Static review only; executable C# tests, full build and native CAD rollback/Undo/save-reopen trials remain unrun in this environment.

## 2026-10-13 - Verified sewer STUB cleanup S9-STUBS
- GIS PREP - ALL now removes only unchanged, uniquely archive-owned OpenNullEnd POINTs with the exact supported -STUB / UFLS-Null Structure identity and verified OD-named owned pipe terminals. Connection, unrelated, orphaned, edited, ambiguous and unsupported-metadata points remain protected; no layer/proximity sweep is used.
- Before erasure, a versioned drawing-local stub archive preserves original handle, identity, XYZ, shape fingerprint, every native OD record/field/type/value and exact linked pipe endpoint coordinates. Typed payload readback reproduces the native fingerprint, including duplicate records. The main archive upgrades to V3 with a required companion digest; missing/changed archives or live restored source handles fail verification. Existing V2 archives are read without rebuilding pipe geometry.
- Uses the same bounded native OD-only metadata guard established by S8. Pipe endpoints, walls and manhole geometry are not changed by stub cleanup; no artificial outer structure is created. All write acquisition, revalidation, archive readback, point erasure and final verification share the batch transaction.
- Added production-linked native OD codec and stub eligibility tests. Static review only in this authoring environment: executable tests, full build, native rollback/Undo and save/reopen trials remain required on a disposable drawing copy. Banner: 2026.10.13-S9-STUBS.

## 2026-10-12 - Retire standalone manual OD transfer and broad point erasure
- Removed the OBJECT DATA / XFER OBJECT DATA and CLEANUP / ERASE POINTS sections from ADD TO DATABASE, together with the unused standalone CLV-GIS-OD-XFER and CLV-GIS-ERASE-POINTS command implementations. Storm and sewer GIS PREP - ALL already perform managed native OD transfer and verified owned-source cleanup directly.
- The native OD readers/copy/verification helpers in GisImport.cs, verified storm/sewer cleanup, OD inspection and shared CLV_GIS_OD_HELPERS.lsp remain required. Retained single-structure commands still use that shared helper.
- CREATE GIS DRAWING, both GIS PREP - ALL buttons, FINALIZE STRUCTURES/PIPES and all other TOOLS buttons retain their existing routing. External scripts invoking the two retired command names need updating; those wrappers are no longer registered.
## 2026-10-12 - Verified sewer manhole source-point cleanup S8-POINTS
- CLV-GIS-SSWR-GIS now uses one exact archive-based source-point cleanup path for both fresh conversion and existing managed S4-S7 V2 results. Existing results and absence of new/untracked inputs are verified before cleanup; converted pipe/lateral geometry is not rebuilt.
- Only a unique RetainedSourcePoint -> original source handle/provenance -> exact ManholeOuter ID/name can be erased. Complete current native OD must match both archive fingerprints and pass source-to-owned-outer readback. Source geometry and identity must remain verified; the original 0.10 XY manhole association allowance is retained. Inner circles intentionally lack OD and are not transfer destinations.
- Additional XData, foreign reactors, mixed/nested/unknown dictionaries and unsupported storage are preserved and reported. The newly observed native OD-only layout is narrowly recognized using an owned exact DBDictionary containing one *A1 entry with DXF class IRD_OBJ_RECORD, owned child, no additional XData/extensions, and only its dictionary reactor. A matching dictionary key alone is insufficient. No native dictionary is cleared separately.
- All cleanup point write access and revalidation precede an in-place archive rewrite/readback, erasure and final remaining-output verification in the same transaction. Only erased POINT live-output entries are removed; source handles, original block states, anchors and pipe provenance remain. Reruns without eligible retained points do no cleanup writes. Existing DBPoint Shape hashes and V2 archive format remain compatible.
- Working S7 lateral classification and endpoint handling are preserved. Connection/null/review/unrelated points are not swept by layer or proximity. Banner: 2026.10.12-S8-POINTS. Production-linked pure tests cover metadata/proof guards, archive-link uniqueness and write/readback/erase ordering with injected failures; native rollback, Undo, save/reopen and host OD recognition require a trial on a copy.
## 2026-10-12 - Structureless sewer lateral segments S7-LATERALS
- The sewer batch accepts exactly one present Character StructureStart/StructureEnd field containing blank text. Missing, duplicate, unavailable or incorrectly typed fields still fail preflight; nonblank names still require unique verified structures. Complete original typed OD, including the blank text, is preserved.
- Otherwise generic blank-end candidates require one per-run Yes/No classification prompt showing the drawing, count and candidate handles/names. No is the default; No, Enter or Cancel aborts the batch before changes. Explicit storm or conflicting utility evidence cannot be approved. Confirmation binds only the captured source geometry and OD for this transaction; both are revalidated before writes.
- Both-blank LINE segments preserve their source direction and endpoints without invented structures, snapping, connection searches or joining. A named endpoint still clips only at its verified manhole. Under-12-inch segments remain separate single centerlines; existing larger-pipe wall rules remain. Isolated segments and drafting gaps do not require graph connectivity.
- CLV-GIS-SSWR-DIAG now reports present blank endpoints, orientation feasibility and whether generic batch classification is needed; it never grants approval. Existing ownership/archive, appearance, diameter and planar checks remain. Point cleanup is unchanged pending actual retained-point metadata evidence. Banner: 2026.10.12-S7-LATERALS.
## 2026-10-12 - Sewer OD-bound circular endpoint orientation S6
- Ordinary sewer pipe shots may terminate off center, including at the manhole inner wall. The host now proves one forward/reverse association using the two OD-named, verified outer circles and the existing circular clipping planner, instead of requiring each endpoint within 0.10 XY of the imported structure POINT. Centerlines and applicable walls still clip to the exact outer wall; no point is moved or gap extended.
- Exact connection XYZ and the existing null-end 0.10 XY / 1e-8 Z point rule, existing point/circle/pipe elevation checks, finite horizontal LINE geometry, diameter rules, ownership, OD and archive checks remain required. The unchanged S4 V2 archive schema is retained. Banner: 2026.10.12-S6.
- CLV-GIS-SSWR-DIAG is a separate read-only batch report: OD endpoint names, WCS XYZ, four point deltas, old center-gate results, current circular orientation, center/wall clipping probes in both directions, physical boundary/elevation differences and layer checks. It creates no geometry/layers, writes no archive, and does not commit a transaction. Copy its command-history output for diagnosis if preparation still stops.
## 2026-10-08 - Sewer connection endpoints
- `CLV-GIS-SSWR-GIS` additionally supports exact corrected-sewer `-CONN` Structures names as retained open tie-ins of unknown physical type. It preserves the connection point/OD and pipe endpoint, clips only verified manhole ends, and still holds conflicting utility or ambiguous/missing identities. No additional prompt or command was added.

## 2026-10-08 - Managed sewer preparation
- `CLV-GIS-SSWR-GIS` - Q2 > GIS > GIS TOOLS > ADD TO DATABASE > SEWER > GIS PREP - ALL. Uses managed evaluated circular manholes, full native OD verification and straight-pipe clipping to OUTER walls. Under 12 inches keeps one line; 12 inches and above keeps the centerline plus both half-diameter offsets. No LISP or broad cleanup is queued by this ALL route.
- SEWER now also has CREATE GIS DRAWING first, invoking the same `CLV-GIS-NEW-DRAWING` setup/save/reopen and manual-MAPIMPORT handoff used under STORM DRAIN. See `Docs/SEWER_GIS_PREP.md` for preparation limits, retained review objects and native trial steps.
- Legacy standalone `CLV-GIS-SSWR-MH-ALL` and `CLV-GIS-SSWR-PIPE-ALL` remain available with their existing behavior. Their LISP dependencies remain required when those legacy commands are used.

## 2026-10-08 - Add to Database menu
- Q2 > GIS > GIS TOOLS > `ADD TO DATABASE` opens the renamed palette. The legacy `CLV-GIS-CREATE-DATA` command and existing access configuration remain unchanged.
- STORM DRAIN contains `CREATE GIS DRAWING` first, then `GIS PREP - ALL`. SEWER contains `GIS PREP - ALL`. The six individual storm/sewer buttons were removed from this palette; their backing commands remain available.
- OBJECT DATA, CLEANUP, EXPORT and TOOLS retain their existing buttons and order. DATA in Q2 retains `IMPORT GIS`.

## 2026-10-07 - Create GIS Drawing
- `CLV-GIS-NEW-DRAWING` - Q2 > GIS > GIS TOOLS > ADD TO DATABASE > STORM DRAIN > `CREATE GIS DRAWING`. Creates Blank, matches source units/CRS and clones/verifies eligible survey geometry. Prompts for a new DWG filename, verifies the saved copy, and reopens it; cancel/save failure keeps the prepared drawing open. Shows the matching IPF for manual MAPIMPORT. No SDF prompt or automatic import. See `Docs/GIS_NEW_DRAWING.md`.

## 2026-10-07 - Managed storm preparation and cleanup R5
- `CLV-GIS-STORM-GIS` / storm GIS PREP-ALL: revision `2026.10.07-R5` performs managed storm pipe offsets, owned-wall trim at verified straight DI/box outers, and verified point/marker cleanup after structure preparation. It records pipe/structure ownership for reruns; any dependent failure rolls back the pipe/trim/cleanup transaction. No LISP helper is required by this ALL path.
- `CLV-GIS-STORM-CLEAN-VERIFIED`: model-space point/marker-only cleanup of existing completion-verified structures. Archives all output ownership before removing eligible Structures DBPoints and known uniquely associated marker blocks. Preserves null/STUB and unresolved objects. It does not offset or trim pipes, so existing R4 results need not run ALL again just to remove markers.
- Legacy manual `CLV-GIS-TRIM-INSIDE` and standalone storm/sewer pipe commands retain their previous behavior.

## 2026-10-06 - Storm GIS access visibility R4
- `CLV-GIS-STRM-AUTO` / `CLV-GIS-STORM-GIS`: revision `2026.10.06-R4` uses only the current evaluated visibility state for access-block geometry and explicitly queues verified geometry for graphics update. DI conversion, source-role matching and pipe gating remain. No new commands or prompts.

## 2026-10-06 - Storm GIS PREP pairing R3
- `CLV-GIS-STRM-AUTO` / `CLV-GIS-STORM-GIS`: revision `2026.10.06-R3` permits eccentric access/box pairs, using each source's own geometry location. Also handles existing NDOT/grate inlet outlines while preserving DI identity, and explicitly lists retained valid UFLS null/STUB pipe ends without requiring geometry for them. Regenerates the view after committed structure work. No new commands or prompts.

## 2026-10-06 - Storm GIS PREP native reader R2
- `CLV-GIS-STRM-AUTO` / `CLV-GIS-STORM-GIS`: revision `2026.10.06-R2` corrects native OD collection ownership and point-value access. A native preflight error now stops immediately with a diagnostic instead of continuing to unrelated match errors. No new commands or prompts; retry native trials only in a fresh Civil 3D session and disposable drawing copy.

## 2026-10-06 - Storm GIS PREP-ALL centered trial
- `CLV-GIS-STORM-GIS` (existing storm GIS PREP-ALL routing): synchronously runs role-aware structure preparation. Queues existing pipe offset ALL only when all structure sources/destinations are resolved and OD verified; broad managed cleanup is omitted so retained imported points remain available.
- `CLV-GIS-STRM-AUTO`: reads same-record Structures Name/PartSizeName, separates DI/access/junction-box roles, accepts only unambiguous center matches within 0.10 drawing units, verifies native OD before geometry replacement, and reports review handles. All imported source points remain; reruns verify linked outputs without re-exploding completed structures.
- `CLV-GIS-COMPARE` / `CLV-GIS-FINALIZE-STRC`: different co-located structure shapes/extents are nearby conflicts instead of exact duplicates.
- No new commands or keyword prompts. Separate single/manual structure, point-erasure, cleanup, and pipe commands are unchanged. Trial instructions: `Docs/STORM_GIS_PREP_CENTERED_TRIAL.md`.

## 2026-08-20 - Q1 Pipe Top Check
- `UFLS-PIPE-TOP-CHECK` - Q1 UFLS > CHECK tab > INFO > `PIPE TOP CHECK`; selects a Civil 3D COGO point, then a Civil 3D pipe, calculates `PLAN - TOP` using the existing `UFLS-PIPE-INFO` top-of-pipe logic at the COGO point X/Y, uses the COGO point Elevation as `SURV - TOP`, calculates `DIFF = SURV - TOP - PLAN - TOP`, and places one left-aligned three-line MText label (`PLAN - TOP`, `SURV - TOP`, `DIFF`) on `V-SURV-CHCK` with `CLV-Non Anno` text style and `0.1` text height.

## 2026-07-22 - Legal Description Builder Phases 1-2
- `LEGALDESC` / `CLV-LEGAL-DESCRIPTION` - Builds an ordered legal traverse from selected LINE and ARC entities, prompts for POB and optional POC, calculates line/curve calls, forward closure, reverse build, length, and area, then opens the editable legal-description palette.
- `LEGALDESC-OPEN` - Reopens the legal-description session saved in the current drawing.
- Legal Description palette: `PLACE LINKED MTEXT` creates paragraph-form MText at a selected point; `UPDATE LINKED MTEXT` refreshes linked text; `REFRESH SOURCE` rereads the original LINE/ARC geometry and updates calculated calls.
- Legal Description course selection: synchronizes a magenta source-entity overlay, yellow editor call highlight, and temporary magenta/underlined highlighting of the matching call in all linked MText objects.
- `LEGALDESC` POC choice uses registered AutoCAD keywords `Same` and `seParate`, accepting `S`/`Same` or `P`/`Separate`.
- Added `LEGAL DESCRIPTION` under Q4 > MAPPING > TOOLS.
- No LISP routines were created or changed.

## Q4 MAPPING menu layout (2026-07-21)
- `TRANSFORM`: `MAP TRANSFORM` -> `SURVEY-BESTFIT-MAP`; `BOUNDARY TRANSFORM` -> `SURVEY-TRANSFORM-CONTROL`; `C3D TRANSFORM` -> native `ADETRANSFORM`.
- `TOOLS`: `DRAW TIE LINE`, `PDF VIEWER`, `PDF CLIP`, `LEGAL DESCRIPTION`, `XREF COLOR`, `OFFSET TO TEMP LAYER`, and `LINEWORK REVIEW`.
- `BOUNDARY`: closure and review commands are combined under one section; the separate `BOUNDARY REVIEW` heading was removed.

## 2026-07-20 - Removed obsolete Q4 boundary import tools
- Removed Q4 > MAPPING > BOUNDARY buttons `BOUNDARY IMPORT AUTO`, `BOUNDARY IMPORT MANUAL`, `ROADS IMPORT`, and `EASEMENT IMPORT`.
- Removed their managed command implementations and aliases from the assembly. DXF geometry is now supplied directly rather than imported through these CSV workflows.
- Remaining Q4 boundary tools begin with `DRAW TIE LINE`, followed by closure and review tools.

## 2026-07-15 - Q4 Transform / Temporary Construction Offset
- `SURVEY-TRANSFORM-CONTROL` / `TRANSFORMCONTROL` - Q4 > MAPPING > TRANSFORM > `BOUNDARY TRANSFORM`. Selects one or more transformable drawing objects, then captures the source control circle and source rotation line before capturing the destination control circle and destination rotation line. Direct and nested block/xref circles and lines are supported. Displays the complete moved-and-rotated result at the destination with temporary faded transparency. Choose Flip to preview a 180-degree reversal, press Enter to accept, or cancel to restore the original geometry. Translation and rotation only; no scale change.
- `SURVEY-OFFSET-TEMP` / `OFFSETTEMP` - Q4 > MAPPING > TOOLS > `OFFSET TO TEMP LAYER`. Uses one OFFSET-style distance, then repeatedly prompts for a curve and side point and creates each result on `V-CONS-LINE-TEMP` until Enter is pressed.

## 2026-07-13 - Q4 Menu Reorganization + Distance-Only Labels
- `SURVEY-LC-LABEL-2POINT` / `2-POINT` / `Q42POINT` - Q4 > LABEL > LINES AND CURVES > `2-POINT  ||  BEARING AND DIST`; launches `ADDLINEBETWEENPOINTS`, moves created label objects to `V-LABL`, and assigns `R26_Bearing + Distance`.
- `SURVEY-LC-LABEL-2POINT-DIST` / `Q42POINTDIST` - Q4 > LABEL > LINES AND CURVES > `2-POINT  ||  DIST`; uses the same two-point Civil 3D workflow and assigns `R26_Distance`.
- `SURVEY-LC-LABEL-BEARING-DISTANCE` / `SURVEY-BEARING-DISTANCE` / `BEARINGANDDISTANCE` / `Q4BDIST` - Q4 > LABEL > LINES AND CURVES > `BEARING AND DIST`; launches `ADDSEGMENTLABEL` and assigns `R26_Bearing + Distance`.
- `SURVEY-LC-LABEL-DISTANCE` / `SURVEY-SEGMENT-DISTANCE` / `Q4LCDIST` - Q4 > LABEL > LINES AND CURVES > `DISTANCE`; uses the same single-segment Civil 3D workflow and assigns `R26_Distance`.
- `SURVEY-AREA-SF-LABEL` moved to Q4 > LABEL > AREA. `SURVEY-LABEL-ROADS` is now displayed as `STREET NAMES`.
- Q4 > MAPPING now displays `TRANSFORM`, `TOOLS`, `BOUNDARY`, and `SUBDIVISION LINEWORK`; closure and review commands are within the single `BOUNDARY` section.
- Q4 includes a new `GIS` tab containing `TOWNSHIP/RANGE` > `SECTION CORNER MARKER`.

## 2026-07-13 - Q4 Boundary Menu + AUTO CLOSURE Output Fix
- Removed the `BOUNDARY ONLY IMPORT` button from Q4 > MAPPING > BOUNDARY. Legacy command aliases remain available at the command line for compatibility.
- Updated `SURVEY-AUTO-CLOSURE` so the final Yes/No prompt controls only whether original linework is retained on `V-SURV-MAP~-ORIG`.
- `Yes` keeps the existing original/reference + adjusted-overlay workflow. `No` now replaces the selected source geometry with the adjusted closure on its original layer and does not retain an original copy.

# CLV_CivilTools COMMAND_INDEX


## 2026-06-30 - Q4 Survey Label / Boundary Mapping Additions
- `SURVEY-LC-LABEL-2POINT` / `2-POINT` / `Q42POINT` - Q4 Survey > LABEL tab > LINES AND CURVES > `2-POINT  ||  BEARING AND DIST`; launches Civil 3D `ADDLINEBETWEENPOINTS` for a Line and Curve label between two picked points. The wrapper ensures `V-LABL`, launches the Civil command, and moves the newly created label object(s) to `V-LABL` after placement because Civil 3D label defaults may place them on `C-ANNO`. Assigned label style: `R26_Bearing + Distance` after placement.
- `SURVEY-LC-LABEL-BEARING-DISTANCE` / `SURVEY-BEARING-DISTANCE` / `BEARINGANDDISTANCE` / `Q4BDIST` - Q4 Survey > LABEL tab > LINES AND CURVES > `BEARING AND DIST`; launches Civil 3D `ADDSEGMENTLABEL` for a single line/curve segment label. The wrapper ensures `V-LABL`, launches the Civil command, and moves the newly created label object(s) to `V-LABL` after placement because Civil 3D label defaults may place them on `C-ANNO`. Assigned label style: `R26_Bearing + Distance` after placement.
- `SURVEY-DRAW-TIE-LINE` / `DRAWTIELINE` / `Q4TIE` - Q4 Survey > MAPPING tab > TOOLS > `DRAW TIE LINE`; sets current layer to `V-CTRL-TIES-LINE` using the CLV layer standard (yellow, HIDDEN3, XS-60) and starts AutoCAD LINE.
- `SURVEY-AREA-SF-LABEL` / `AREASFLABEL` / `Q4AREASF` - Q4 Survey > LABEL tab > AREA > `AREA SF LABEL`; prompts for a point inside a closed boundary, traces the enclosing boundary, calculates area in square feet, and places a centered SF label.


## 2026-06-29 - Linework Review Tool
- `SURVEY-LINEWORK-REVIEW` / `LINEWORKREVIEW` - Q4 Survey > MAPPING tab > TOOLS > `LINEWORK REVIEW`; opens a WinForms options dialog, selects non-xref LINE, ARC, CIRCLE, LWPOLYLINE, and 2D POLYLINE objects, then reports duplicate/near-duplicate issues. Exact duplicates are overlaid/highlighted in green; same-line length differences highlight the longer object green and the shorter object orange; offset/possible-error duplicates within the review tolerance are overlaid/highlighted in red. The modeless report shows object/layer/type detail and provides Highlight Selected, Zoom Selected, Clear Highlight, and REMOVE DUPLICATES actions. Review overlay linework is cleared when the report closes, when a new review starts/cancels, and before REMOVE DUPLICATES launches AutoCAD OVERKILL with all non-xref current-space linework preselected.
- `SURVEY-LINEWORK-CLEAR-REVIEW` / `LINEWORKCLEAR` - Command line only; clears the current LINEWORK REVIEW overlay highlights. The separate Q4 menu button was removed.

## 2026-06-25 - Xref Color Review Tool
- `SURVEY-XREF-COLOR` / `XREFCOLOR` - Q4 Survey > MAPPING tab > TOOLS > `XREF COLOR`; opens a WinForms color-choice dialog with standard colors on the left and 70% transparent versions on the right. Choices include Red, Yellow, Green, Cyan, Magenta, Gray ACI 252, RESET selected xref, and RESET ALL xrefs. Color choices apply host drawing xref-layer overrides to the selected xref's dependent layers for linework comparison; RESET reads the selected source xref DWG and restores those dependent layer colors/transparency back to the source values; RESET ALL applies that reset workflow to every attached/overlaid xref found in the drawing.
- **2026-06-29 Layout Fix:** XREF COLOR dialog now uses explicit row heights/taller dialog so Cyan, Magenta, and Gray ACI 252 rows display above RESET / RESET ALL.

## 2026-06-18 - Drop Inlet Block Definition Refresh
- `UFLS-DROP-INLET` - Q1 UFLS > GIS > `DROP INLET - SINGLE`; now checks the active drawing's selected drop inlet block definition for the required `DI_CENTER` attribute before insertion. If an older definition is found, the command renames/preserves it with a `_CLV_OLD_yyyyMMdd_HHmmss` suffix and imports the current block definition from `\\ci.las-vegas.nv.us\pw_data_depot\PW_AutoCAD_Support\Blocks\Survey`.

## 2026-05-20 - Q1 palette compact sizing + reduced font test
- `UFLS.Q1` / legacy `UFLS.Q11` still open the same UFLS palette and command set. Only the Q1 palette presentation changed: default size is now `360 x 760`, minimum size is `320 x 560`, button/row width is `256`, row height is `24`, and explicit button/section font size is `7.0 pt` with vertical scrolling retained per tab.


## 2026-05-19 - Survey label roads height and boundary cleanup
- `SURVEY-LABEL-ROADS` / `Q4LABELROADS` - Q4 LABEL tab `STREET NAMES`; prompts for boundary selection/drawing, loads assessor street centerlines for MAPLABEL2ANN conversion, standardizes labels to `C-LABL-STNM` / `CLV-Standard.14`, forces a `0.14` paper text height using the current annotation scale, erases newly converted labels outside the selected/drawn boundary, and always unloads the temporary road layer/connection after the conversion workflow.
- `SURVEY-LABEL-ROADS-CONVERT` - Manual convert-only helper remains available for post-MAPLABEL2ANN cleanup when labels were already converted; boundary deletion only applies to the automated boundary workflow because the convert-only helper has no boundary context.

# CLV_CivilTools COMMAND_INDEX

## 2026-06-11 - Survey Section Corner Marker Populate Tool
- `SURVEY-GIS-SECTION-MARKER` / `GISSECTIONMARKER` - Q4 Survey > MAPPING tab `SECTION CORNER MARKER`; places the `GIS_SECTION_MARKER` block at a picked point, reads selected CLV_Sections Map Feature `APN` values by converting the AutoCAD selection set to a Map platform feature selection for layer-file/FDO selections, or imported closed polyline Object Data `APN` values from MAPIMPORT, auto-sorts selected sections into NW/NE/SW/SE from the picked point, allows missing quadrants, and fills `MARKER_ID`, township, section, and section-key attributes.



## 2026-06-11 - PLSS Section Label Import Tool
- `SURVEY-PLSS-IMPORT-LABELS` / `PLSSIMPORTLABELS` - Q4 Survey > LABEL tab `PLSS SECTIONS` > `IMPORT LABELS`; prompts for a window or existing closed-polyline area, reads the matching `GIS_Sections.dwg` marker cache from the active LVF/LVHEF coordinate-system folder, builds complete sections from `GIS_SECTION_MARKER` quadrant attributes, inserts the PLSS section label blocks from the shared `Blocks\Survey\PLSS Sections` folder, formats section attributes with the required `S` prefix and removes numeric leading zeroes (`01` -> `S1`), uses the drawing scale (`DIMSCALE` preferred; sub-1 `CANNOSCALEVALUE` values inverted), and skips duplicate shared edge/corner label locations.

## Current documentation note - 2026-05-05
- Restored detailed command history/index content from the `Logs.zip` backup.
- Retired commands from the old Map 3D profile-based pipe-network export/check test workflow are intentionally not listed as active commands.
- Current active commands should be verified from `[CommandMethod(...)]` attributes in source when publishing a release.

- Updated `Ufls/UflsManholeAutoCreate.cs` so `UFLS41P` / `UFLS-MH-AUTO-1P` now ensures the `UFLS_MH_MARK` block is loaded before placing the center marker.
## 2026-03-25 - Q1 1P / 3P manhole split
- Updated `Ufls/UflsPalette.cs` so Q1 > CHECK > 2D LINEWORK now shows `3P MANHOLE - ALL`, `3P MANHOLE - SINGLE`, `1P MANHOLE - ALL`, and `1P MANHOLE - SINGLE`.
- Added `UFLS41P` / `UFLS-MH-AUTO-1P` in `Ufls/UflsManholeAutoCreate.cs` for single-point manhole auto-create workflows using survey center-point shots.
- Added `UFLS61P` in `Ufls/UflsSingleManhole.cs` for single-point manhole creation from one selected COGO center point.
- Updated palette routing notes and command entries for the new 1P workflows.

- `CLV-GIS-FINALIZE-STRC` - Auto-detects sewer vs storm from finalized structure layers, detects the drawing coordinate system, previews the matching survey-cache structures + pipes as gray xrefs, marks exact duplicates / nearby conflicts in CAD, confirms with the user, then appends the current finalized structure entities into the matching survey cache DWG.
- `CLV-GIS-FINALIZE-PIPES` - Same compare → visualize → confirm → finalize workflow for finalized pipe layers, targeting the matching survey pipe cache DWG while previewing both structures and pipes in gray.
﻿- `CLV-GIS-SSWR-GIS` - Runs the sewer GIS prep sequence in order: sewer manholes first, then sewer pipes.
- `CLV-GIS-SSWR-MH` - Prompts for one imported `Structures` point, explodes nearby sewer manhole block linework when present, migrates detected inner / outer structure geometry to `C-SSWR-STRC-INNR` / `C-SSWR-STRC-E`, and queues ADE/LISP Object Data copy from the point to the outer sewer structure object(s).
- `CLV-GIS-SSWR-MH-ALL` - Loops all imported `Structures` points and runs the sewer manhole conversion workflow for batch GIS prep.
- `CLV-GIS-SSWR-PIPE` - Loads the server-hosted sewer ADE/LISP helper, lets the user select one or more sewer pipe centerlines, reads `InsideDiameter`, moves under-12" lines directly to `C-SSWR-PIPE-E`, and offsets 12"+ pipes into `C-SSWR-PIPE-E` while moving the source centerline to `C-SSWR-PIPE-CNTR-E`.
- `CLV-GIS-SSWR-PIPE-ALL` - Runs the same sewer pipe conversion logic against modelspace pipe geometry for batch GIS prep.


- `CLV-GIS-PIPE-OFFSET-OD`: server helper syntax corrected; command should load again after replacing server `CLV_GIS_PIPE_OD_OFFSET.lsp`.

- `CLV-GIS-PIPE-OFFSET-OD`: offsets qualifying storm pipes, moves centerline/wall layers, and now guards endpoint intersection adjustment against invalid point data before trimming/extending to structure inner walls.
- `CLV-GIS-PIPE-CONNECT-STRM` - Prompts for storm pipe wall linework and structure inner-wall polylines, then moves qualifying pipe endpoints to the nearest selected structure inner wall and standardizes layers to `C-STRM-PIPE-E` and `C-STRM-STRC-INNR`.
- `CLV-GIS-PIPE-OFFSET-OD` - Shared ADE/LISP pipe offset helper now moves qualifying source centerlines to `C-STRM-PIPE-CNTR-E`, places created offset wall linework on `C-STRM-PIPE-E`, and automatically adjusts created wall endpoints to apparent intersections with nearby `C-STRM-STRC-INNR` structure inner walls.
﻿## 2026-03-18 - survey-map best-fit registration prototype
- Added `Survey/SurveyBestFitMap.cs` with `SURVEY-BESTFIT-MAP` for rigid XY best-fit registration of survey-map xrefs / blocks from numbered control pairs.
- Added `Survey/SurveyPalette.cs` so Q4 survey-mapping palette includes `BEST FIT MAP`.
- Updated `Survey/SurveyAutoClosure.cs` and `Shared/LayerStandards.cs` so Q4 MAPPING `AUTO CLOSURE` prompts for a start point, outputs original/adjusted overlay layers, and expands the closure QA report.

# CLV_CivilTools COMMAND_INDEX

------------------------------------------------------------
COMMAND INDEX
------------------------------------------------------------

Command | File | Access Location | Purpose
---|---|---|---
CLVHELP | Help/ClvHelpCommands.cs | Command Line | Opens the shared CLV Civil Tools Knowledge Base homepage in the default browser.
Q2 | Gis/GisPalette.cs | Command Line | Opens the GIS / aerial palette. GIS tab now labels the reference area as `SECTION/COORDINATE SYSTEM` and separates coordinate-zone display from section display.
PCT.Q3 | PoinCloud/PctPalette.cs | Command Line | Opens the point-cloud tools palette.
UFLS.Q1 / UFLS.Q11 | Ufls/UflsPalette.cs | Command Line | Opens the UFLS palette. Q1 is the primary command; Q11 is retained as a legacy alias.
UFLS-PIPE-TOP-CHECK | Ufls/UflsPipeInfo.cs | Q1 UFLS > CHECK > INFO > `PIPE TOP CHECK` | Selects a Civil 3D COGO point and pipe, compares COGO Elevation (`SURV - TOP`) against calculated top-of-pipe at the COGO X/Y (`PLAN - TOP`), then places a three-line MText check label on `V-SURV-CHCK` using `CLV-Non Anno` at 0.1 height.
Q4 / SURVEY.Q4 | Survey/SurveyPalette.cs | Command Line | Opens the survey mapping palette.
CLV-GIS-DISPLAY-COORDINATE-ZONES / CLV-GIS-LOAD-REFERENCE-LAYERS | Gis/GisReferenceLayers.cs | Command Line / Q2 GIS (`SECTION/COORDINATE SYSTEM` > `DISPLAY COORDINATE ZONES`) | Displays only the NV83.NCRS-LVF and NV83.NCRS-LVHEF coordinate-zone reference layer files. The legacy load command is retained but no longer loads `CLV_Sections`.
CLV-GIS-UNLOAD-COORDINATE-ZONES / CLV-GIS-UNLOAD-REFERENCE-LAYERS | Gis/GisReferenceLayers.cs | Command Line / Q2 GIS (`SECTION/COORDINATE SYSTEM` > `UNLOAD COORDINATE ZONES`) | Removes only the coordinate-zone reference layers and their map-session connections.
CLV-GIS-DISPLAY-SECTIONS | Gis/GisSectionReferenceLayers.cs | Command Line / Q2 GIS (`SECTION/COORDINATE SYSTEM` > `DISPLAY SECTIONS`) | Displays the `CLV_Sections` reference layer as its own command set.
CLV-GIS-UNLOAD-SECTIONS | Gis/GisSectionReferenceLayers.cs | Command Line / Q2 GIS (`SECTION/COORDINATE SYSTEM` > `UNLOAD SECTIONS`) | Removes only the `CLV_Sections` reference layer and matching map-session connections.
SURVEY-CREATE-LEGEND / CREATELEGEND / CREATE-LEGEND | Survey/SurveyLegendCommands.cs | Command Line / Q4 LABEL (`LEGEND`) | Opens the survey legend checklist from `Reference/SurveyLegend.csv`, inserts `SURV_LEG_HEADER`, then inserts selected legend row blocks from the shared server legend block folder on `G-BRDR-ANNO` using Sort Order and the configured single/double spacing rules.
SURVEY-UPDATE-LEGEND / UPDATELEGEND / UPDATE-LEGEND | Survey/SurveyLegendCommands.cs | Command Line / Q4 LABEL (`LEGEND`) | Selects the header from a generated survey legend, reopens the checklist with the previous row-block selections checked, erases the stored legend group, and rebuilds the legend at the original header insertion point.
SURVEY-PLSS-IMPORT-LABELS / PLSSIMPORTLABELS | Survey/SurveyPlssSectionLabelsCommands.cs | Command Line / Q4 LABEL (`PLSS SECTIONS`) | Selects a window or closed-polyline area, reads the matching LVF/LVHEF `GIS_Sections.dwg` marker cache, builds complete PLSS sections from `GIS_SECTION_MARKER` corner markers, and inserts the PLSS section/corner/quarter/sixteenth label blocks at drawing scale with populated section attributes (`01` -> `S1`, `09` -> `S9`, `10` -> `S10`).
MERGE-STRC / UFLS-MERGE-STRC | Ufls/UflsLayerMaintenance.cs | Command Line / Q1 LAYERS | Moves entities from legacy structure layers `V-SURV-STRC-INNER-2D` and `V-SURV-STRC-OUTER-2D` into the standard `V-SURV-STRC-INNR-2D~~` and `V-SURV-STRC-OUTR-2D~~` layers and then attempts to remove the legacy layers.
ReloadLayerStates / UFLS-LAYER-STATES-UPDATE | Ufls/UflsLayerMaintenance.cs | Command Line / Q1 LAYERS | Replaces the legacy LayerStatesUpdate LISP flow by deleting the `LateralCreatePipe` and `PipeCenter` layer states and re-importing them from the standard 2026 Civil 3D `.las` files.
UFLS-REDLINE-NOTE | Ufls/UflsRedlineBlocks.cs | Command Line / Q1 CHECK (`REDLINE`) | Inserts `REDLINE-MTEXT` from the survey blocks folder, then explodes the block in-place.
UFLS-REDLINE-LEADER | Ufls/UflsRedlineBlocks.cs | Command Line / Q1 CHECK (`REDLINE`) | Inserts `REDLINE-LEADER` from the survey blocks folder, then explodes the block in-place.
UFLS-OBJECT-HIGHLIGHT-RED | Ufls/UflsObjectHighlight.cs | Command Line / Q1 CHECK (`VERIFICATION`) | Creates new red highlight overlay geometry on `V-SURV-HGLT-R` without modifying selected source objects. The layer is ensured through `LayerStandards` with 70% layer transparency. Lines/curves/polylines get 0.01-wide by-layer overlay polylines. Plain DBText/MText backgrounds are sent behind text; Civil 3D label-like exploded text backgrounds are moved to the front so label masks do not hide the highlight.
UFLS-OBJECT-HIGHLIGHT-GREEN | Ufls/UflsObjectHighlight.cs | Command Line / Q1 CHECK (`VERIFICATION`) | Creates new green highlight overlay geometry on `V-SURV-HGLT-G` without modifying selected source objects. The layer is ensured through `LayerStandards` with 70% layer transparency. Lines/curves/polylines get 0.01-wide by-layer overlay polylines. Plain DBText/MText backgrounds are sent behind text; Civil 3D label-like exploded text backgrounds are moved to the front so label masks do not hide the highlight.
UFLS-STUB | Ufls/UflsAdjustCommands.cs | Command Line / Q1 CHECK | Places a stub locator marker block on V-SURV-CHCK for pipe-stub adjustment workflows.
UFLS-ADJ-MH-AUTO | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | Legacy alias for UFLS-ADJ-MH-ALL. Moves nearby manhole / null structures to the nearest UFLS_MH_MARK or UFLS_STUB_MARK locator block by writing marker XY into the Civil 3D structure position while preserving Z, then updates each attached pipe.
UFLS-ADJ-MH-SINGLE | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | User selects one structure; nearest UFLS_MH_MARK or UFLS_STUB_MARK is found automatically and the structure is repositioned in XY while preserving Z, then attached pipes are updated.
UFLS-ADJ-MH-ALL | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | Batch version of MH adjust. Includes stub/null-structure markers by scanning both UFLS_MH_MARK and UFLS_STUB_MARK blocks.
UFLS-ADJ-PIPE-ALL | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | Matches straight pipes to surveyed LINE and 3D POLYLINE centerlines on V-SURV-PIPE-CNTR. Lists skipped curved pipes and flags invert differences greater than 0.01 ft.
UFLS-ADJ-PIPE-AUTO | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | Legacy alias for UFLS-ADJ-PIPE-ALL. Matches Civil 3D pipes to surveyed LINE or 3D POLYLINE centerlines on layer `V-SURV-PIPE-CNTR`.
UFLS-ADJ-PIPE-SINGLE | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | User selects one pipe; the best surveyed LINE or 3D POLYLINE centerline on `V-SURV-PIPE-CNTR` is found automatically and applied. Straight pipes report expected and actual inverts and the source handle.
UFLS-PIPE-PVC-C900 | Ufls/UflsPipeMaterialSwap.cs | Command Line / Q1 ADJUST (`SWAP MATERIAL`) | Selects one Civil 3D pipe, confirms it is currently in family `CLV_PVC`, resolves the same nominal size in family `CLV_C900`, and swaps the pipe while keeping the size.
UFLS-PIPE-RCP-C900 | Ufls/UflsPipeMaterialSwap.cs | Command Line / Q1 ADJUST (`SWAP MATERIAL`) | Selects one Civil 3D pipe, confirms it is currently in family `CLV_RCP`, resolves the same nominal size in family `CLV_C900`, and swaps the pipe while keeping the size.
UFLS-PIPE-C900-RCP | Ufls/UflsPipeMaterialSwap.cs | Command Line / Q1 ADJUST (`SWAP MATERIAL`) | Selects one Civil 3D pipe, confirms it is currently in family `CLV_C900`, resolves the same nominal size in family `CLV_RCP`, and swaps the pipe while keeping the size.
UFLS-PIPE-C900-PVC | Ufls/UflsPipeMaterialSwap.cs | Command Line / Q1 ADJUST (`SWAP MATERIAL`) | Selects one Civil 3D pipe, confirms it is currently in family `CLV_C900`, resolves the same nominal size in family `CLV_PVC`, and swaps the pipe while keeping the size.
SURVEY-BESTFIT-MAP | Survey/SurveyBestFitMap.cs | Command Line / Q4 MAPPING (`TRANSFORM`) | Selects an xref / block reference, collects numbered fixed-survey to moving-map control pairs, previews running fit values, and applies a rigid XY best-fit solution. Finalized transforms save the original block/xref placement plus point-pair/control history in the DWG; selecting the same map later recalls that session so controls can be checked/unchecked, pairs removed, or new pairs added before `Apply Updated Transform`. When saved history is recalled, the map temporarily returns to its original pre-transform placement and the numbered Survey/Map pair markers are recreated; this keeps newly added pairs on the original coordinate basis. Cancel restores the placement that existed when editing began. Reapplication always starts from the saved original placement and writes a new CSV residual report.
CLV_SECTIONAL_IMPORT / CLV_REFERENCE_IMPORT / CLV-REFERENCE-CSV-IMPORT / CLV-SECTIONAL-CSV-IMPORT / SURVEY-REFERENCE-CSV-IMPORT | Shared/ReferenceCsvImportCommands.cs | Command Line / Q4 MAPPING (`BOUNDARY`) | Imports Prompt 1 sectional/control framework CSV files, preserving Prompt 1/Prompt 4 orange-POC / 10000,10000 anchored coordinates and length-adjustment QA fields; draws endpoint-controlled LINE/CURVE geometry directly from CSV Start/End coordinates when supplied, imports POINT_TIE rows as points, and draws RADIAL, OFFSET, and NOTE rows on layer `0`, creates street-name labels only, and writes a `_sectional_import_report.txt`.
SURVEY-AUTO-CLOSURE | Survey/SurveyAutoClosure.cs | Command Line / Q4 MAPPING (`BOUNDARY`) | Phase 3 boundary auto-closure. Select multiple standalone LINE/ARC entities or one open lightweight POLYLINE with straight/bulged arc segments, pick the traverse start point, review expanded closure QA/tangency/area report and tolerance warnings, then create adjusted overlay copies on `V-SURV-MAP~-ADJ~` while moving originals to `V-SURV-MAP~-ORIG`. Default adjustment preserves original line bearings and applies closure correction only by changing straight segment lengths. Curve bulges/radii are held and translated with the adjusted chain. In-session constraints may be applied to standalone LINE/ARC runs before adjusted output is created.

SURVEY-CLOSURE-CONSTRAINTS | Survey/SurveyClosureConstraints.cs | Command Line / Q4 MAPPING (`BOUNDARY`) | Opens the WinForms Closure Constraints dialog. Supports `LOCK RADIUS`, `LOCK BEARING`, `LOCK LENGTH`, `KEEP PARALLEL`, `PARALLEL TO REFERENCE`, `OFFSET TO REFERENCE` (current or user-specified offset), and `PERPENDICULAR TO REFERENCE`; selected/control objects are highlighted for review.
SURVEY-CLOSURE-ADD-CONSTRAINT | Survey/SurveyClosureConstraints.cs | Command Line | Alias command that opens the Closure Constraints dialog.
SURVEY-CLOSURE-LIST-CONSTRAINTS | Survey/SurveyClosureConstraints.cs | Command Line | Lists in-session boundary constraints that will be considered by the next standalone LINE/ARC AUTO CLOSURE run.
SURVEY-CLOSURE-CLEAR-CONSTRAINTS | Survey/SurveyClosureConstraints.cs | Command Line | Clears in-session boundary constraints and restores constraint-highlighted entity color indexes where possible.

NM_AERIAL | Gis/Aerials.cs | Command Line / GIS Palette | Loads aerial imagery from the configured `.layer` workflow. Unload now also attempts to remove matching Nearmap / LasVegas map connections from the active map session.
PCT1 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Creates sample lines.
PCT2 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Crops point cloud to selected sample-line workflow.
PCT2R | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Uncrops the sample-line crop workflow.
PCT3 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Creates the cross-section view workflow.
PCT3R | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Resets the cross-section view workflow.
PCT4 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Quick sample-line crop workflow.
PCT4R | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Resets quick sample-line crop state.
PCT5 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Moves selected points to a sample line.
PCT6 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Move-points-plus-add-vertex workflow for single / multiple points.
PCT7 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Turns point cloud display ON.
PCT8 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Turns point cloud display OFF.
PCT9 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Moves selected points to a target polyline vertex.
PCT10 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Identifies / labels vertices.
PCT11 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Attach point-cloud workflow.
PCT11I | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Point-cloud intensity helper.
PCT12 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette (UFLS tab) | Locate pipe workflow.
PCT13 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette (UFLS tab) | Sets UCS for the UFLS locator workflow.
PCT14 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | General crop command used in roadway and UFLS flows.
PCT15 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette (UFLS tab) | Rotates the view for the UFLS locator workflow.
PCT16 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | General reset / uncrop command used in roadway and UFLS flows.
PCT17 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Adjacent move-points-plus-add-vertices workflow.
PCT17V | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Copies a vertex from one polyline to another.
PCT18 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | 3D rotate / orbit view workflow.
PCT18R | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Resets the 3D rotate / orbit view workflow.
PCT19 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | General marker helper.
PCT20 | PoinCloud/PctCommands.cs | Command Line / Q3 Palette | Adds a vertex at a crossing.
UFLS1 | Ufls/UflsTopOfPipe.cs | Command Line / Q1 Palette | Creates top-of-pipe 3D linework from ordered COGO picks, keeps the Civil-style 2D best-fit alignment, aligns station/elevation direction to pick order, checks adjacent picked-shot slopes for 0.5 percentage-point grade changes before line creation, redline-boxes flagged break points on `V-SURV-RDLN`, extends to structure inner-wall geometry, and auto-pans ahead after the first two picks using the first pick-area zoom level and a dynamic search width based on current view size and recent pick spacing.
UFLS1NOFOLLOW | Ufls/UflsTopOfPipe.cs | Command Line / Q1 Palette | Runs the same ordered COGO pick, fitting and grade-break review workflow without automatically panning or zooming.
UFLS4 | Ufls/UflsManholeAutoCreate.cs | Command Line / Q1 Palette dialog | Auto-creates 3P manholes from clustered survey shots.
UFLS41P | Ufls/UflsManholeAutoCreate.cs | Command Line / Q1 Palette dialog | Auto-creates 1P manholes from clustered survey center-point shots.
UFLS-MH-AUTO | Ufls/UflsManholeAutoCreate.cs | Command Line / Legacy Alias | Alias to the UFLS4 manhole auto-create workflow.
UFLS-MH-AUTO-1P | Ufls/UflsManholeAutoCreate.cs | Command Line / Legacy Alias | Alias to the UFLS41P single-point manhole auto-create workflow.
UFLS5 | Ufls/UflsTopOfPipe.cs | Command Line | Trims top-of-pipe linework.
UFLS-PIPE-LABEL-3D | Ufls/UflsPipeLabels.cs | Command Line / Q1 Palette (`LABEL INVERT`) | Selects one 3D polyline and places START INVERT / END INVERT elevation text on layer V-SURV-PIPE-INVT with the label rotation aligned to the pipe direction.
UFLS-PIPE-INFO | Ufls/UflsPipeInfo.cs | Command Line / Q1 Palette (`PIPE INFO @ POINT`) | Reports Civil 3D pipe information and computed elevation values at the picked point.
UFLS6 | Ufls/UflsSingleManhole.cs | Command Line / Q1 Palette | Creates a 3P manhole from 3 COGO points.
UFLS61P | Ufls/UflsSingleManhole.cs | Command Line / Q1 Palette | Creates a 1P manhole from 1 COGO center point.
UFLS6PC | Ufls/UflsSingleManhole.cs | Command Line / Q3 Palette (UFLS tab) | Creates a manhole from 3 picked / snapped points.
UFLS7 | Ufls/UflsStructure.cs | Command Line / Q1 Palette | Traces the INNER wall footprint and auto-creates the OUTER wall using the selected wall thickness.
UFLS7PC | Ufls/UflsStructure.cs | Command Line / Q3 Palette (UFLS tab) | Traces the INSIDE wall footprint using point-cloud 3D osnap settings, then auto-creates the OUTSIDE wall.
UFLS8 | Ufls/UflsStructure.cs | Command Line / Q1 Palette | Traces the OUTER wall footprint and auto-creates the INNER wall using the selected wall thickness.
UFLS-DROP-INLET | Ufls/UflsDropInlet.cs | Command Line / Q1 Palette | Native .NET drop-inlet creation workflow.
UFLS-3PCIRCLE | Ufls/UflsStructure.cs | Command Line / Q3 Palette (UFLS tab) | Creates a 3-point circle on layer 0 at elevation 0.0 with temporary pick markers and snaps OFF.
UFLS-3PRECT | Ufls/UflsStructure.cs | Command Line / Q3 Palette (UFLS tab) | Creates a square 3-point orthogonal closed polyline on layer 0 at elevation 0.0 with temporary pick markers and snaps OFF.
DI_CENTER_TEST | Ufls/UflsDropInlet.cs | Command Line | Helper / test command for drop-inlet center logic.
UFLS-REVCLOUD | Ufls/UflsPalette.cs | Command Line / Q1 Palette | Wrapper command that prompts for cloud size and then calls the matching legacy revcloud routine.
UFLS-LATERAL-SINGLE | Ufls/UflsLaterals.cs | Command Line / Q1 Palette | Single lateral workflow: ordered COGO-point selections from lot toward main, uses the last selected point as main reference only, offsets only the lateral shots, projects the connection to the nearest main centerline on V-SURV-PIPE-CNTR, creates a 3D lateral centerline, and adds the lateral directly into the existing sewer network whose name contains -SSWR-E using CLV_PVC 4" PVC parts from the assigned parts list.
UFLS-LATERAL-ALL | Ufls/UflsLaterals.cs | Command Line / Q1 ADJUST Palette | Auto lateral workflow: finds WYE shots by description, builds a perpendicular search line from the nearest main, prompts for a user-defined search half-width and search half-length, auto-creates one-sided groups, and sends ambiguous two-sided groups to aligned QA polygons on V-SURV-RDLN for manual review.
SD-JUNCTION-SIZE | Ufls/UflsSdJunctionSizeTest.cs | Command Line / Q1 ADJUST (`STORM JUNCTION STRUCTURE`) | Test workflow for SD-JUNCTION structures: reads a closed inner-wall polyline, computes width / length, ensures the closest matching built-in size exists in the selected structure family / parts list, and attempts to swap the selected structure to that size.
UFLS-ADJ-SD-SINGLE / UFLS-ADJ-JNCT-SINGLE | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | Moves one selected storm-drain junction structure to the matched closed inside-wall polyline target on `V-SURV-STRC-INNR-2D~~`, applies best-fit footprint rotation, and allows an optional explicit target-polyline pick for alignment.
UFLS-ADJ-SD-ALL / UFLS-ADJ-JNCT-ALL | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | Scans closed inside-wall polylines on `V-SURV-STRC-INNR-2D~~`, finds nearby storm-drain junction structures, and moves / rotates them to the footprint targets.
UFLS-ADJ-DI-SINGLE | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | Moves one selected drop inlet structure to the nearest `UFLS_DI_MARK` marker and applies the marker rotation.
UFLS-ADJ-DI-ALL | Ufls/UflsAdjustCommands.cs | Command Line / Q1 ADJUST | Scans `UFLS_DI_MARK` markers, finds nearby drop inlet structures, and moves / rotates them to those marker targets.



PDFVIEW | PdfViewer/PdfViewerCommands.cs | Command Line (removed from Q4 MAPPING) | Opens the dockable Map Review PDF Viewer, supports named plan mappings and reference categories, follows model-space pan/zoom, and provides Return to Current.
PDFC | Native AutoCAD command | Q4 > MAPPING > TOOLS (`PDF CLIP`) | Starts the native PDF clipping command.
MAPREVIEW | PdfViewer/PdfViewerCommands.cs | Command Line | Alias for `PDFVIEW`.

------------------------------------------------------------
PALETTE NOTES
------------------------------------------------------------

- `UFLS.Q1` / `Q1` (legacy alias `UFLS.Q11`), `Q2`, `PCT.Q3`, and `Q4` are the primary in-CAD palette entry commands.
- Palette buttons dispatch the same command names through `SendStringToExecute`, keeping command-line and palette access aligned.
- Current command-launcher palette standard for future Q-menu work: 7.0 pt button/section text, 256 px command rows, 24 px row height, per-tab vertical scrolling enabled, and no horizontal scrolling. Default/minimum sizes are Q1 `360 x 760` / `320 x 560`, Q2 `340 x 700` / `300 x 540`, Q3 `320 x 600` / `280 x 480`, Q4 `340 x 700` / `300 x 540`, and GIS CREATE DATA `340 x 700` / `300 x 540`. New PaletteSet hosts should call `Shared/PalettePositionHelper.ConfigureSize(...)` during creation and `ShowNearAutoCadWindow(...)` when opened. The helper applies the CAD-window-relative startup position only once per Civil 3D session for each PaletteSet, then leaves the palette at the user-moved session location on later command calls. First-open offsets are staggered by menu group: Q1/UFLS starts at the base point, Q2/GIS offsets down/right, Q3/PCT offsets farther down/right, Q4/SURVEY offsets farther down/right again, and GIS CREATE DATA opens farther right of Q2.
- Q1 now includes a `LAYERS` tab with `REMOVE DUPLICATE STRC LAYERS` and `UPDATE LAYER STANDARDS`.
- `UFLS-MH-DIALOG` is palette-internal routing handled in `UflsPalette.cs`; it launches the 3P manhole options dialog and then calls `UflsManholeAutoCreate.RunFromPalette(...)`.
- `UFLS-MH1P-DIALOG` is palette-internal routing handled in `UflsPalette.cs`; it launches the 1P manhole options dialog and then calls `UflsManholeAutoCreate.RunFromPalette1P(...)`.
- `UFLS-DROP-INLET` is handled as a direct native .NET call from the palette button, even though the same command is also callable from the command line.
- Q1 ADJUST now uses `SEWER MAIN - MOVE`, `SEWER LATERAL`, `STORM JUNCTION STRUCTURE`, `STORM DRAIN - MOVE`, and `SWAP MATERIAL`, with `RESIZE JUNCTION` separated from the storm-drain move tools and the four pipe material swap commands grouped together. Q4 now hosts the survey-map registration prototype. 
- Q1 CHECK now labels the manhole buttons as `3P MANHOLE - ALL`, `3P MANHOLE - SINGLE`, `1P MANHOLE - ALL`, and `1P MANHOLE - SINGLE`, keeps `STRC-INNER WALL` / `STRC-OUTER WALL` directly beneath them, retains `STUB MARKER`, and keeps `3P CIRCLE`, `3P RECTANGLE`, `NOTE`, and `LEADER`.

------------------------------------------------------------
NEW IN THIS REVISION
------------------------------------------------------------

- Added shared CAD-window-relative initial placement for Q1/UFLS, Q2/GIS, Q3/PCT, Q4/SURVEY, GIS CREATE DATA, and SURVEY PHOTO REVIEW palettes through `Shared/PalettePositionHelper.cs`. Q2/Q3/Q4 first-open offsets are staggered so newly opened menus are easier to see. SURVEY PHOTO REVIEW also exposes `VIEWPHOTOS` and `VIEW-PHOTOS` aliases for CLV menu launch paths.
- Applied the compact CAD palette sizing/text standard to Q1, Q2, Q3, Q4, and GIS CREATE DATA. This is a presentation-only change to PaletteSet defaults, command-row sizing, and control fonts; command routing is unchanged.

- Added `Ufls/UflsLayerMaintenance.cs` with `.NET` replacements for the legacy `MERGE-STRC` and `LayerStatesUpdate` LISP routines.
- Added `Ufls/UflsRedlineBlocks.cs` with `UFLS-REDLINE-NOTE` and `UFLS-REDLINE-LEADER` block insert-and-explode commands.
- Added Q11 `LAYER MAINTENANCE` tab with `REMOVE DUPLICATE STRC LAYERS` and `UPDATE LAYER STANDARDS` buttons.
- Updated Q11 CHECK `REDLINE` with `NOTE` and `LEADER`, moved structure trace buttons into `2D LINEWORK`, renamed `STUB` to `STUB MARKER`, and added `3P CIRCLE` / `3P RECTANGLE`.
- Updated Q3 so all button captions are uppercase, `GENERAL MARKER` is centered on the UFLS tab, `TRACE INSIDE` now reads `STRC-INNER WALL`, and `LOCATE MANHOLE` now sits directly below it.
- Updated `UFLS-DROP-INLET` source-form button text from `IN-HOUSE` / `OTHERS` to `4 POINT` / `2 POINT`.

### Maintenance Notes

- Current maintenance pass focused on compile cleanup, nullable cleanup, Autodesk reference-warning suppression, and the `UFLS7` / `UFLS8` Enter-key point-input completion fix without changing command names or palette routing.

- Maintenance: `UFLS-LATERAL-SINGLE` was compile-stabilized after initial introduction by removing the `Label` type ambiguity and correcting `Polyline3d` point collection creation.

- Maintenance: `UFLS-LATERAL-SINGLE` now auto-selects the nearest main centerline on `V-SURV-PIPE-CNTR`, creates the 3D lateral centerline, and adds the lateral directly into the existing sewer network without creating a temporary lateral network or splitting the main pipe.


## 2026-03-09.10 Maintenance

- Resolved the `Ufls/UflsLaterals.cs` ambiguous `DBObject` compile error by explicitly using the AutoCAD `DBObject` type for parts-list size reflection.

- `UFLS-LATERAL-SINGLE` - Creates 3D lateral centerline geometry and adds pipe segments directly into the target sewer network (`-SSWR-E`) using Civil 3D pipe-network APIs.

- `UFLS-LATERAL-SINGLE`
  - Manual lateral workflow that creates the 3D lateral centerline and adds pipe segments into the existing sewer network. Current implementation uses reflection-based network access for Civil 3D compile compatibility.


## 2026-03-09 UI / Manhole / Adjust updates
- `UFLS6` — 3P single manhole create from 3 picked COGO points; infers 48/60/72 visibility from picked point descriptions when available.
- `UFLS61P` — 1P single manhole create from one picked COGO center point; uses the picked point directly as the insertion center and infers 48/60/72 visibility from that point description when available.
- `UFLS-ADJ-PIPE-AUTO` / `UFLS-ADJ-PIPE-ALL` — Auto-matches Civil 3D pipes to surveyed LINE or 3D POLYLINE centerlines on `V-SURV-PIPE-CNTR`.
- `UFLS-ADJ-PIPE-SINGLE` — User selects one Civil 3D pipe; the best surveyed LINE or 3D POLYLINE centerline on `V-SURV-PIPE-CNTR` is found automatically and applied.
- `UFLS-ADJ-MH-AUTO` / `UFLS-ADJ-MH-ALL` — Auto-moves nearby sewer structures, including stub/null-structure targets, to `UFLS_MH_MARK` and `UFLS_STUB_MARK` blocks using direct structure-position writes.
- `UFLS-ADJ-MH-SINGLE` — User selects one sewer structure; nearest `UFLS_MH_MARK` or `UFLS_STUB_MARK` is found automatically and the structure XY is updated while preserving Z.

- `SD-JUNCTION-SIZE` / `UFLS-SD-JUNCTION-SIZE` - Reads a closed inner-wall polyline, ensures a matching SD-JUNCTION part size in the active structure family, preserves the source structure style where possible, and swaps the selected structure to the matched size.


## 2026-03-11 - palette width standardization + Q1 rename
- Standardized palette widths across Q2 / Q3 / Q1 so button layouts stay visually uniform.
- Widened the Q3 button rows so the `TRANSPARENCY` label stays on one line.
- Renamed the primary UFLS palette command from `UFLS.Q11` to `UFLS.Q1` and kept `UFLS.Q11` as a legacy alias.
- Renamed the UFLS layers tab from `LAYER MAINTENANCE` to `LAYERS`.
- Centered all single-button captions across the palette UIs.


## 2026-03-12 - GIS import setup
- `Q2` - Opens the GIS palette. The GIS tab includes `DATA` > `IMPORT GIS`, coordinate-system reference tools, HTML survey report, and XDATA/cache inspection tools. The import dialog offers both GIS datasets (Parcels, Street Centerlines, Sewer Pipes, Sewer Structures, Storm Pipes, Storm Structures) and SURVEYED cache datasets (Sewer Pipes, Sewer Structures, Storm Pipes, Storm Structures). `OD INSPECT` is no longer shown on the palette.
- `CLV-GIS-IMPORT` - Imports selected CLV GIS datasets into the current drawing. The command always uses prebuilt dataset DWG cache first when available, then falls back to direct SHP import, clips to the selected boundary, syncs / corrects GIS layer settings, and runs duplicate cleanup.
- `CLV-GIS-CACHE-STATUS` - Reports expected cache DWG paths for the active drawing coordinate system, shows the raw Map 3D coordinate-system value when available, and confirms whether the optional GIS layer-master DWG is available.
- `CLV-GIS-CLEANUP` - Removes exact duplicate imported GIS linework on the CLV GIS line layers after import.
- `CLV-GIS-OD-INSPECT` - Loads `CLV_GIS_OD_HELPERS.lsp` only from `\\ci.las-vegas.nv.us\pw_data_depot\PW_AutoCAD_Support\2026_Civil3D\Lisp\Lisp` and launches the ADE-backed `CLV-GIS-OD-INSPECT-LSP` routine so OD diagnostics reflect the same Object Data tables and fields shown in the Map 3D Properties palette.
- `CLV-GIS-OD-COPY` - ADE/LISP helper command resolved only from the shared Civil 3D Lisp server path for manual Object Data copy from one entity to another when users want to verify or repair GIS OD outside the join routine.
- `CLV-GIS-DI-EXPLODE` - Prompts for a drop inlet block, explodes it in place, deletes marker / curb / text remnants, moves the exploded inner/outer linework onto `C-STRM-STRC-INNR` and `C-STRM-STRC-E`, then queues ADE/LISP OD copy from the aligned imported `Structures` point to all eligible exploded outer structure entities created from the selected drop inlet block.
- `CLV-GIS-JS-FROM-POINT` - Prompts for a single imported `Structures` point, automatically finds the paired closed junction-structure outer and inner polylines around that point, moves them to `C-STRM-STRC-E` and `C-STRM-STRC-INNR`, then queues ADE/LISP OD copy from the selected point to the detected outer polyline.


### GIS import notes
- CLV-GIS-IMPORT now defaults to cache-first behavior with no cache checkbox in the dialog.
- The import dialog no longer shows the cache note text and now starts with Sewer Pipes, Sewer Structures, Storm Pipes, and Storm Structures unchecked.
- Cache selection now probes drawing GeoData first and then broader Map 3D coordinate/projection members, normalizes the detected drawing coordinate system to the CLV cache folders (`NV83.NCRS-LVF` vs `NV83.NCRS-LVHEF`), and then chooses the dataset DWG.
- The import dialog was enlarged so the dataset list and OK / CANCEL buttons are visible in the palette workflow.
- GIS layers are synced from the optional CLV GIS layer-master DWG at `\ci.las-vegas.nv.us\pw_data_depot\PW_GRID_City\000-City\GIS\_CLV_CACHE\_MASTER\CLV_GIS_LAYER_MASTER.dwg` when available, then corrected with fallback CLV layer settings.
- Structure cache imports now sync `PDMODE` and `PDSIZE` from the source cache DWG so imported points display like the cache/source drawing.
- Cache clipping uses boundary-extents prechecks to reduce unnecessary curve splitting and improve large-dataset import speed.
- GIS UI WinForms layout uses explicit System.Windows.Forms.FlowDirection aliases to avoid AutoCAD namespace conflicts.



- GIS palette commands that require interactive picks now attempt to push focus back to the drawing view before prompting so the pickbox appears without an extra click in most cases.


## SURVEY-AUTO-CLOSURE
- Q4 Survey Mapping Phase 3 boundary closure assistant.
- Palette: Q4 > MAPPING > BOUNDARY > `AUTO CLOSURE`.
- Phase 3 adds Q4 > MAPPING > BOUNDARY button: `CONSTRAINTS`. The dialog manages in-session constraints, highlights constrained LINE/ARC geometry, and lists the active rules before running AUTO CLOSURE.
- Supports selected straight AutoCAD LINE chains or one open lightweight POLYLINE with straight and bulged arc segments.
- Prompts for a traverse start point after linework selection.
- Default adjustment preserves original line bearings and applies the closure correction by changing only straight segment lengths; curve bulges/radii are held and translated with the adjusted chain.
- Reports existing misclosure, traverse length, start point, end point, closure vector bearing, relative precision ratio, PPM error, max segment length change, max bearing change, worst adjusted segment, and total absolute bearing adjustment before asking for confirmation.
- Moves original selected linework to `V-SURV-MAP~-ORIG` and creates the adjusted overlay on `V-SURV-MAP~-ADJ~` instead of directly altering the original geometry.
- Does not use or create LISP helpers.

- Q4 Survey Mapping review tools for AUTO CLOSURE output.
- Palette: Q4 > MAPPING > REVIEW.
- Provides in-session modelspace report, marker, goto, and clear-review tools for the last AUTO CLOSURE run. The report includes original/adjusted/delta area values, arc radius values, offset constraint values, and numbered review markers using one consistent size per closure run.
- Does not use or create LISP helpers.

## SURVEY-BESTFIT-MAP
- Q4 `MAP TRANSFORM` routine for rigid XY best fit of a survey map/xref to field control points.
- The initial run collects Survey/Map point pairs and stores the original map/xref insertion point and rotation when the transform is finalized.
- Finalized pair history is persisted in the selected block reference extension dictionary as `CLV_MAP_TRANSFORM_SESSION`, including Survey/Map coordinates, labels, survey entity handle when available, and the CONTROL state.
- Selecting a map/xref that already has saved history opens the same review grid with the prior pairs restored. CONTROL rows can be checked/unchecked, `Remove Selected` deletes unwanted pairs, and `Add Pair` returns to Civil 3D for one additional Survey/Map selection before reopening review.
- New map points added after a prior transform are inverse-mapped to the stored original map basis so all pairs remain in one consistent coordinate system.
- `Apply Updated Transform` recomputes and sets the map/xref from its saved original placement rather than transforming the already-transformed placement again, preventing cumulative transform error.
- At least two CONTROL rows are required. Each completed application writes the normal CSV residual report.
- No separate redo/new-transform command or button is used.

## GIS
- `CLV-GIS-PIPE-OFFSET-OD`
  - Select imported pipe centerlines, read Map Object Data field `InsideDiameter`, and create offsets on both sides at `InsideDiameter / 2` when the diameter is `1.0'` (12") or larger.

- `CLV-GIS-PIPE-OFFSET-OD` loads the shared ADE OD helper from the server path and uses ADE OD access instead of relying on the .NET OD reflection path.


- `CLV-GIS-PIPE-OFFSET-OD`
  - Runs the basic Map OD pipe offset routine through the shared helper at `\\ci.las-vegas.nv.us\pw_data_depot\PW_AutoCAD_Support\2026_Civil3D\Lisp\Lisp\CLV_GIS_PIPE_OD_OFFSET.lsp`, with no local packaged fallback. The .NET wrapper now follows the same pattern as `CLV-GIS-OD-INSPECT`: it queues the helper LISP load first, then launches `CLV-GIS-PIPE-OFFSET-OD-LSP` as a separate command-line command.


- `CLV-GIS-STRM-AUTO` — Batch storm-structure automation. Pass 1 converts supported drop inlet blocks to GIS structure linework and queues OD copy. Pass 2 processes remaining junction structures from remaining `Structures` points.

- `CLV-GIS-PIPE-OFFSET-OD` — reads GIS Object Data `InsideDiameter`, offsets qualifying pipe centerlines to both sides, moves centerline to `C-STRM-PIPE-CNTR-E`, moves created wall offsets to `C-STRM-PIPE-E`, and attempts automatic endpoint connection to nearby `C-STRM-STRC-INNR` structure walls.


- `CLV-GIS-STORM-GIS` - Runs storm structures auto, then runs the all-pipes storm pipe OD offset pass.
- `CLV-GIS-PIPE-OFFSET-OD-ALL` - Loads the shared pipe OD helper and runs the all-pipes storm pipe offset command.
- `Q1` - UFLS palette GIS tab now groups buttons under `STORM DRAIN`, `SEWER`, `OBJECT DATA`, `CLEANUP`, and `EXPORT`. The storm buttons are `GIS PREP - ALL`, `JUNCTIONS AND INLETS - ALL`, `DROP INLET - SINGLE`, `JUNCTION STRUCTURE - SINGLE`, and `PIPE`; the sewer section exposes `GIS PREP - ALL`, `MANHOLE`, and `PIPE`; the new `OBJECT DATA` section exposes `XFER OBJECT DATA`; `ERASE POINTS` remains under `CLEANUP`; and `FINALIZE STRUCTURES` / `FINALIZE PIPES` live under the `EXPORT` section.
- `Q2` - Retired `JOIN CENTERLINES` is no longer defined or shown on the GIS palette.

- `CLV-GIS-TRIM-INSIDE` - ADD TO DATABASE > TOOLS > `TRIM INSIDE`. Select one closed structure boundary, then trims only storm/sewer pipe wall linework on `C-STRM-PIPE-E` and `C-SSWR-PIPE-E` inside that boundary. Runs single-boundary mode directly; centerline layers such as `C-STRM-PIPE-CNTR-E` and `C-SSWR-PIPE-CNTR-E` are ignored.
- `CLV-GIS-PIPE-EXTEND` - Select one pipe wall near the end to adjust; moves the nearest endpoint to the closest `C-STRM-STRC-INNR` wall.
- `CLV-GIS-PIPE-TRIM` - Select one pipe wall near the end to adjust; moves the nearest endpoint to the closest `C-STRM-STRC-INNR` wall.



### Survey Auto Closure Review

| Command | Palette | Description |
|---|---|---|
| `SURVEY-CLOSURE-ADD-CONSTRAINT` | Q4 > MAPPING > BOUNDARY | Adds an in-session constraint for the next standalone LINE/ARC AUTO CLOSURE run. |
| `SURVEY-CLOSURE-LIST-CONSTRAINTS` | Q4 > MAPPING > BOUNDARY | Lists current in-session closure constraints. |
| `SURVEY-CLOSURE-CLEAR-CONSTRAINTS` | Q4 > MAPPING > BOUNDARY | Clears current in-session closure constraints. |
| `SURVEY-CLOSURE-REPORT` | Q4 > MAPPING > REVIEW | Opens the in-session AUTO CLOSURE segment report window. |
| `SURVEY-CLOSURE-MARKERS` | Q4 > MAPPING > REVIEW | Creates same-size numbered review markers on `V-SURV-MAP~-REVIEW`. |
| `SURVEY-CLOSURE-GOTO` | Q4 > MAPPING > REVIEW | Prompts for a segment number, selects original/adjusted geometry, and zooms to it. |
| `SURVEY-CLOSURE-CLEAR-REVIEW` | Q4 > MAPPING > REVIEW | Removes review marker objects from `V-SURV-MAP~-REVIEW`. |

- `SURVEY-AUTO-CLOSURE` - Phase 2C Fix 2: tangent ARC corners between LINEs are adjusted as true fillets for review output.

- `SURVEY-CLOSURE-ADD-CONSTRAINT` / `SURVEY-CLOSURE-LIST-CONSTRAINTS` / `SURVEY-CLOSURE-CLEAR-CONSTRAINTS` - Phase 3 in-session closure constraints for standalone LINE/ARC boundary runs.

### Survey Auto Closure Phase 3A Notes
- `SURVEY-CLOSURE-CONSTRAINTS` supports stackable in-session constraints. Applying LOCK BEARING and LOCK LENGTH to the same segment now creates a fixed-vector segment. Phase 3B adds reference constraints for parallel, fixed offset, and perpendicular control geometry.

### AUTO CLOSURE Phase 3A Fix 1
- `SURVEY-CLOSURE-CONSTRAINTS`: stackable `LOCK BEARING` + `LOCK LENGTH` fixed-vector behavior now has priority over tangent arc fillet trimming during `SURVEY-AUTO-CLOSURE`.

- `CLV-PHOTO-REVIEW` / `VIEWPHOTOS` / `VIEW-PHOTOS` - Opens SURVEY PHOTO REVIEW using the shared CAD-window-relative first-open/session-preserved PaletteSet placement. The photo-review map preview uses OpenStreetMap/Esri tile downloads with TLS/proxy-aware request handling and keeps `OPEN MAP` routed to the external Google Maps pin.


- DRAW TIE LINE now restores the user's previous current layer after the native LINE command ends or is cancelled.

## Subdivision linework (command line only)

- `CLV_SUBDIV_SITE_SETTINGS` / `SUBDIV-SITE-SETTINGS` / `SUBDIVISION-SITE-SETTINGS` — Opens subdivision project defaults for typical road width, cul-de-sac radius, cul-de-sac tie-in radius, and curb return radius.
- `CLV_SUBDIV_ROADS` / `SUBDIV-ROADS` / `SUBDIVISION-ROADS` — Generates road-edge offsets from selected centerline geometry using the current SITE SETTINGS typical road width. Legacy road-edge aliases remain supported.
- `CLV_SUBDIV_CULDESAC` / `SUBDIV-CUL-DE-SAC` / `SUBDIV-CULDESAC` / `SUBDIVISION-CUL-DE-SAC` — Creates a cul-de-sac bulb circle from a picked centerline endpoint using editable defaults.
- `CLV_SUBDIV_INTERSECTION` / `SUBDIV-INTERSECTION` / `SUBDIVISION-INTERSECTION` — First-pass straight-road intersection return arc helper using the SITE SETTINGS curb return radius. Legacy intersection-return aliases remain supported.
- `CLV_SUBDIV_LOT_LINES` / `SUBDIV-LOT-LINES` / `SUBDIVISION-LOT-LINES` — Creates repeated lot-line offsets at a typical spacing toward a selected stop point. Legacy LOT LINES aliases remain available.

### LEGALDESC / CLV-LEGAL-DESCRIPTION — POC Tie and Text Styles (updated 2026-07-22)
When POC and POB are separate, the command now prompts for connected LINE/ARC tie courses from the selected POC endpoint to the POB. The palette lists tie courses as T1, T2, etc. before boundary courses and generates the commencement calls from that geometry. The Text Style dropdown selects built-in or office-defined wording embedded in the DLL from the project source file `Reference/LegalDescriptionTextStyles.json`. Tie courses do not affect boundary closure or area.

### LEGALDESC wording library update (2026-07-22)
- `DESCRIPTION OPTIONS` stores the introductory paragraph, POC description, POB description, and optional area-statement override.
- Text-style presets control commencement, final tie/POB, boundary closing, curve, and area wording.
- Generated legal text and linked MText are ALL CAPS.

### Legal Description palette actions
- `EXPORT LEGAL DOCX` — prompts for document metadata and creates a formatted Word document from the City Surveyor template. This is a palette action within `LEGALDESC`, not a separate AutoCAD command.

### LEGALDESC wording enhancements
The existing `LEGALDESC` / `CLV-LEGAL-DESCRIPTION` workflow now includes automatic curve classification, independent commencement/POB wording selections, and course-level relationship phrases. No new command alias was added.

### LEGALDESC option update (2026-07-22)
- Existing `LEGALDESC` palette now retains Description Options selections and supports SF, ACRES, or BOTH for area output. No command aliases changed.

- `LEGALDESC`: Description Options retain saved wording selections and provide square-feet/acres/both area output choices.
- `LEGALDESC` area output uses thousands separators for generated square-foot values.

### LEGALDESC saved-session startup

`LEGALDESC` checks the drawing Named Objects Dictionary for the saved legal-description session. If one exists, it prompts `[Open/New] <Open>` before any entity selection. `Open` restores the session in the palette; `New` begins a replacement session. `LEGALDESC-OPEN` remains available as the direct reopen command.


### LEGALDESC palette review update (2026-07-22)
- Existing `LEGALDESC` and `LEGALDESC-OPEN` commands now provide split travel/destination relationship fields and synchronized CAD/text highlighting. No command aliases were added.

- LEGALDESC curve review now displays independent Curve IN and Curve OUT tangency classifications and reports start/end radial bearings when the applicable connection is non-tangent.

### LEGALDESC — Structured City Surveyor Land Description and DOCX Formatting
- Description Options now provides structured quarter, section, township, and range values for the standard City Surveyor Land Description paragraph.
- DOCX export preserves right-side date, BY, and P.R. BY placement from the embedded Word template.
- Standalone `BEGINNING` text is no longer automatically bolded; complete approved phrases remain formatted.

### Legal Description DOCX formatting note (2026-07-22)
- `LEGALDESC` / `CLV-LEGAL-DESCRIPTION`: `EXPORT LEGAL DOCX` now preserves the exact embedded City Surveyor Word-template layout and Arial 12-point formatting.


### MAP TRANSFORM history verification
- `SURVEY-BESTFIT-MAP` / `UFLS-BESTFIT-MAP`: revised editable-history build identifies itself as `2026.08.06-HISTORY-R3` at command start, temporarily restores recalled maps to their original pre-transform placement while editing, recreates numbered saved-pair markers, and verifies history persistence after Finalize.


