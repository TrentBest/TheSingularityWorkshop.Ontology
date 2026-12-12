![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# The Singularity Workshop — Ontology


[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/actions/workflows/sith-policy.yml)
> **Optional semantic contracts—not a mandatory global ontology.**

[**Ontology Archive site source**](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/tree/development/site) · [Pages architecture and deployment](docs/PAGES-EXPERIENCE.md)

The Workshop needs semantic structure that can grow beyond renderer-specific conditionals without turning one schema into a rule every MicroBundle must follow.

```mermaid
flowchart TD
  M[Meaning] --> A[Semantic address]
  A --> I[Integer index]
  I --> R[Relationships]
  R --> C[Consumer-defined use]
```

## 🟦 01 What

It provides optional contracts for ontology definitions, semantic addresses with versioned lossless JSON interchange, scalar and N-dimensional indexes, bounded row-major index spaces, predicate-labelled relationships, half-open semantic ranges, and placement-neutral coverage metadata. Consumers choose whether and how to adopt them; the package does not impose one mandatory ontology.

## 🟣 02 Why

A global mandatory schema would make every capability depend on one model of the world. Optional ontology contracts let applications share semantic addresses and relationships when useful while leaving other MicroBundles free to use different or coexisting schemes.

## 🔺 03 How

Represent a qualified semantic location with an address, optional index, and predicate-labelled relationships where useful; let consumers decide how to interpret and use them. Ontology remains an optional capability rather than a gatekeeper.

## 🟢 04 See it in a minute

Read the architecture and theory first, then run the package tests to inspect the current contracts and their guarantees.

## 🟪 05 Documentation and theory

[Canonical nine-layer model](docs/NINE-LAYER-MODEL.md) · [Ontological behavior associations](docs/BEHAVIOR-ASSOCIATIONS.md) · [Ontology landscape](docs/ONTOLOGY-LANDSCAPE.md) · [Architecture](docs/ARCHITECTURE.md) · [Theory learning path](docs/theory/README.md) · [Nested ontology composition design](docs/NESTED-ONTOLOGY-DESIGN.md) · [Semantic identity, observations, and evidence](docs/SEMANTIC-CLAIMS-DESIGN.md) · [SURPS Character Studio integration boundary](docs/SURPS-CHARACTER-STUDIO-INTEGRATION.md) · [Theory](docs/THEORY.md) · [Mathematics](docs/MATHEMATICS.md)

---

## Detailed guide

![Ontology architecture](docs/ontology-boundary.svg)

**Ontology is a MicroBundle, not a constraint on MicroBundles.**

This package provides independent contracts for defining, versioning, indexing, addressing, and relating ontological information. It deliberately does **not** require every MicroBundle to use The Singularity Workshop's ontology.

## Why this exists

The Workshop needs semantic structure that can scale beyond renderer-specific conditionals without turning that structure into a mandatory global schema.

A useful mental model is:

```text
meaning
   |
   v
semantic address
   |
   v
integer index
   |
   v
relationship
   |
   v
manifestation
```

For example, an application could locate a fish-swimming meaning in a qualified ontology address and relate that address to a swimming behavior or animation. The address does not itself create a concept record or prove that the referenced meaning is registered. The renderer can consume the relationship without becoming an animal-taxonomy engine.

Read the deeper design rationale in [docs/THEORY.md](docs/THEORY.md) and the implementation boundary in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Ontology-supplied behavior: classify once, inherit capabilities

Ontology is intended to do more than label an asset. It should also associate concepts with the behaviors, controls, and capabilities that belong to them. A newly authored Dog asset should receive the ordinary dog behavior foundation—such as running, locomotion, and applicable controls—through its ontology associations, rather than requiring every asset author to compose that foundation again.

A SuperDog can specialize that foundation: its cape, flight, and crime-fighting capabilities extend the inherited dog behavior set. The creator supplies what is genuinely novel; the ontology provides the semantic path to the behaviors already associated with the inherited concepts.

The intended separation is:

- **Ontology:** classifies concepts and declares behavior/control/capability associations, including inheritance and specialization semantics.
- **Provider MicroBundles:** implement the associated behaviors and controls.
- **FSM_COS:** resolves compatible providers and composes the runtime capability set for an experience.
- **Experience/application:** supplies context and any explicit choices or overrides.

This is not yet an implemented automatic behavior system in this package. Provider resolution, inheritance precedence, conflict handling, required/optional capabilities, explicit disabling and overrides, and exact version compatibility need formal contracts and tests. Ontology should describe what applies; it should not embed arbitrary executable behavior or become a second runtime.

## Ranges and placement-neutral coverage

[Ontology ranges and coverage](docs/ONTOLOGY-RANGES.md) define validated half-open semantic intervals and an opaque server-coverage metadata record. Ontology does not discover servers, route requests, or perform storage.

## 60-Second Quick Start

Ontology targets **.NET 8 and .NET 10**. The source project currently declares `0.1.0-alpha.3`; that declaration is not proof that the exact version is available from NuGet. Verify the published version on the [NuGet package page](https://www.nuget.org/packages/TheSingularityWorkshop.Ontology) before using a package-install command. Until then, use a local project reference.

### 1. Create a .NET 8 or .NET 10 console application

Create a Console App in Visual Studio or with the .NET CLI.

### 2. Reference the local source

Clone this repository next to your application and run this from the directory containing your application's project file. Adjust the relative path if your folders differ:

```powershell
dotnet add reference ..\\TheSingularityWorkshop.Ontology\\TheSingularityWorkshop.Ontology.csproj
```

### 3. Create a canonical nine-layer address

```csharp
using TheSingularityWorkshop.Ontology;

var ontology = WorkshopOntologySchema.CreateDefinition(
    ontologyId: 1001,
    name: "Workshop",
    version: "1.0.0",
    101, 102, 103, 104, 105, 106, 107, 108, 109);

var index = OntologyIndex.Create(1, 2, 3, 4, 5, 6, 7, 8, 9);
var address = WorkshopOntologySchema.CreateAddress(
    ontology,
    "life/animal/fish",
    index);

Console.WriteLine(address);
Console.WriteLine($"Index: {address.Index}; rank: {address.Index.Rank}");
```

Expected output:

```text
ontology://1001/1.0.0/life/animal/fish
Index: [1,2,3,4,5,6,7,8,9]; rank: 9
```

The layer IDs in this example are illustrative stable identifiers supplied by the ontology owner. They are not generated from the position numbers. The helper validates the canonical layer names/order and requires a nine-coordinate index.

For a generic ontology, use `OntologyDefinition`, `OntologyIndex`, and `OntologyAddress` directly; the generic contracts do not force nine layers.

## Add It to an Existing Project

Reference Ontology only where your domain benefits from semantic addresses, indexes, or relationships. It is not a requirement for every MicroBundle or application.

Ontology depends on MicroBundleDomain, but **does not depend on ProtocolAI or FSM_COS**. A consumer may use ProtocolAI to map its own vocabulary to integer IDs, but that mapping is optional and belongs on the consumer side. FSM_COS can compose resolved MicroBundles without hard-coding ontology-specific meaning.

## Workflow and presentation boundaries

Ontology provides semantic contracts and local validation; it does not schedule workflows, execute tasks, or require a GUI. [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) may invoke Ontology operations as workflow capabilities, while FSM_COS composes the participating MicroBundles. See [Architecture](docs/ARCHITECTURE.md#knowledge-operations-are-not-workflow-execution) for the exact ownership boundary and current implemented surface.

## Integer indexing without a ProtocolAI dependency

Ontology uses a deliberately small, protocol-neutral indexing primitive: `OntologyIndex`.

The default representation is one integer:

```text
OntologyIndex(42)
```

When a semantic model benefits from layers or array-like coordinates, the same primitive expands to an ordered set of integer dimensions:

```text
OntologyIndex.Create(2, 14, 7, 3)

dimension 0 -> 2
dimension 1 -> 14
dimension 2 -> 7
dimension 3 -> 3
```

There is **no ProtocolAI package reference in Ontology**.

That is intentional. ProtocolAI can be used by a consumer as the vocabulary/identity layer that maps strings or protocol symbols to integer IDs, while Ontology only sees the resulting integer index:

```text
human vocabulary
      |
      v
ProtocolAI (optional consumer-side mapping)
      |
      v
integer ID
      |
      v
OntologyIndex
      |
      v
semantic address
```

This keeps Ontology useful with ProtocolAI, without making ProtocolAI part of Ontology's dependency boundary.

ProtocolAI's current symbols are explicitly assigned integer IDs; they are not required to be cryptographic hashes. If another vocabulary system uses hashes, database keys, generated IDs, or local array indexes, those values can also be represented by `OntologyIndex` where their semantics are appropriate.

## Single dimension by default, multiple dimensions by choice

The indexing model deliberately does not impose a nine-layer or five-layer ontology.

A simple ontology can remain:

```text
[concept]
   |
   +-- integer index: 42
```

A layered ontology can express the location as coordinates:

```text
[layer 0, layer 1, layer 2, layer 3, layer 4]

[2, 14, 7, 3, 91]
```

The number of dimensions is determined by the ontology using them. The core does not assume that every ontology has the same rank. The Workshop's own canonical classification uses nine ordered positions (Paradigm → Domain → Kingdom → Phylum → Class → Order → Family → Genus → Species); that canonical model is documented separately and is not imposed on independent ontologies.

This gives us a compact runtime/storage representation while preserving the human-readable semantic path for authoring, diagnostics, and explanation.

## Design boundary

```text
MicroBundleDomain
    defines the generic MicroBundle mechanism
             |
             +-------------------+
             |                   |
          Ontology          application content
             |
      defines its own
      semantic structure
             |
       OntologyIndex
       scalar or N-D
```

A developer using `The.SingularityWorkshop.MicroBundleDomain` may build a five-layer model, a nine-layer model, no ontology at all, or an entirely different structure. Ontology exists to make semantic structure available when a developer chooses it.

## Coexisting ontologies

An application may load multiple independently defined ontologies at the same time. Ontologies are identified by an explicit ID and version; no ontology is silently promoted to a universal schema.

The Singularity Workshop can publish a master ontology as **content** that contains domains such as the animal kingdom, physics, materials, AEC, or other knowledge families. That master ontology remains an ontology definition, not a requirement imposed on unrelated MicroBundles.

Different ontologies can also choose different index dimensionality:

```text
Animals
  1 integer

AEC
  5 dimensions

Physics
  3 dimensions

Application-specific ontology
  whatever its model requires
```

## Semantic addresses

Ontology addresses allow behavior and data to be located by meaning rather than by renderer-specific conditionals:

```text
ontology://<ontology-id>/<version>/<semantic-path>
```

For example:

```text
ontology://42/1.0.0/life/animal/fish/locomotion/swim
```

The address can additionally carry its compact `OntologyIndex` without replacing the readable path.

An ontology relationship can connect that semantic concept to a manifestation such as a behavior, animation, simulation rule, or UI affordance.

## Portable ontology references, integer-first runtime

The ontology address space is intentionally much larger than any one Experience needs to load. Its string/qualified addresses are portable external references: they let independent creators and systems refer to the same semantic world without requiring the runtime to carry those strings through every operation.

An Experience declares its MicroBundles and their load sequence. Preparation resolves that ordered set into a compact local integer index mapping. FSM_COS then uses those integers for fast runtime composition and access. The Experience mapping translates each local integer back to its portable string ontology identity whenever communication crosses the runtime boundary. This is the intended ecosystem boundary, not a feature implemented by this package: Ontology does not load Experiences, allocate FSM_COS indexes, or execute MicroBundles.

```text
portable ontology string -> repository artifact -> Experience load sequence
                                                   |
                                                   v
                                       local integer index map
                                                   |
                                                   v
                                      FSM_COS integer runtime
                                                   |
                                                   v
                                     portable identity on exit
```

These identities are deliberately not interchangeable. A local integer is meaningful only inside its prepared Experience mapping; persistent and external references retain portable ontology identity and exact version. The Ontology package defines the semantic side of this boundary; Experience and FSM_COS own preparation and runtime indexing. See [Architecture](docs/ARCHITECTURE.md#portable-ontology-identity-versus-runtime-integer-indexing).

## The broader classification tree

The broadest Workshop classification position is intended to begin with frames such as **Reality**, **Fiction**, **Abstraction**, and **Utility**. Each can branch into its own domains and nested trees. The animal kingdom ontology and the ontology of things are sibling branches in that larger space. The exact organizing position immediately above those branches remains unresolved; the nine-position coordinate is the current model, not a reason to pretend every upper-level semantic question has already been answered. See the [nine-layer model](docs/NINE-LAYER-MODEL.md).

## Dependency direction

- `TheSingularityWorkshop.Ontology` may depend on `TheSingularityWorkshop.MicroBundleDomain`.
- `MicroBundleDomain` must remain independent of Ontology.
- `Ontology` does **not** depend on ProtocolAI.
- ProtocolAI can be an optional consumer-side vocabulary/identity source for Ontology indexes.
- `MicroBundleRepository` stores/retrieves content without requiring ontology knowledge.
- `FSM_COS` may compose ontology MicroBundles but does not hard-code ontology-specific meaning.

This keeps the mechanism reusable while allowing richer semantic systems to grow above it.

## Address-space mathematics

The indexing model is intentionally backed by explicit mathematics rather than a vague claim of “large scale.”

A single `ulong` coordinate has:

$$
2^{64}
$$

possible values.

For N dimensions with extents $D_0, D_1, \\dots, D_{N-1}$, the address-space cardinality is:

$$
|A| = \\prod_{i=0}^{N-1} D_i
$$

If every dimension uses the complete 64-bit coordinate domain:

$$
|A| = (2^{64})^N = 2^{64N}
$$

That means a five-dimensional full-`ulong` coordinate space contains $2^{320}$ possible addresses, while a nine-dimensional space contains $2^{576}$.

Those are **addressable possibilities**, not an instruction to allocate an array that large. The ontology describes semantic space; repositories and runtimes materialize only the portions that actually exist.

`OntologyIndexSpace` makes the distinction concrete. It can:

- describe bounded N-dimensional extents;
- calculate exact cardinality with `BigInteger`;
- flatten a coordinate into a row-major dense-array offset;
- reverse that offset back into the semantic coordinate.

See **[Address-space mathematics](docs/MATHEMATICS.md)** and the [address-space visual](docs/address-space.svg).

## The N-dimensional model

The core remains one integer by default:

`OntologyIndex(42)`

When a domain needs layers or arrays, it expands without changing the identity primitive:

`OntologyIndex.Create(2, 14, 7, 3)`

The rank belongs to the consuming ontology. There is no Workshop-wide requirement that an ontology have five, nine, or any other number of layers.

## NuGet package

This repository is the canonical home of the Workshop's optional ontology contracts. The package is designed to be consumed independently by applications that choose semantic addressing.

The dependency direction remains deliberate:

```text
MicroBundleDomain
      |
      +----> Ontology
      |
      +----> application/domain MicroBundles

ProtocolAI --optional consumer-side vocabulary mapping--> OntologyIndex
FSM_COS ----composes declared pieces---------------------> runtime
MicroBundleRepository ----stores materialized artifacts-> storage
```

Ontology does **not** depend on ProtocolAI, FSM_COS, or the repository implementation.

## Ecosystem example

The intended use is not “make everything an ontology.”

It is:

1. define semantic structure where it adds value;
2. give that structure stable addresses;
3. use relationships to connect meaning across independently owned domains;
4. let FSM_COS compose the participating MicroBundles;
5. let renderers, simulations, UI, or other manifestations consume the resolved meaning;
6. materialize only the data and behavior that actually exists.

This makes the Ontology package a concrete example of the Workshop's broader principle:

> **Optional structure should remain optional, while the structures that do exist should be explicit, addressable, and composable.**

## Documentation map

- **[Nine-layer model](docs/NINE-LAYER-MODEL.md)** — the canonical Workshop layer names, why nine, why not ten, and the mathematical model.
- **[Nine-layer visual](docs/nine-layer-model.svg)** — a visual map of classification and orthogonal structures.
- **[Ontology landscape](docs/ONTOLOGY-LANDSCAPE.md)** — how BFO, DOLCE, GFO, UFO, and SUMO relate to the Workshop's classification model.
- **[Theory](docs/THEORY.md)** — why semantic structure is optional and how meaning can become addressable.
- **[Architecture](docs/ARCHITECTURE.md)** — package boundaries and semantic resolution.
- **[Mathematics](docs/MATHEMATICS.md)** — N-dimensional address-space cardinality and dense-array mapping.
- **[Ontology boundary visual](docs/ontology-boundary.svg)** — dependency and ownership boundaries.
- **[Semantic resolution visual](docs/semantic-resolution.svg)** — meaning to manifestation.
- **[Address-space visual](docs/address-space.svg)** — scalar, N-dimensional, and linearized indexing.

---

**The Singularity Workshop**

[GitHub](https://github.com/TrentBest/TheSingularityWorkshop.Ontology) · [NuGet](https://www.nuget.org/packages/TheSingularityWorkshop.Ontology)

*Meaning can be addressable without making one ontology mandatory.*

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop living avatar">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/development/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar — a digital vortex converging on its central eye" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>
