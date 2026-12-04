# The Nine-Layer Ontology

![Canonical nine-layer classification](nine-layer-model.svg)

This document records the Workshop's canonical nine-position semantic classification model, the reason for its shape, its mathematical interpretation, and the boundary between this model and the more general ontology contracts implemented by this package.

The nine layers are a **canonical Workshop model**, not a universal law imposed on every ontology or MicroBundle. The library must remain capable of representing other ranks and structures. The Workshop's own ontology can nevertheless choose nine positions deliberately and consistently.

## 1. The canonical ordered layers

The canonical coordinate has nine ordered positions, numbered from zero:

| Position | Layer | Responsibility | Question it helps answer |
|---:|---|---|---|
| 0 | **Paradigm** | Foundational frame, worldview, or organizing model | Under what conceptual frame is this being described? |
| 1 | **Domain** | Broad field of knowledge or activity | What broad subject does it belong to? |
| 2 | **Kingdom** | Major family of subject matter within a domain | What major kind of thing or knowledge family is it? |
| 3 | **Phylum** | Structural or organizational division | What broad structural pattern distinguishes it? |
| 4 | **Class** | Shared defining characteristics | What class of things share those characteristics? |
| 5 | **Order** | More specific organization of related classes or concepts | What organized grouping does it belong to? |
| 6 | **Family** | Closely related concepts with shared lineage or structure | Which closely related group contains it? |
| 7 | **Genus** | Near-specific conceptual kind | What immediate kind is it? |
| 8 | **Species** | Terminal classification position in this model | Which precise classified concept is intended? |

These names deliberately borrow a familiar progression from broad framing toward specific classification. They are used as semantic layer names in an engineering model; the model does **not** claim that every subject is biologically taxonomic, nor that Paradigm through Species are exact equivalents of the ranks in biological nomenclature.

The position is part of the meaning. A value at position 8 is not interchangeable with the same numeric value at position 2. The coordinate is an ordered tuple, not an unordered set.

### Names that are not additional layers

A **Moniker** is an identity or presentation concept, not a tenth layer. A **TopicToken** is a vocabulary/token concept, not a replacement name for the ninth layer. A topic token may identify a value used at a position, including the terminal position, but it does not change the layer schema.

Likewise, gestures, behaviors, capabilities, manifestations, and MicroBundles are not automatically new ontology layers. They may be classified by an ontology, related to ontology addresses, or composed as independent runtime capabilities. The Workshop's four-universe framing, written as R ∪ F ∪ U ∪ A, is also orthogonal to the nine-position count; it does not add four more classification positions.

## 2. Why nine positions?

The starting point was biological taxonomy. The familiar animal kingdom classification has seven ranks:

`Kingdom → Phylum → Class → Order → Family → Genus → Species`.

The Workshop keeps that recognizable seven-rank progression and adds a broad **Domain** above Kingdom, plus a still broader **Paradigm** above Domain. That yields nine positions:

`Paradigm → Domain → Kingdom → Phylum → Class → Order → Family → Genus → Species`.

The first position is intended to distinguish foundational frames such as **Reality**, **Fiction**, **Abstraction**, and **Utility**—and potentially other frames not yet identified. These are not merely labels in a single subject tree: each frame can open into its own nested domains and subtrees. Domain is the next broad organizing level, but the exact semantic interpretation of every early transition is still being explored.

The familiar animal taxonomy supplied the seven-rank structural inspiration. The Workshop is not claiming that every subject is biological, or that the animal kingdom is the parent of every other kind of thing. The animal kingdom ontology and an ontology of things are examples of distinct branches that can sit beside one another within the broader semantic space. The exact organizing position immediately above those branches remains an open modeling question; this document deliberately does not pretend that the question has already been settled.

Accordingly, the nine ordered positions remain the current canonical coordinate shape and the biological rank names remain the chosen mnemonic progression, but some of the upper-level semantics are provisional. The Workshop should refine those meanings through real branches and counterexamples rather than force every subject into an overly literal biological analogy.

Nine is therefore not an arbitrary mathematical convenience: it records the deliberate extension of a seven-rank model by two upper framing positions. It remains an engineering and modeling choice rather than a theorem that nature contains exactly nine universal categories. Existing upper-ontology and knowledge-representation traditions—including BFO, DOLCE, GFO, UFO, and SUMO—offer useful ideas and competing commitments; their existence does not establish that every useful ontology must have nine layers. The Workshop's nine positions should be defended by the work they do in this system, not by claiming that other ontologies prove the number.

The practical advantages are:

1. **Stable coordinate shape.** A canonical Workshop address can be represented and compared as a nine-position tuple.
2. **Progressive refinement.** The positions move from broad conceptual frame to a specific classified concept.
3. **Consistent vocabulary placement.** A resolver can interpret a value according to its position rather than guessing from the integer alone.
4. **Room for independent meaning graphs.** Relationships, providers, manifestations, and runtime composition remain separate structures rather than being forced into the classification tuple.
5. **Recursive composition without rank inflation.** A MicroBundle can contain or depend on other MicroBundles without each nested capability consuming another ontology layer.

The number nine therefore describes the chosen *classification coordinate*, not the total complexity of the Workshop, the maximum number of relationships, or the maximum depth of a MicroBundle composition tree.

## 3. Why not a tenth layer?

The burden of proof for a proposed tenth layer is semantic, not numerical. A new layer is justified only when it represents an independent classification distinction that cannot be expressed faithfully by the existing model.

Before adding one, test whether the proposed distinction is already represented by:

- a value at one of the nine existing positions;
- a more specific value within an existing position;
- multiple classification memberships or multiple ontology addresses;
- an explicit relationship between addresses;
- a separate ontology with its own schema;
- a MicroBundle capability, dependency, or nested composition;
- environment, experience, configuration, or other contextual data;
- a manifestation or provider mapping;
- or a domain-specific extension that should remain outside the canonical model.

If one of these expresses the distinction without overloading the semantics of an existing position, a tenth coordinate is not needed. If none can, document the counterexample, show why the distinction is truly orthogonal, and demonstrate the cost of keeping it outside the coordinate before changing the canonical arity.

This is a falsifiable engineering criterion, not a claim of mathematical impossibility. The nine-layer model is sufficient for the Workshop's established classification responsibilities unless a concrete counterexample demonstrates otherwise. It is not asserted to be complete for every possible knowledge domain. The historical design record establishes the selected order and the intended separation of classification from relationships and recursive composition; it does not contain a formal proof that nine is a universal minimum. The mathematics quantifies the capacity of a nine-position model. It does not, by itself, prove that the semantic decomposition must have nine positions.

## 4. The classification coordinate is not the whole ontology

### Ontology also supplies behavior

The ontology is intended to do more than label an asset. It should associate concepts with the behaviors, controls, and capabilities that naturally come with them. A newly authored Dog asset should receive the ordinary dog behavior foundation—such as running, locomotion, and applicable controls—through its ontology associations, rather than requiring every asset author to compose that foundation again.

A SuperDog can specialize that foundation: its cape, flight, and crime-fighting capabilities extend the inherited dog behavior set. The creator supplies what is genuinely novel; the ontology provides the semantic path to the behaviors already associated with inherited concepts.

The intended separation is:

- **Ontology:** classifies concepts and declares behavior/control/capability associations, including inheritance and specialization semantics.
- **Provider MicroBundles:** implement the associated behaviors and controls.
- **FSM_COS:** resolves compatible providers and composes the runtime capability set for an experience.
- **Experience/application:** supplies context and any explicit choices or overrides.

This is not yet an implemented automatic behavior system in this package. Provider resolution, inheritance precedence, conflict handling, required/optional capabilities, explicit disabling and overrides, and exact version compatibility need formal contracts and tests. Ontology should describe what applies; it should not embed arbitrary executable behavior or become a second runtime.

Several structures must remain distinct:

- **Classification:** the nine-position coordinate that locates a concept in the canonical semantic scheme.
- **Identity:** the qualified ontology identity and version that make an address unambiguous.
- **Relationships:** predicate-labelled edges connecting addresses, including cross-ontology links. The current `OntologyRelationship` stores a string predicate and validates only that it is non-empty; it does not enforce predicate identity, domain/range, cardinality, or traversal semantics.
- **Composition:** the graph of MicroBundles and capabilities that a runtime assembles.
- **Context:** environment, experience, configuration, and other conditions under which meaning is interpreted or behavior occurs.
- **Manifestation:** a provider, behavior, rendering, simulation, document, or other concrete realization.
- **Storage:** the repository's physical artifact and blob organization.

These are related, but they are not extra coordinate positions. In particular, a relationship graph is not a classification hierarchy, and a runtime dependency graph is not an ontology tree.

## 5. Recursive MicroBundles do not add ontology layers

MicroBundles describe independently owned, addressable, composable capabilities or content. A MicroBundle may depend on another MicroBundle; that dependency may itself have dependencies. This creates a recursive composition graph.

That graph can be arbitrarily deep without changing the nine-position classification coordinate:

```text
Nine-position semantic classification
              |
              v
       classified concept
              |
              +---- relationship graph
              |
              +---- provider MicroBundle
                         |
                         +---- dependency MicroBundle
                                      |
                                      +---- nested capability
```

The ontology answers semantic classification questions. MicroBundleDomain owns generic MicroBundle contracts and lifecycle. The repository resolves and stores artifacts. FSM_COS composes resolved pieces for execution. No one of those boundaries should be collapsed into an artificial tenth ontology layer.

## 6. Mathematical model

Let the nine coordinate positions have finite extents:

`N_0, N_1, \ldots, N_8`

where each `N_i` is the number of permitted values at position `i`. The canonical address space is the Cartesian product:

[
\Omega_9 = N_0 \times N_1 \times \cdots \times N_8
]

Its cardinality is:

[
|\Omega_9| = \prod_{i=0}^{8} N_i
]

If every position has the same extent `N`, then:

[
|\Omega_9| = N^9
]

For the illustrative bound `N = 2^{31}-1`:

[
|\Omega_9| = (2^{31}-1)^9 \approx 9.71 \times 10^{83}
]

This is a count of possible coordinates under that assumed bound. It is not a claim that the implementation currently allocates that many values, that each layer uses this exact bound, or that a signed 31-bit limit is enforced by the current `ulong` coordinate type.

The implementation's generic `OntologyIndex` uses unsigned 64-bit coordinate components. If all nine positions independently admitted the complete `ulong` value domain, the theoretical product would instead be:

[
(2^{64})^9 = 2^{576}
]

The two calculations answer different questions: the first is a bounded-domain design example; the second is the capacity of nine full-width `ulong` coordinates. Documentation and code must never silently conflate them.

A coordinate is an element of the product space. A semantic path, ontology ID, version, or relationship is additional identity/context; it is not automatically one of the nine numeric coordinates.

### Creator-scale multiplicity: many independent SuperDogs

The address-space capacity is useful for a practical reason: the same broad concept can have many independently authored definitions. Hold the first eight coordinates fixed to describe the same broad SuperDog classification. If the terminal coordinate has `int.MaxValue` available positive values, then the ninth position can distinguish:

$
2^{31}-1 = 2,147,483,647
$

different complete addresses under that same eight-coordinate prefix.

That means, in theory, up to `int.MaxValue` creators can each have a distinct address for their own SuperDog definition without colliding with one another. Their entries can share the broad classification while retaining separate identities, assets, behavior specializations, and provenance. The creator is not forced to invent a new ontology layer just to distinguish their authored instance/definition.

The capacity alone does not assign unique addresses. The ontology/version namespace needs a uniqueness contract: for example, a coordinated allocator, reserved ranges, or a creator-qualified identity scheme. If two disconnected creators independently select the same complete address, a collision is still possible. The mathematics establishes that there are enough slots; the allocation and identity rules ensure that each creator receives a distinct one.

Creator identity and authorship provenance remain explicit identity/metadata concerns, not a tenth classification layer. This example illustrates how many separately addressable definitions can inhabit one shared semantic classification.

## External semantic addresses and Experience-local runtime indexes

The enormous ontology address space is the external semantic reference system. It is not the data structure that FSM_COS must repeatedly traverse while executing an Experience.

An Experience declares the MicroBundles it needs and their load sequence. During preparation, that ordered bundle set is resolved into a compact, Experience-local integer index space. A bundle's local index is determined by its position in that Experience's resolved load sequence (subject to the Experience's explicit ordering contract). The local index maps back to the bundle's portable string ontology identity for external connection, diagnostics, persistence, and exchange.

Conceptually:

```text
External semantic world
  ontology string / qualified address
                |
                v
       repository resolution
                |
                v
Experience manifest: ordered MicroBundles
  [Bundle A, Bundle B, Bundle C, ...]
                |
                v
      compact local index map
  [A -> 0, B -> 1, C -> 2, ...]
                |
                v
       FSM_COS runtime execution
          integer indexing
```

This creates two deliberately different address domains:

- **Portable semantic identity:** qualified, human-readable, ontology-backed identity that can be exchanged beyond one process or Experience.
- **Experience-local runtime index:** compact integer identity valid within the prepared Experience/runtime mapping.

The runtime should use the local integer form on hot paths. It should not repeatedly parse or compare long ontology strings to identify a loaded bundle. When something crosses the Experience boundary, the mapping translates the local integer back to its portable semantic identity. A local index is not globally meaningful and must not be persisted or exchanged as though it were the ontology address.

The Experience's load sequence is therefore significant: it defines the deterministic local mapping for that Experience. If load order changes, the local indexes may change; portable ontology identities do not. Any persisted data that outlives the Experience must retain portable identity (and exact version), not only the local integer.

This is a design description of the intended architecture, not a claim that this package currently implements Experience loading or FSM_COS runtime indexing. The Ontology package owns the portable semantic contracts and coordinate mechanisms. Experience owns its declared bundle set and ordering. Repository resolves portable references to artifacts. FSM_COS owns the prepared local mapping and integer-first runtime composition.

## 7. Canonical model versus general-purpose library

The package must not hard-code nine as the only valid rank. `OntologyDefinition` declares the layers belonging to a particular ontology, while `OntologyIndex` and `OntologyIndexSpace` provide scalar and N-dimensional coordinate mechanisms.

That separation is intentional:

- The **Workshop canonical ontology** uses the nine ordered positions described here.
- An independent ontology may use a different number of layers, a flat vocabulary, multiple inheritance, or a graph-first model.
- A consumer may use no ontology.
- The runtime must not infer that every arbitrary N-dimensional index is a nine-layer Workshop coordinate.

When an address claims to use the canonical Workshop model, its definition and coordinate must be validated against that model's declared nine-position schema. Generic ontology contracts remain generic.


### Enforcing the canonical profile in code

The generic contracts remain flexible. Code that intends to create a canonical Workshop address should use `WorkshopOntologySchema`, which centralizes the nine names and order and validates the coordinate rank:

```csharp
var ontology = WorkshopOntologySchema.CreateDefinition(
    1001,
    "Workshop",
    "1.0.0",
    101, 102, 103, 104, 105, 106, 107, 108, 109);

var index = OntologyIndex.Create(1, 2, 3, 4, 5, 6, 7, 8, 9);
var address = WorkshopOntologySchema.CreateAddress(
    ontology,
    "life/animal/fish",
    index);
```

Layer IDs are supplied by the ontology owner and remain distinct from their zero-based positions. The helper rejects a definition that does not have the canonical nine names/order and rejects an index whose rank is not nine. This prevents a generic scalar or four-dimensional index from being silently described as a complete canonical nine-layer coordinate.

## 8. Design invariants

1. Layer order is explicit and stable within a published ontology version.
2. A coordinate's position is semantically significant.
3. A layer's numeric value is interpreted only in the context of its ontology identity, version, and position.
4. Moniker and TopicToken are concepts, not additional layer names.
5. Relationships and composition dependencies are separate graphs.
6. Nested MicroBundles do not increase ontology rank.
7. Runtime-local numeric handles are not portable semantic identities.
8. A schema change that changes layer meaning or order requires an explicit ontology version change and compatibility treatment.

## Related material

- [Ontological behavior associations](BEHAVIOR-ASSOCIATIONS.md) — how concepts inherit behavior, control, and capability associations without adding classification layers.

- [Ontology theory](THEORY.md)
- [Ontology landscape](ONTOLOGY-LANDSCAPE.md)
- [Address-space mathematics](MATHEMATICS.md)
- [Architecture and ownership boundaries](ARCHITECTURE.md)
