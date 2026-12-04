# Nested Ontology Composition — Design Decision

## Status

**Design proposal; not implemented.** This document narrows the design questions in [issue #9](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/issues/9). It does not authorize or describe a public API change.

## The central distinction

A nested ontology is not another classification position and is not an ordinary semantic relationship.

- **Classification** places a concept within one ontology's declared semantic structure.
- **Semantic relationships** connect two semantic addresses with a predicate. The current `OntologyRelationship` predicate is a non-empty string; the core does not assign it controlled semantics.
- **Ontology composition** declares that one independently identified and versioned ontology references another as part of a larger knowledge view.
- **MicroBundle composition** declares capability/content dependencies for packaging and runtime composition.
- **Knowledge-world / scene references** select and present semantic material; StoryBuilder owns authored scenes and narrative canon.
- **Retrieval and materialization** locate and load stored definitions or artifacts; repository/index services own that work.

These structures may refer to one another, but their edges are not interchangeable.

## Proposed ownership boundary

**Ontology should own the portable composition-reference contract. It should not own recursive retrieval, storage, caching, or runtime loading.**

The reference is semantic data: it states which exact independently versioned ontology participates in a parent knowledge view. That identity belongs beside the ontology definitions and addresses.

A resolver is a different responsibility. It must obtain referenced definitions, validate the graph, detect cycles and collisions, and produce a usable resolved view. Those operations depend on a supplied collection or repository of definitions and a consumer's resolution policy. They should remain outside the core contract until a real consumer proves that a shared resolver belongs in this package or a dedicated service.

The first implementation, if justified, should therefore be deliberately small:

1. A portable reference identifies the target by **exact `OntologyId` + exact `Version`**.
2. The parent references the child; it does not copy the child's definition, rewrite its identity, or assume ownership of it.
3. The reference is not a semantic relationship and does not add a classification layer.
4. No implicit `latest`, version range, or compatibility negotiation. Version text is currently opaque in the core, so a reference must preserve the exact text.
5. Do not add alias, scope, import-mode, or role fields until a concrete consumer requires and can test them.
6. Do not make `OntologySet` silently recurse or fetch anything. It currently stores definitions keyed by `(Id, Version)`; that registry behavior should remain distinct from graph resolution.

## Resolution rules required before a resolver is implemented

A resolver consuming a supplied definition graph must define explicit outcomes for:

| Condition | Required behavior |
|---|---|
| Referenced exact version is absent | Fail closed with the missing `(OntologyId, Version)` |
| Same exact child reference appears more than once in one parent's composition list | Reject as duplicate unless a future explicit role/alias contract gives the occurrences distinct meaning |
| Two references claim the same future alias/scope | Reject the collision; do not silently shadow |
| A cycle is encountered | Detect and report the full cycle path; do not recurse indefinitely |
| A referenced ontology has its own references | Resolve recursively under the same exact-version rules |
| A newer version exists but the requested one does not | Do not substitute it |
| Child definition changes after a parent was authored | Parent's exact reference remains unchanged; compatibility is an explicit later policy |

The resolver must preserve each child's identity and provenance. A parent view may expose a navigable aggregate, but must not flatten children into anonymous parent-owned concepts.

A cycle is a property of the composition-reference graph, not of the classification coordinate or the ordinary semantic relationship graph. Each graph needs its own validation rules.

## What belongs in the core, and what does not

| Concern | Proposed owner |
|---|---|
| Exact version-qualified composition reference | Ontology |
| Local validation of reference identity | Ontology |
| Retrieval of referenced definitions and artifacts | Repository/index service |
| Recursive graph resolution, cycle detection, duplicate handling | Resolver/service consuming Ontology contracts |
| Cache policy, persistence, distribution, availability | Repository/infrastructure |
| Experience-specific selection and ordering | Experience/application |
| Runtime capability assembly | FSM_COS |
| Workflow retries, scheduling, and execution | FSM_Execution |
| Authored scenes, chronology, narrative canon, observer knowledge | StoryBuilder |

This does not require creating a new repository now. First prove the contract with an actual consumer. The resolver can initially be an application-owned service over an in-memory set if that is all the consumer needs.

## Concrete walkthrough — a curated bird knowledge world

This example is **illustrative design material**, not a statement that these ontology records, scene contracts, recognition services, or resolver APIs exist today.

Assume an expert-curated *Bird Field Guide* knowledge view needs to draw on a separately maintained *Avian Taxonomy* ontology:

| Record | Illustrative identity | Responsibility |
|---|---|---|
| Parent ontology | `BirdFieldGuide`, version `1.0.0` | Curated semantic view for the field guide's subject area |
| Child ontology | `AvianTaxonomy`, version `3.2.1` | Independently maintained taxonomic definitions |
| Composition reference | `BirdFieldGuide → (AvianTaxonomy, 3.2.1)` | Exact, version-qualified semantic dependency |
| Observation | `Observation-42` | A camera event and its captured evidence; not a taxonomic fact |
| Candidate match | `Candidate-42-A` | A proposed species match with confidence and supporting evidence; not a verified assertion |
| Curated experience | `BirdIdentificationLesson` | A StoryBuilder-authored learning scene that references selected semantic material and source artifacts |

The parent does not absorb the child's taxonomy. It points to the exact child identity and version. A second parent, such as *Wetland Ecology*, may reference the same child version independently. A later AvianTaxonomy release does not silently change either parent's meaning: each parent continues to select its recorded version until an explicit edit changes that reference.

The camera path is separate from composition:

1. A perception system records an observation and its evidence.
2. It proposes one or more candidate matches, retaining uncertainty and provenance.
3. A domain-owned verification process may accept, reject, or leave a candidate unresolved.
4. A curated StoryBuilder experience selects and presents the relevant verified material, while preserving links to the exact semantic source and supporting artifacts.
5. A resolver, if a consumer needs one, obtains the exact ontology definitions and checks the composition-reference graph. It does not convert an observation or confidence score into truth.

This produces several distinct links, each with a different meaning:

- **Composition edge:** BirdFieldGuide references AvianTaxonomy version 3.2.1.
- **Classification placement:** a taxon is positioned within the taxonomy's own classification model.
- **Semantic relationship:** two addresses are connected by a predicate whose semantics must be defined by an appropriate contract; the current core stores only a string predicate.
- **Evidence link:** an observation or assertion points to the evidence and provenance supporting it.
- **Experience reference:** the lesson selects semantic material and artifacts for presentation; StoryBuilder owns the authored scene and narrative choices.

Do not represent these five links with one generic parent/child edge. Doing so would conflate version selection, taxonomy, semantic claims, evidentiary support, and authored presentation.

### Expected failure cases in this walkthrough

- If BirdFieldGuide requests AvianTaxonomy 3.2.1 and only 3.2.2 is available, resolution fails with the missing exact version; it does not substitute 3.2.2.
- If the taxonomy contains a reference back to BirdFieldGuide, the resolver reports the cycle path and stops.
- If the camera evidence supports two plausible species, both remain candidates until a domain verification process resolves them; the composition graph does not decide the identification.
- If the lesson references an older semantic version, its authored reference remains explicit. A migration to a newer version is a reviewed content change, not an implicit resolver upgrade.

The example is useful only if a real consumer can name the exact parent, child, version-selection need, and navigation operation. Until then, keep this as a design test, not an API specification.

## Consumer evidence and current limits

A limited GitHub code-search pass for `OntologyAddress` across the indexed default branches of StoryBuilder, MicroBundleRepository, FSM_COS, FSM_Execution, Physics, and SURPS returned no matches. This is **not proof that no consumer exists**: code search is index- and default-branch-scoped, and it does not inspect every development branch or every possible reference form.

The evidence is therefore insufficient to justify alias/scope semantics, automatic composition, a resolver API, or recursive loading today. The correct next step is to identify one concrete parent/child ontology pair and the consumer that needs to navigate it.

## Minimum acceptance examples before API work

1. A parent ontology references a child by exact ID and version.
2. The child remains independently addressable and owned.
3. Two versions of the same child can coexist, and the parent selects exactly one.
4. A missing exact version fails rather than selecting another.
5. Duplicate references and a two-node cycle are detected deterministically.
6. A nested child reference resolves without changing classification rank.
7. The same child can be referenced by another parent without copying its definition.
8. The resolved view retains the complete reference chain for explanation and provenance.

Only after these examples have a real consumer should the team decide whether the reference is a property of `OntologyDefinition` or a separate composition manifest. That choice affects ownership and mutability and should not be guessed in advance.

## Current implementation truth

The current package has independently versioned `OntologyDefinition` records, an in-memory `OntologySet` keyed by `(Id, Version)`, qualified `OntologyAddress` values, and predicate-labelled `OntologyRelationship` values. It does **not** yet implement composition references, recursive resolution, graph traversal, cycle detection, or a concept inventory.

The package metadata and related documentation should describe only those implemented contracts. This design remains proposed until source and tests demonstrate otherwise.
