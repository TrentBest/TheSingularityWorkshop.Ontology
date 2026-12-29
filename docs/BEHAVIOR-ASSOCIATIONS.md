# Ontological Behavior Associations

## Purpose

An ontology should not stop at classifying an entity. It should also tell a consumer which behavior contracts, controls, and capabilities are associated with that entity by virtue of what it is.

The authoring goal is **classify once; inherit the applicable behavior foundation**. Creating another Dog asset should not require the author to rebuild the ordinary dog locomotion, running, and control setup. A specialization such as SuperDog should receive the Dog foundation and add only its genuine extensions, such as flight or crime-fighting.

This document defines the intended semantic model. It does not claim that the current Ontology package already performs behavior inheritance, provider resolution, or runtime composition.

## 1. Separate the semantic association from its implementation

Four responsibilities must remain distinct:

| Concern | Responsibility |
|---|---|
| Ontology concept/classification | Identifies what the entity is and the semantic generalizations it participates in |
| Behavior association | Declares which behavior, control, or capability contract applies, and under what conditions |
| Provider MicroBundle | Implements a behavior/control contract and declares its own dependencies |
| FSM_COS | Resolves compatible providers and composes the runtime capability set for an experience |

An ontology association is not executable code. It is a semantic declaration that a capability is applicable. The provider is the implementation. The runtime is the composed result.

## 2. Inheritance and specialization

The intended resolution model is:

```text
Dog asset
   |
   +--> classified as Dog
   |       |
   |       +--> locomotion behavior
   |       +--> run behavior
   |       +--> dog control contract
   |
   +--> specialized as SuperDog
           |
           +--> flight capability
           +--> crime-fighting capability
   |
   v
resolved applicable associations
   |
   v
provider MicroBundles
   |
   v
FSM_COS composition for an Experience
```

The inherited set should be derived from explicit semantic generalization/specialization relationships, not from comparing raw integer coordinates or assuming that every adjacent layer automatically implies inheritance. Classification answers where a concept is placed; an explicitly defined semantic relationship or declared rule must establish which concepts inherit from which others. The current core relationship predicate is an opaque string; it does not yet enforce a controlled vocabulary or inheritance semantics.

An asset instance should normally reference its concept and explicit specializations. It should not copy every inherited behavior association into its own data. This avoids duplicated declarations and lets a corrected or extended ontology association benefit all applicable assets.

## 3. Association kinds

The ontology will need a controlled vocabulary for association semantics. Candidate kinds include:

- **has-behavior** — associates a concept with a behavior contract;
- **has-control** — associates a concept with an interaction/control contract;
- **has-capability** — associates a concept with a capability contract;
- **requires-capability** — declares a dependency needed for a behavior to function;
- **specializes** — declares a more specific concept that inherits applicable associations;
- **overrides** — replaces a specific inherited association under explicit scope;
- **excludes** — declares an incompatibility or deliberate removal where policy permits it;
- **manifests-as** — maps a semantic behavior or capability to a concrete provider or manifestation.

These are proposed semantic terms, not a claim that this exact predicate vocabulary is already implemented or frozen. Their domains, ranges, cardinality, and versioning rules must be formalized before becoming public contracts.

## 4. Resolution requirements

A future resolver must define and test at least the following:

1. **Inheritance source:** which explicit relationships contribute inherited associations.
2. **Scope:** whether an association applies to a concept, a classification, an instance, an environment, or an experience.
3. **Precedence:** how direct associations, inherited associations, and specializations interact.
4. **Override and disable:** how a consumer deliberately replaces or suppresses an inherited behavior without silently corrupting the ontology.
5. **Conflict:** what happens when two applicable providers claim incompatible implementations or controls.
6. **Dependencies:** how required and optional capabilities are distinguished and closed over.
7. **Version compatibility:** how exact ontology, behavior-contract, provider, and dependency versions are checked.
8. **Determinism:** the same ontology versions and context must produce the same resolved association set.
9. **Failure behavior:** unresolved, incompatible, or ambiguous required behavior must fail closed rather than silently selecting an arbitrary provider.
10. **Explainability:** a resolver should be able to explain why each behavior was included, inherited, overridden, or rejected.

Do not assume that the most specific classification always wins. Precedence is a semantic policy and must be explicit.

## 5. Resolution is not execution

Ontology can answer: *which behavior contracts apply to this concept?*

A provider MicroBundle answers: *how is a particular behavior contract implemented?*

FSM_COS answers: *which compatible providers are assembled into this runtime?*

FSM_Execution or another execution owner may then govern workflow/task progression where needed. Ontology should not become a scheduler, a game loop, an input system, or a second runtime.

The runtime composition may include many capabilities that are not themselves ontology layers. The behavior graph and MicroBundle dependency graph are also distinct from the nine-position classification coordinate.

## 6. Example: Dog and SuperDog

A normal Dog concept might declare associations to:

- locomotion;
- run;
- dog movement controls;
- ordinary sensory or interaction capabilities as defined by the relevant domain ontology.

A SuperDog concept specializes Dog and adds:

- flight;
- cape-specific behavior, if the cape is functional rather than decorative;
- crime-fighting capabilities.

A new SuperDog asset then identifies its concept and its asset-specific data. It does not manually recompose run, locomotion, and dog controls. The resolver obtains those from the ontology's applicable associations, adds SuperDog's extensions, checks provider compatibility, and presents the resulting requirements to FSM_COS for composition.

This example illustrates the intended model. It does not imply that every Dog must have identical controls in every experience: context and experience-specific policy may select or override controls without changing the underlying concept.

## 7. Implementation boundary and next proof

The current package provides ontology definitions, addresses, indexes, relationships, and local validation. It does not yet provide the complete behavior-association schema or an automatic inheritance/provider-resolution engine.

The next implementation should proceed from explicit contracts and tests, not from a premature runtime implementation:

1. define stable identities for behavior and control contracts;
2. define typed association records and their ontology/version scope;
3. define explicit specialization/inheritance semantics;
4. specify precedence, override, conflict, and required/optional rules;
5. define provider references with exact versions;
6. implement a deterministic, explainable resolver;
7. validate the resolved set before FSM_COS composes it.

Keep generic ontology infrastructure generic. The Workshop's canonical nine-layer profile can supply classification context, while independent ontologies remain free to define other structures and behavior semantics.

## 8. First consumer proof: SingularityBunnies

The first real consumer is [SingularityBunnies](https://github.com/TrentBest/SingularityBunnies), coordinated through [Ontology issue #12](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/issues/12) and [Bunnies issue #3](https://github.com/TrentBest/SingularityBunnies/issues/3). The following hierarchy is an illustrative contract test; exact concept identities and domain taxonomy remain decisions for the Bunnies domain owner:

```text
animal
  └─ mammal
      └─ lagomorph
          └─ rabbit
              ├─ domestic-rabbit (example specialization)
              └─ wild-rabbit (example specialization)
```

A rabbit concept should inherit applicable behavior *contracts* from its explicit semantic ancestors. A rabbit instance should identify its concept and instance-specific traits; it should not carry a copied list of every inherited behavior. A specialization or trait may add a narrowly scoped association, while context-dependent behaviors remain conditional.

The current Bunnies hierarchy identifies these semantic areas:

- life and lifecycle;
- motivation and needs;
- perception and attention;
- locomotion;
- body coordination;
- articulation.

These are useful candidate contract families, not a claim that Ontology already owns or implements those systems. The first contract pass should map Bunnies' own names and identities into Ontology references rather than inventing a competing rabbit taxonomy. Bunnies' latest bounded attention/ear fixture gives the semantic model a concrete perception/attention and articulation-adjacent consumer seam without transferring state ownership to Ontology.

### Current consumer evidence (2026-12-20)

The Bunnies workstream has already established useful provider-side vocabulary, but the full behavior hierarchy is still being built:

- The live native population still uses one integer-backed FSM_API behavior handle per rabbit for the currently documented Wandering/Resting slice; this is not the complete life/motivation/perception/locomotion hierarchy.
- Gestures exposes reusable rabbit procedures including rest, sniff, graze, groom, startle, flee, listen, hop, and dig. These are named pose/procedure offerings; they do not decide when a rabbit should select them.
- Bunnies owns the selection and transition decisions through its simulation and FSM_API hierarchy. Gestures evaluates the selected procedure through the Bunnies quadruped adapter and does not become the rabbit's behavioral authority.
- Bunnies has now added a bounded `RabbitAttentionRig` fixture: one perception/attention handle plus independent left/right ear handles, distinct caller-owned contexts, and ordered processing groups. Explicit stimulus presence, bearing, confidence, and threat drive deterministic asymmetric ear responses. Tests cover asymmetry, escalation, invalid inputs, and replay.
- This attention/ear fixture is not yet wired into every live `RabbitPopulation` instance, is not a concrete model rig, and does not claim physically achieved ear motion. The browser Pages scene is also not yet driven by the native adapter. These are separate integration milestones.
- None of this is evidence that Ontology resolves the procedures or that FSM_COS composes their providers; the semantic resolver remains a separate contract layer.

This evidence suggests a clean first mapping: Ontology can identify reusable requirements such as `rabbit.behavior.rest` or `rabbit.behavior.flee` as versioned semantic contracts only after the owning repositories agree on stable IDs and exact versions. Gestures procedure names can then be linked as provider manifestations; they must not be treated as Ontology identities by coincidence. Bunnies remains free to select a procedure based on its own authoritative observations, motivation, and FSM_API state.

### Ownership and acceptance

The boundary is especially important for a living simulation:

- Ontology owns semantic identity, explicit specialization, typed associations, scope, provenance, and explainable inheritance.
- SingularityBunnies owns rabbit biology/domain truth, lifecycle, needs, motivation, ecology, behavior state, simulation time, and authoritative outcomes.
- FSM_API owns reusable state-machine definitions and handles; Bunnies decides how its domain uses them.
- Gestures owns reusable gesture/pose definitions and evaluation; Bunnies owns the quadruped adapter and physical/achieved state.
- Provider MicroBundles implement versioned behavior contracts.
- FSM_COS selects and composes compatible providers for an Experience; it does not decide what a rabbit is.

The proof is successful when two rabbit concepts can inherit the same shared behavior requirements without duplicating declarations, a specialization can add a capability, and a resolver can explain every included or rejected association. The resolver returns semantic requirements only. It does not instantiate a rabbit, run an FSM, simulate ecology, select a rendering implementation, or execute a behavior.

Do not infer that every rabbit must execute every inherited behavior in every scene. Environment, life stage, individual state, experience policy, and explicit overrides may affect applicability. Those conditions must be represented as typed scope/context rules and evaluated deterministically; they must not mutate the underlying ontology truth.

## 9. First executable contract slice (2026-12-20)

The first generic implementation now exists on `development`:

- `BehaviorContractReference` carries a non-empty stable contract ID and exact version string.
- `BehaviorAssociation` types the association as behavior, control, or capability and records required/optional status, scope, and provenance.
- `OntologyBehaviorResolver` follows only explicit `specializes` relationships (child `Source` to parent `Target`), returns direct and inherited semantic requirements with an explanation path, and orders results deterministically.
- Reachable specialization cycles fail with an exception rather than producing a partial or arbitrary result.
- The resolver returns declarations only. It does not discover providers, close provider dependencies, evaluate scope, apply overrides/exclusions/precedence, or execute anything.

The initial tests cover direct and inherited declarations, multiple inheritance, deterministic ordering under reordered input, cycle rejection, ignoring unrelated relationship predicates, and required identity/scope/provenance validation.

This is deliberately a first vertical slice, not completion of issue #12's acceptance criteria. Scope evaluation, override/exclusion rules, dependency closure, provider compatibility/conflicts, ambiguity policy, and full explainability for rejected candidates remain open. No rabbit contract IDs or taxonomy have been frozen; the Bunnies domain owner must confirm those before the first consumer fixture is committed.

## 10. Typed scope and context filtering (2026-12-21)

The resolver now has a typed context-aware overload while preserving the original context-free overload:

- `BehaviorAssociationScopeKind` distinguishes **Global**, **Experience**, **Environment**, and **Instance** scopes.
- `BehaviorAssociationScope` validates the scope kind and target. Global scope has no target; scoped declarations require a concrete target. The compatibility target `any` is supported for experience/environment/instance scopes.
- `BehaviorResolutionContext` carries optional experience, environment, and instance identifiers.
- The context-aware resolver includes global declarations and only includes scoped declarations whose target matches the corresponding context identifier exactly. A scoped declaration is excluded when its context identifier is absent.
- The existing string scope constructor remains available for compatibility and parses stable forms such as `global`, `experience:survival`, `environment:meadow`, and `instance:rabbit-17`. A typed-scope constructor is also available.

This slice deliberately does **not** define precedence between overlapping declarations, override/exclusion semantics, or dependency closure. It retains all matching semantic declarations and orders them deterministically. A context is supplied by the Experience/application owner; Ontology does not infer an environment, life stage, or individual state. The `any` target means “any supplied identifier in this dimension,” not “match when the context is absent.”

The focused tests cover exact matching across all three scoped dimensions, global inclusion, missing-context exclusion, and malformed scope rejection. This remains a semantic contract layer, not a provider resolver or runtime behavior engine.

## 11. Explicit inherited-association overrides (2026-12-23)

The resolver now supports an explicit replacement declaration through the Overrides property on BehaviorAssociation. An override identifies the exact inherited association by its declaring concept, contract ID, contract version, and association kind.

Resolution applies these rules:

- The overriding declaration must be on a concept whose explicit specialization path contains the target concept as an ancestor.
- The target must identify exactly one applicable declaration after context filtering. Missing or ambiguous targets fail closed.
- The override is applied only when the overriding declaration itself is in scope for the supplied BehaviorResolutionContext.
- A context is mandatory when any override declaration participates; the legacy context-free overload rejects such input rather than guessing which scoped declarations apply.
- Multiple declarations attempting to override the same target are rejected as ambiguous.
- The replacement declaration remains in the resolved set; only the exact inherited target declaration is suppressed.
- No implicit precedence is inferred from concept depth, scope breadth, declaration order, or contract name.

This is a deliberately narrow replacement mechanism, not a general priority system. It does not suppress unrelated contracts, remove a requirement without a replacement, choose providers, or resolve provider compatibility.

## 12. Explicit inherited-association exclusions (2026-12-27)

A specialization may also explicitly exclude one inherited association without declaring a replacement. `BehaviorAssociation.Excludes` carries one or more exact targets, each identified by declaring concept, contract ID, exact version, and association kind.

Exclusions follow the same fail-closed ancestry and context rules as overrides: the declaring concept must be a descendant of the target; the target must identify exactly one applicable inherited declaration after scope filtering; and a resolution context is mandatory whenever an exclusion participates. Duplicate targets across overrides and exclusions are rejected. An exclusion suppresses only its named declaration, leaving sibling inheritance paths and unrelated requirements intact. Exclusions do not imply provider selection, dependency removal, or general precedence.

Dependency closure remains a separate semantic design step. Ontology must not silently absorb provider-internal dependencies: those belong to the provider contract and FSM_COS composition boundary.

## 13. Semantic prerequisites versus provider dependencies (2026-12-28)

The word *dependency* describes two different graphs and must not collapse them:

- **Semantic prerequisite:** a domain-level statement that one semantic requirement is meaningful or applicable only when another semantic requirement is present. If a real consumer needs this, it may be represented as a separately typed, versioned ontology relation between semantic contract identities. It must be explicit, explainable, scoped, and validated as semantic truth by the domain owner.
- **Provider dependency:** an implementation-level requirement declared by a provider MicroBundle (for example, a provider needs another provider, a runtime service, or a compatible library). Ontology does not own or close this graph. Provider metadata and FSM_COS composition resolve it.

The resolver in this package returns the semantic associations declared and inherited by a concept, after explicit scope and exact override/exclusion rules. It does not recursively add contract requirements, select providers, or calculate a provider dependency closure. `Required` means that the associated contract is a required semantic requirement for the applicable concept/context; it does not mean that Ontology recursively resolves every implementation dependency of a provider.

Do not add a generic `requires-capability` shortcut until a consumer demonstrates a genuine semantic prerequisite and its identity, direction, scope, versioning, and cycle policy are agreed. The first Bunnies proof should establish the shared inherited contracts first. FSM_COS remains responsible for provider compatibility and implementation dependency composition.


## 14. Exact override identity and ambiguity tests (2026-12-28)

The resolver test suite now proves that an override target is exact across all three identity dimensions: declaring concept, contract ID plus version, and association kind. A version mismatch or kind mismatch is not treated as a partial match. If two applicable declarations share the same target identity (even when their provenance differs), the resolver rejects the override as ambiguous rather than suppressing both or selecting one by input order.

These checks preserve the same fail-closed rule used for missing and out-of-ancestry targets. They do not establish a general conflict-resolution or precedence policy for two independent requirements that happen to use the same contract identity; that broader policy still requires a domain-backed contract decision.

## 15. Canonical contract identity whitespace (2026-12-28)

Contract IDs and exact version strings are opaque, case-sensitive identity values, but they must be non-empty and have no leading or trailing whitespace. This prevents visually identical references from silently becoming different identities during exact override/exclusion matching. The resolver does not trim or rewrite caller-supplied IDs or versions; malformed values fail validation at the boundary.


## 16. Multiple-inheritance ancestry validation (2026-12-28)

Override and exclusion ancestry is validated against graph reachability from the declaring concept, not by inspecting the single canonical inheritance path selected for explanation. In a multiple-inheritance graph, the shortest deterministic path to a shared ancestor may pass through a different parent branch than the branch carrying the override or exclusion declaration. That does not make the declaration invalid: the target is still an ancestor of the declaring concept. Resolution continues to report one canonical path for each included association, while exact suppression targets are validated independently against the full reachable specialization graph.


## 17. Bounded inheritance graph traversal (2026-12-28)

Resolution first collects the specialization subgraph reachable from the requested concept, then checks it for cycles with an iterative topological pass, and finally computes one canonical shortest explanation path per reachable concept with breadth-first traversal. The work is bounded by the reachable graph's vertices and edges (O(V + E), excluding deterministic sorting), rather than by the number of distinct paths, which can be exponential in a compact multiple-inheritance DAG. Equal-length paths are selected deterministically by the sorted child-to-parent adjacency order and FIFO breadth-first traversal. Deep graphs do not require recursive call-stack growth.
