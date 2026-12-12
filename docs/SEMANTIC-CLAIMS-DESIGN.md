# Semantic Identity, Observations, and Evidence — Design Boundary

## Status

**Design guidance only. This is not a public API specification and does not describe implemented package behavior.**

The current package provides independently versioned ontology definitions, qualified addresses, scalar and N-dimensional indexes, predicate-labelled relationships, ranges, coverage metadata, and a local registry of definitions. It does not provide a concept inventory, individual/instance records, observation records, candidate hypotheses, assertion lifecycle, evidence store, provenance graph, or verification engine.

This document defines the distinctions that must remain explicit before any of those contracts are considered for implementation. A concrete consumer and representative data exchange are required before public types are added.

## Current consumer evidence

The SURPS Character Studio is now a concrete candidate consumer for an optional semantic-address reference. Its registered MicroBundle catalog already preserves record identity, bundle version, owner repository, and content-path provenance. The picker has a narrower selected-record projection, and the canonical SURPS character wire contract remains open. The City NPC pipeline currently produces candidates rather than canonical resident records. Therefore the seam is real, but the semantic-reference field and acceptance fixture are not yet ready.

See [SURPS Character Studio — Ontology Consumer Integration Boundary](SURPS-CHARACTER-STUDIO-INTEGRATION.md) for source paths, exact ownership, the full-address/index preservation requirement, and the cross-repository acceptance sequence. This consumer evidence supports a narrow optional-reference proposal; it does not justify a concept inventory, assertion/evidence framework, resolver, or runtime service.

## 1. The central distinction

An ontology describes a model of meaning. It is not automatically the authority for every fact about the world described by that model.

A useful system must distinguish at least these questions:

- **What kind of thing is this?** A concept or class in a versioned ontology.
- **Where is that concept classified?** One or more classification memberships.
- **Which particular thing are we talking about?** An individual or domain entity with identity owned by its domain.
- **What was observed or reported?** An observation with source and capture context.
- **What might the observation mean?** A candidate interpretation or hypothesis, retaining uncertainty.
- **What is being claimed?** An assertion with an explicit author, scope, status, and support.
- **Why should the claim be trusted?** Evidence and provenance that can be inspected independently of the claim.

These are related records, not interchangeable labels on one address.

## 2. Distinct semantic structures

| Structure | Meaning | Primary authority | Current package status |
|---|---|---|---|
| Ontology definition | Versioned vocabulary and classification model | Ontology owner | Implemented |
| Concept / class | A kind or category defined by an ontology | Ontology/domain author | No concept inventory |
| Classification membership | A concept's placement in a model | Ontology/domain author | Not implemented as a separate record |
| Individual / instance | A particular entity that may instantiate a concept | Owning domain | Not implemented |
| Observation | A sourced event, measurement, report, or capture | Observing domain/system | Not implemented |
| Candidate / hypothesis | A proposed interpretation of observations | Proposing domain/system | Not implemented |
| Assertion | A proposition made under an explicit authority and scope | Asserting domain/curator | Not implemented |
| Evidence reference | A link to material that supports or challenges a claim | Evidence owner | Not implemented |
| Provenance | Who/what produced, transformed, reviewed, or accepted a record | Producing and reviewing systems | Not implemented |
| Semantic relationship | A declared relation between qualified semantic addresses | Ontology/domain author | Implemented only as a non-empty string predicate |
| Ontology composition | A version-qualified reference from one ontology to another | Ontology owner | Design only |
| Behavior association | A semantic declaration that a behavior/control/capability applies | Ontology/domain author | Design only |

### Concept is not classification membership

A concept needs an identity that is not reducible to its current coordinate. Classification membership is a statement that a concept occupies a place in a particular ontology version.

This distinction is necessary for multiple membership, cross-ontology mappings, and explicit reclassification. Moving or adding a membership should not silently create a new real-world individual or erase the concept's identity. Conversely, the same-looking path in two ontology versions must not be treated as the same concept without an explicit identity or mapping rule.

The current `OntologyAddress` is a qualified semantic location. It is not yet a stable concept record plus one-or-more membership records. Do not describe it as a concept inventory.

### Individual is not concept

A concept describes a kind; an individual identifies a particular entity. The individual’s identity, lifecycle, domain attributes, and persistence belong to the domain that owns it. Ontology may be referenced to describe what kind of entity it is, but the ontology package should not become a general-purpose entity database.

An individual may instantiate more than one concept where the domain model permits it. Such membership must be explicit; it must not be inferred solely from adjacent classification coordinates.

### Observation is not assertion

An observation records that a source or observer produced a measurement, report, sensor capture, or other evidence-bearing event. It should preserve the source, time/context, method, and evidence reference needed to understand what was actually observed.

An observation does not by itself establish the identity or truth of its interpretation. A camera frame, sensor reading, imported document, or human report can be incomplete, noisy, stale, or ambiguous.

A candidate interpretation records one possible explanation of an observation. It may include a confidence or ranking supplied by the proposing system, but that score is evidence about the proposal process—not proof that the candidate is true.

### Assertion is not evidence

An assertion is a proposition made by an identified authority under an explicit scope. It should be possible to inspect:
- what is being asserted (subject, predicate, and object/value);
- the context and scope in which it applies;
- who or what made the assertion and under which authority;
- when it was made and, where relevant, the time interval it describes;
- its review status and any superseding or retracting decision;
- the evidence references and provenance supporting or challenging it.

An assertion can be verified, disputed, rejected, superseded, or retracted according to the domain's review policy. These labels describe the status of a claim in that process; they do not create universal truth. Conflicting assertions may coexist when they have different scopes, times, sources, or authorities.

Evidence is not owned by the assertion record and should not be copied into it. The record should refer to evidence through an opaque, owner-defined reference. Storage, retrieval, retention, access control, and evidence integrity policy remain with the evidence/domain owner.

## 3. A cautious evidence-to-claim progression

The following is an illustrative progression, not a mandatory workflow implemented by Ontology:

```text
Observation
    |
    v
Candidate interpretation(s)
    |
    v
Domain review / verification policy
    |
    +----> rejected candidate (retain why and by whom)
    |
    +----> unresolved / disputed (retain uncertainty)
    |
    v
Assertion with explicit scope and authority
    |
    +----> supported by evidence references
    +----> challenged by evidence references
    +----> superseded or retracted by an explicit decision
```

A candidate may remain unresolved indefinitely. A system must not promote a high confidence score to a verified assertion unless the domain's stated verification process explicitly authorizes that transition.

The verification process belongs to the domain or curator that has the relevant authority. Ontology may eventually define portable shapes for references and claims, but it must not decide whether a species, engineering condition, legal conclusion, narrative event, or other domain fact is true.

## 4. Keep the graphs separate

At least six graph-like structures may appear in one Workshop experience. Their edges have different meanings and must not be collapsed:

| Structure | Edge meaning | Owner |
|---|---|---|
| Classification membership | Concept is placed in a model | Ontology/domain model |
| Semantic relationship | One semantic address is related to another by a predicate | Ontology/domain model |
| Ontology composition | Parent references an exact child ontology version | Ontology composition contract |
| Evidence/provenance | Claim or observation is supported by, derived from, or reviewed against evidence | Domain/evidence owner |
| Behavior association | A concept is associated with a behavior/control/capability contract | Ontology/domain model |
| MicroBundle dependency and runtime composition | Capability requires another capability; selected providers are assembled | MicroBundleDomain / FSM_COS |

A composition cycle is not a classification cycle. An evidence derivation chain is not a semantic relationship graph. A behavior association is not executable code. A semantic relationship is not proof that a provider exists or that an assertion is true.

## 5. Identity, versioning, and change

Before implementation, a consumer-backed design must answer the following without relying on implicit "latest" behavior:

1. Which identifier is stable for a concept within an ontology's ownership boundary?
2. Which parts of its definition are versioned, and how does a record refer to the exact version it used?
3. Can one concept have multiple classification memberships in one version or across coexisting versions?
4. How are explicit mappings between versions represented and reviewed?
5. Which system owns individual, observation, candidate, assertion, and evidence identifiers?
6. How are assertion scope and validity time represented without confusing them with record creation time?
7. How are supersession, retraction, correction, and dispute represented without rewriting historical evidence?
8. How are provenance chains retained when evidence is transformed, summarized, or imported?
9. What compatibility guarantees are required when an ontology version changes?

A migration is an explicit, reviewable mapping. A consumer must not silently reinterpret an old observation or assertion against a newer ontology version.

## 6. Ownership and non-goals

- **Ontology** may own reusable semantic identity, version-qualified references, concept/classification contracts, and relationship vocabulary contracts when a real consumer requires them.
- **Domain repositories** own domain facts, individual identities, observation semantics, candidate-generation methods, assertion authority, and verification policy.
- **Evidence/storage systems** own the evidence payload, retention, retrieval, access control, and integrity checks.
- **StoryBuilder** owns authored canon, scenes, chronology, authorship, and narrative provenance. A fictional event or authored claim must not be silently converted into a verified domain fact.
- **MicroBundleDomain** owns capability/dependency contracts and portable bundle composition.
- **FSM_COS and execution hosts** own runtime composition and execution, not semantic truth.
- **Presentation systems** may display evidence and status but must not invent or upgrade them.

This design does not authorize Ontology to become a database, document store, event bus, sensor platform, workflow engine, inference engine, trust authority, or evidence-verification service.

## 7. Minimum consumer proof before public API work

A proposed implementation should not proceed until one real consumer supplies a concrete example with the following properties:

1. One concept has two valid classification memberships without duplicating its identity.
2. A domain-owned individual references the concept while retaining its own stable identity.
3. An observation references its source and evidence without asserting the interpretation as fact.
4. Two candidate interpretations can coexist with their uncertainty and independent provenance.
5. A domain-authorized assertion explicitly identifies its subject, predicate, value/object, scope, authority, and supporting evidence.
6. A rejected or unresolved candidate remains inspectable and is not promoted to an assertion.
7. A verified assertion can be challenged, superseded, or retracted without erasing the historical decision or evidence chain.
8. Conflicting assertions can coexist when scope, time, or authority differs.
9. Every semantic reference is qualified by the ontology identity/version required to interpret it.
10. Serialization round-trips the complete portable contract and rejects malformed or ambiguous references.

The consumer must also identify which records it owns, which it expects Ontology to own, and which belong to storage, StoryBuilder, or runtime systems. A test fixture invented solely to exercise a proposed API is not consumer evidence.

## 8. Implementation gate

The next step is not to add a large object model. It is to obtain one real domain exchange, then define the smallest stable contracts that exchange requires. Add source, boundary tests, package documentation, architecture inventory, theory, and Archive evidence together.

Until that gate is met:
- keep concepts, memberships, individuals, observations, candidates, assertions, evidence, and provenance as explicit design distinctions;
- keep the current public package description limited to implemented contracts;
- do not add typed-predicate, inheritance, inference, traversal, or resolver behavior by implication;
- keep the Archive's examples visibly illustrative and link each implemented claim to source and tests.

Related design: [Nested ontology composition](NESTED-ONTOLOGY-DESIGN.md), [Ontological behavior associations](BEHAVIOR-ASSOCIATIONS.md), and [Architecture](ARCHITECTURE.md).
