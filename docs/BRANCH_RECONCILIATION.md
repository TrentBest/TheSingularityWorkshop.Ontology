# Branch Reconciliation

## Follow-up verification — 2026-12-12 (latest exact head)

**Current development head:** `4da5c47f43e9d688e5fe0bcbfc50342e10577643`.

- [Build/test/package run #48950009892](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48950009892) passed on this exact head. The normal build, tests/coverage, package artifact creation, and MicroBundleDomain source-integration build/tests all succeeded. NuGet publication was skipped.
- [Pages artifact run #48949686691](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48949686691) passed site build/validation and artifact upload on `07b8f18d1009149c5b5d286223d7758f94537c2c`; deployment was skipped by the explicit gate. This is validated artifact evidence, not a public deployment. No site source changed after that artifact; later changes are documentation-only.
- [Sith Policy run #48950009851](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48950009851) failed because the live branch inventory remains four branches rather than exactly `development` and `master`.
- The live branch inventory is `development` (`4da5c47`), `master` (`5a4e21e`), `chore/standardize-ci-ontology` (`f8b4111`), and `docs/readme-standard` (`61bb766`). PR #2 and #3 remain owner-controlled; no PR state or branch was changed.
- No package publication, Pages deployment, PR merge/closure, branch deletion, or `master` modification occurred.

## Live re-audit — 2026-12-12

**Audited development snapshot:** `4da5c47f43e9d688e5fe0bcbfc50342e10577643` (latest verified development head). This update records live remote refs, PR dispositions, and the latest completed exact-head workflow evidence. It is not authorization to merge/close PRs, delete branches, rewrite `master`, publish packages, or deploy Pages.

### Current remote branch inventory

The live GitHub branch endpoint returns four branches:

| Branch | Current head | Finding |
|---|---|---|
| `development` | `4da5c47f43e9d688e5fe0bcbfc50342e10577643` | Active source branch |
| `master` | `5a4e21e400604b0e6edf569efd05c0c87d3672b2` | Preserve as published-state branch; do not rewrite |
| `chore/standardize-ci-ontology` | `f8b4111174d0b51f12e6fdb855679d35ad17c042` | Extra branch; open draft PR #2 |
| `docs/readme-standard` | `61bb7667081b23133f95d9aceb95432c5b8fe948` | Extra branch; open PR #3 |

The permanent two-branch Sith policy remains unmet. No branch is authorized for automatic deletion.

### Open PR disposition review

Both open PRs still target the old `development` base `dfc3852ec35c227f6c3c584b2cf124ad9014b5c3` and have not been updated since 2026-10-08.

- **PR #2 — standardize .NET CI (draft):** its workflow patch removes the current manual publish input and live branch-inventory gate, omits the current MicroBundleDomain source-integration job, and pins .NET 8 instead of the current .NET 10. The current `development` workflow already contains the stronger source-integration and fail-closed publication boundary. **Recommendation: do not merge; owner may close after review.**
- **PR #3 — README quick start (ready):** its README material is now superseded by the current README's .NET 8/.NET 10 guidance and current architecture links. Its workflow patch is an older publish-gate change and it shares the obsolete base. **Recommendation: do not merge as-is; owner may close after review.**

These are recommendations only. PR state and head branches remain untouched. Once the owner closes/dispositions the PRs, branch deletion must be a separate explicit manual action.

### Exact workflow evidence

- [Build/test/package run #48949686526](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48949686526) completed successfully on source `07b8f18d1009149c5b5d286223d7758f94537c2c`. Build, tests/coverage, package artifact creation, and MicroBundleDomain source-integration build/tests passed. NuGet publication was skipped.
- [Ontology Archive Pages run #48949686691](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48949686691) completed successfully on source `07b8f18d1009149c5b5d286223d7758f94537c2c`. Static-site build/validation and artifact upload passed; deploy was skipped by the explicit publication gate. This is a validated artifact, not a public deployment.
- [Sith Policy run #48949686552](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48949686552) failed on that same source because four branches remain instead of exactly `development` and `master`.
- The latest documentation-only head `4da5c47` is now verified by [#48950009892](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48950009892); all build/test and source-integration jobs passed.

### Architecture and Pages handoff

The 2026-12-12 increment adds a consumer-backed design note for SURPS Character Studio. It identifies the actual catalog/picker seam and explicitly blocks implementation until SURPS issue #7 finalizes character identity/extensions and City supplies a canonical resident record. The note also distinguishes complete address serialization from the readable URI-like `ToString()` display, which omits the index.

The Archive's machine-readable experience now classifies optional SURPS semantic-address round-trip integration as planned. Pages build/validation does not imply that the consumer integration exists. StoryBuilder coordination is recorded in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21); no StoryBuilder source, canon, or destination manifest was changed.

### Owner actions required

1. Review and close/disposition stale PRs #2 and #3.
2. Manually delete noncanonical branches only after their PRs are resolved and the owner is ready.
3. Re-run live branch inventory and Sith Policy after manual cleanup.
4. Keep `master` unchanged until authoritative published-package source provenance is recovered.
5. Separately authorize Pages deployment or NuGet publication; neither is implied by successful build or artifact validation.

---

## Live re-audit — 2026-12-10

**Audited development snapshot:** `75e58507ab2865ffe752016e898fb55dd63c6537`. This is a read-only snapshot of live refs and exact workflow evidence; it does not authorize PR closure, branch deletion, ref movement, release, package publication, or Pages deployment.

### Current remote branch inventory

The live GitHub branch endpoint returns four branches:

| Branch | Current head | Finding |
|---|---|---|
| `development` | `75e58507ab2865ffe752016e898fb55dd63c6537` | Active source branch |
| `master` | `0c34adeb7b475553e26de8a6e9f8d7ee58b4b000` | Preserve as published-state branch; do not rewrite |
| `chore/standardize-ci-ontology` | `f8b4111174d0b51f12e6fdb855679d35ad17c042` | Extra branch; PR #2 remains open/draft |
| `docs/readme-standard` | `61bb7667081b23133f95d9aceb95432c5b8fe948` | Extra branch; PR #3 remains open |

The permanent two-branch Sith policy is still unmet. PR #2 is open and draft; PR #3 is open and not draft. Their head branches remain owner-controlled. No branch is authorized for automatic deletion.

### Exact workflow evidence for the audited snapshot

- Build, test, and package run [#48469779719](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48469779719) completed successfully on the exact audited head. The `build-and-test` job passed build, tests/coverage, package creation, and artifact uploads. The MicroBundleDomain `source-integration` build and tests also passed. NuGet publication was skipped; no package was published.
- Sith Policy run [#48469779745](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48469779745) failed on the same head because four branches exist rather than exactly `development` and `master`.
- Ontology Archive Pages run [#48469780127](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/48469780127) built and validated the site and uploaded the artifact from the exact audited head. Its deploy job was skipped by the explicit publication gate. This is **validated artifact evidence, not a public deployment**.
- The Pages workflow requires a manual `workflow_dispatch` with `deploy=true` on `development`. Do not invoke that gate without separate owner authorization.

### Current architecture and consumer gate

The implemented package surface remains independently versioned definitions, scalar/N-dimensional indexes and bounded row-major spaces, qualified semantic addresses with lossless JSON interchange, string-predicate relationships, half-open ranges, coverage metadata, and local in-memory coexistence.

The new [Semantic Identity, Observations, and Evidence design](SEMANTIC-CLAIMS-DESIGN.md) now makes explicit that `OntologyAddress` is a qualified semantic location, not a separate concept inventory. Multiple classification memberships, individual records, observations, candidate interpretations, assertions, evidence references, and provenance lifecycle remain design work. There is still no demonstrated consumer requiring nested composition, typed predicate identity, or those claim-lifecycle records. Do not add speculative public API merely to make the feature list appear complete.

The Archive and its machine-readable Experience declaration now classify these capabilities as planned and link the design note. The static visitor experience remains an illustrative walkthrough, not a live registry, query, traversal, inference, or verification service.

### Owner actions required

1. Review and explicitly disposition open PRs #2 and #3.
2. Manually delete noncanonical branches only after their PRs are resolved and the owner is ready.
3. Re-run live branch inventory and Sith Policy after manual cleanup.
4. Keep `master` unchanged until authoritative published-package source provenance is recovered.
5. Separately authorize Pages deployment or NuGet publication; neither is implied by successful build or artifact validation.

## Live re-audit — 2026-12-07

This section supersedes the historical inventory and dispositions below. It is a read-only audit of the current remote refs and workflow evidence; it does not authorize PR closure, branch deletion, ref movement, package publication, or Pages deployment.

### Current remote branch inventory

The live GitHub branch endpoint currently returns four branches:

| Branch | Current head | Finding |
|---|---|---|
| `development` | `443c45e1caed7ba52ff954e53da96b9189af83d0` | Active source branch |
| `master` | `e30b869f6e28ecd444969b05ef4c12baa5bdcabf` | Published-state branch; do not rewrite |
| `chore/standardize-ci-ontology` | `f8b4111174d0b51f12e6fdb855679d35ad17c042` | CI-only branch; superseded by development |
| `docs/readme-standard` | `61bb7667081b23133f95d9aceb95432c5b8fe948` | README + CI branch; superseded by development |

The repository remains non-compliant with the two-branch Sith policy. The two noncanonical branches are associated with open PRs #2 and #3. Both branches are 153 commits behind development; PR #2 has one unique commit and changes only `.github/workflows/build.yml`, while PR #3 has two unique commits and changes `README.md` plus `.github/workflows/build.yml`.

### Current disposition evidence

- **PR #2 — standardize .NET CI:** its only unique file change is an older CI workflow. Development now has the active .NET 10 build/test/package workflow, coverage upload, source-integrated MicroBundleDomain build/test, and an explicitly hard-disabled NuGet publication job. The PR's workflow change is superseded.
- **PR #3 — README quick start:** its README is an older, shorter quick-start/integration guide. Development now contains a more complete guide with the current canonical nine-layer helper example, generic-vs-canonical distinction, local project reference guidance, and current ownership boundaries. Its workflow change is also superseded.
- Both PRs are still open. Their unique changes appear fully superseded by the current development branch, but the owner must explicitly decide their disposition. Do not close either PR or delete either branch automatically.

### Current master alignment

The live compare of `master...development` reports **153 commits ahead and 40 commits behind** (diverged). This is not a safe fast-forward or release-baseline alignment. Preserve both refs; do not reset, force-push, merge, or otherwise rewrite `master`. Recover authoritative publication provenance before making any release-state decision.

### Current validation and publication gates

- Development head `443c45e1caed7ba52ff954e53da96b9189af83d0` has a successful Build, test, and package run: [run 47981734946](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/47981734946). The .NET build/test/package job and the source-integrated MicroBundleDomain build/test job both passed.
- Sith Policy failed on the same head because the live branch inventory contains four branches rather than exactly `development` and `master`: [run 47981734911](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/47981734911).
- The NuGet publish job remains hard-disabled in workflow code. A successful build/package artifact is not a release and does not authorize publication.
- The Ontology Archive Pages workflow is active and its workflow file uses the pinned CiAi reusable deployer. No Pages build/deployment run was verified in this audit. Do not claim a Pages deployment has occurred.

### StoryBuilder / Pages coordination

The Ontology Archive remains the destination defined in [Ontology issue #11](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/issues/11). Its ownership and five-beat visitor journey align with [StoryBuilder's shared narrative index #21](https://github.com/TrentBest/StoryBuilder/issues/21) and shared Pages grammar #26. StoryBuilder owns canon and continuity; Ontology owns semantic identity and its implementation; the static Archive is an explanatory projection, not a live registry or inference engine. The Pages workflow's deployment path remains gated and was not invoked here.

### Owner actions required

1. Review and explicitly close or otherwise disposition obsolete PRs #2 and #3.
2. Manually delete `chore/standardize-ci-ontology` and `docs/readme-standard` only after their PRs are resolved and the owner is ready.
3. Re-run the live branch inventory and Sith Policy after manual cleanup.
4. Keep `master` unchanged until exact published-package source provenance is established.
5. Separately authorize any Pages deployment or NuGet publication; neither is implied by this audit.

---


**Audit date:** 2026-11-21  
**Repository:** `TrentBest/TheSingularityWorkshop.Ontology`  
**Policy:** exactly `master` and `development`; the owner performs all branch deletions.

This is an evidence snapshot, not permission to merge, close pull requests, delete branches, rewrite refs, publish packages, or deploy.

## Inventory snapshot

At the start of this audit, the GitHub branch endpoint returned four branches:

| Branch | Head at audit start | Role / finding |
|---|---|---|
| `development` | `c2f80d3141de9b05a50942df958f0ec9dea6cbdc` | Active development branch. .NET 10 target. |
| `master` | `395c2eb5e82752ef372a248de49d27998c213f72` | Default branch. .NET 8 target. Contains generated Sith-policy evidence commits. Release-source alignment is unresolved; see below. |
| `chore/standardize-ci-ontology` | `f8b4111174d0b51f12e6fdb855679d35ad17c042` | One unique commit relative to development; old CI workflow change. PR #2 remains open. |
| `docs/readme-standard` | `61bb7667081b23133f95d9aceb95432c5b8fe948` | Two unique commits relative to development; README quick-start/integration guide plus workflow change. PR #3 remains open. |

The repository is **NON-COMPLIANT** with the two-branch policy until the owner resolves the two extra branches.

### Follow-up commits made during this audit

- `f903b50b9e18f92ca130abfe64b925007e3252c4` — added this reconciliation record.
- `0a6ee33975ff517f33734e15c86665f5c43f5af3` — added a live Sith branch-inventory prerequisite to the NuGet publish workflow.
- The current `development` head after those commits is `0a6ee33975ff517f33734e15c86665f5c43f5af3`. The noncanonical branch heads and `master` were not changed.

## Noncanonical branch review

### `chore/standardize-ci-ontology`

- Exact head: `f8b4111174d0b51f12e6fdb855679d35ad17c042`.
- Comparison against development at audit start: 1 commit ahead, 16 behind; the only changed file is `.github/workflows/build.yml`.
- Its workflow targets .NET 8 and has a hard-disabled publish job.
- Current development has superseded this workflow with .NET 10, Codecov coverage, package artifacts, source-integrated MicroBundleDomain validation, and a separately hard-disabled publish job.
- Open PR: [#2 — chore: standardize .NET CI](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/pull/2), base `development`, head `chore/standardize-ci-ontology`. It remains open and unmerged.

**Disposition:** the branch's CI implementation appears superseded by current development, but the open PR is an unresolved repository artifact. Do not delete this branch until the owner decides the PR's disposition. It is not currently marked READY FOR OWNER DELETION.

### `docs/readme-standard`

- Exact head: `61bb7667081b23133f95d9aceb95432c5b8fe948`.
- Comparison against development at audit start: 2 commits ahead, 16 behind; changed files are `README.md` and `.github/workflows/build.yml`.
- The README adds a Visual Studio quick start and existing-project integration guidance. Those additions are not present in current development.
- The workflow change hard-disables NuGet publication; current development also has a hard-disabled publish job.
- Open PR: [#3 — docs: add Ontology quick start and integration guide](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/pull/3), base `development`, head `docs/readme-standard`. It remains open and unmerged.

**Disposition:** preserve the branch and its unique README work. It is not READY FOR OWNER DELETION. If this work is later integrated, verify the final README and workflow on development before considering deletion.

## Pull-request inventory

| PR | State | Head branch | Unique work / action |
|---|---|---|---|
| [#2](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/pull/2) | Open, unmerged | `chore/standardize-ci-ontology` | CI change superseded by current development; owner must decide PR disposition. |
| [#3](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/pull/3) | Open, unmerged | `docs/readme-standard` | Quick-start and integration documentation not yet present on development; preserve. |

No PR was merged or closed during this audit.

## Master / NuGet alignment

The NuGet profile currently lists `TheSingularityWorkshop.Ontology` version `0.1.0-alpha.2` as the latest published prerelease. Both the `master` and `development` project files inspected during this audit declare `0.1.0-alpha.3`. The `master` project targets .NET 8; `development` targets .NET 10.

Therefore this audit cannot identify either current branch head as the exact source commit for the published `0.1.0-alpha.2` package. Do not move, reset, or replace `master` based on branch equality or CI status. Before assigning released-baseline meaning to `master`, recover the exact successful alpha.2 publication commit from authoritative package/publish evidence and compare it to the current history.

## CI and Sith evidence

- The exact development head at audit start, `c2f80d3141de9b05a50942df958f0ec9dea6cbdc`, has a successful Build, test, and package workflow run: [run 43799255261](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/43799255261), created 2026-11-16.
- The Sith-policy workflow fails on the four-branch inventory, as intended. The latest inspected default-branch evaluation is [run 44741634153](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/44741634153), created 2026-11-20.
- The new publish prerequisite queries the live remote branch endpoint during an explicitly requested publish workflow dispatch. API failure or any inventory other than exactly `development` and `master` fails the prerequisite. `publish_nuget` depends on that job.
- The publish job remains explicitly hard-disabled with `&& false`; this change does not authorize or enable publication.
- A green build does not override branch policy or authorize publication.

## Owner deletion readiness

**READY FOR OWNER DELETION:** none.

| Branch | Why not ready |
|---|---|
| `chore/standardize-ci-ontology` | Its workflow is superseded, but PR #2 remains open; owner must decide whether to close it before deleting its head branch. |
| `docs/readme-standard` | PR #3 contains unique README guidance not yet present in development. Preserve or explicitly disposition that work first. |

After the owner resolves both PRs and any required documentation integration, refresh this audit from live GitHub refs and verify the inventory again. Do not infer completion from this historical snapshot.


## Follow-up status after ontology implementation and documentation work

**Follow-up date:** 2026-11-21  
**Development head at this follow-up:** `e10d9f6d621dd724cc3da0a285bc83b23e5c9827`

The live branch inventory remains four branches: `master`, `development`, `chore/standardize-ci-ontology`, and `docs/readme-standard`. The live comparison is now `development` 58 commits ahead and 24 behind `master`; the branches remain diverged. No branch was merged, reset, force-pushed, or deleted.

### Changes now present on development

- The quick-start and existing-project guidance from PR #3 has been incorporated into the development README and updated for the supported .NET 8 / .NET 10 targets.
- The canonical nine-layer model and visual are documented in `docs/NINE-LAYER-MODEL.md` and `docs/nine-layer-model.svg`.
- The ontology landscape comparison is documented in `docs/ONTOLOGY-LANDSCAPE.md`.
- `WorkshopOntologySchema` now exposes the canonical layer names/order, requires caller-supplied unique stable layer IDs, and validates nine-coordinate canonical addresses.
- The generic ontology definition/index contracts still support other layer counts and coordinate ranks.
- The illustrative `(2^{31}-1)^9` cardinality is corrected to approximately `9.71 × 10^{83}`; nine full-width `ulong` coordinates have `2^{576}` possible tuples.
- The package and test project target .NET 8 and .NET 10 for normal package builds. When `WorkshopUseRepositorySources=true`, they target .NET 10 to integrate with the current MicroBundleDomain development source, which targets .NET 10.

### Current CI and cleanup disposition

- The build/test/package workflow completed successfully on the code state at commit `fa41e90960df34b38814cc3109b154bbd7747048`, including builds/tests for both `net8.0` and `net10.0`, and source integration against MicroBundleDomain development. Subsequent changes in this follow-up are documentation-only; the latest documentation workflow is being evaluated separately.
- Sith Policy continues to fail because the live branch inventory contains four branches instead of exactly two.
- PR #3's unique quick-start content is now present on development, but PR #3 remains open and unmerged. The owner must decide its disposition.
- PR #2 remains an open draft; its .NET 8-only CI change is superseded by the current multi-target build workflow. The owner must decide its disposition.
- Neither extra branch is marked READY FOR OWNER DELETION while its pull request remains open.
- NuGet publication remains explicitly disabled. No package was published.

The release-source question remains unresolved: the exact source commit for the previously published alpha.2 package has not been recovered. Do not reset or align `master` until that evidence is established and the owner authorizes the operation.


## Live recheck after range, execution-boundary, and theory work

**Recheck date:** 2026-11-21  
**Development head:** `b4350ebe57a522889892e5a361927ccce8218966`

The branch inventory still contains exactly four refs:

| Branch | Head |
|---|---|
| `development` | `b4350ebe57a522889892e5a361927ccce8218966` |
| `master` | `395c2eb5e82752ef372a248de49d27998c213f72` |
| `chore/standardize-ci-ontology` | `f8b4111174d0b51f12e6fdb855679d35ad17c042` |
| `docs/readme-standard` | `61bb7667081b23133f95d9aceb95432c5b8fe948` |

The current `development` versus `master` comparison is **72 commits ahead / 24 behind**, with diverged history. This is not evidence that master should move: the exact alpha.2 NuGet publication source is still unresolved, and alpha.3 is still only source-declared. Preserve both refs.

### Pull-request branch recheck

- PR #2 / `chore/standardize-ci-ontology`: 1 commit ahead / 71 behind; the only changed file remains `.github/workflows/build.yml`. Its .NET 8-only CI variant is superseded by the current multi-target .NET 8/.NET 10 build, source integration, coverage, and artifact workflow.
- PR #3 / `docs/readme-standard`: 2 commits ahead / 71 behind; it changes README and the build workflow. Development now has a current quick start and integration guide, but the PR branch still carries an older four-dimensional tutorial variant and a .NET 8-only workflow line. Those exact additions are not a clean fast-forward candidate; compare and reconcile only if the owner wants to preserve the alternate example.

Both PRs remain open and unmerged. No branch is **READY FOR OWNER DELETION** while its PR remains open. The extra refs remain an explicit blocker for the permanent two-branch policy.

### Latest verification

- [Build run 44895341173](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/44895341173) passed on exact head `b4350ebe57a522889892e5a361927ccce8218966`: build, tests/coverage, package artifact, and MicroBundleDomain source integration succeeded.
- [Sith Policy run 44895341175](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/runs/44895341175) failed because the live inventory still contains four branches instead of exactly `master` and `development`.
- The publish workflow's normal push run skipped both the dispatch-only Sith prerequisite and NuGet publish job. NuGet publication remains hard-disabled; no package was published.

### Additional development work since the prior follow-up

- Added validated half-open semantic ranges, membership checks, and placement-neutral server coverage metadata (Issue #1).
- Clarified that Ontology owns semantic contracts and local validation, while FSM_Execution owns workflow scheduling/execution, FSM_COS owns composition, and GUI remains optional (Issue #4).
- Added an indexed four-chapter modular theory learning path (Issue #6).
- No merge, branch deletion, reset, force-push, deployment, or publication occurred.
