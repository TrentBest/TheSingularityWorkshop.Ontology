# SURPS Character Studio — Ontology Consumer Integration Boundary

## Status

**Consumer-backed integration proposal. No SURPS or Ontology API change is implemented by this document.**

The SURPS Character Studio is a real candidate consumer of optional Ontology semantic addresses. Its current catalog and picker are implemented, but the canonical character identity/wire contract remains open in [SURPS issue #7](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/issues/7). A City-owned NPC/resident acceptance fixture is not yet available: City issue [#7](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity/issues/7) tracks candidate generation and resident binding, while City issue [#4](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity/issues/4) tracks the visitor character-to-exploration slice.

This is therefore a proven integration seam, not a completed semantic-reference consumer.

## 1. What exists today

The SURPS development branch contains:

- `docs/character-studio.html`: a browser-native character editor with a generated SURPS content picker.
- `scripts/generate_surps_character_catalog.py`: a deterministic catalog projection from `.surps/microbundles/registry.json` and registered bundle content.
- `docs/assets/character-catalog.json`: the generated picker catalog.
- `schemas/book-contribution.schema.json`: a book-contribution schema with a generic namespaced extension object.
- `docs/character-studio.md`: current product behavior and explicit prototype boundaries.

The catalog generator validates registry/descriptor identity, owner repository, bundle version, declared collections, repository-contained content paths, and globally unique record IDs. It projects the Character Studio's six selectable collections and attaches source provenance:

- MicroBundle ID;
- MicroBundle version;
- owner repository;
- content path.

The picker currently projects a selected record into a smaller `contentSelections` object with record ID, collection kind, display name, target field, and source provenance. The selected-record projection is the precise seam where any future optional semantic reference must be intentionally preserved. The existing generic `extensions` shape is not itself an Ontology integration contract, and the current picker does not offer extension records as selectable content.

The Character Studio's own documentation states that its exported character envelope is `prototype-not-canonical`. SURPS issue #7 owns the canonical identity, wire format, extension behavior, and compatibility policy. No Ontology integration may freeze or bypass that work.

## 2. Ownership boundaries

| Concern | Authority |
|---|---|
| Ontology definition identity/version and semantic-address contract | Ontology |
| Character identity, character wire format, extension compatibility, roleplaying meaning | SURPS |
| MicroBundle identity, registration, catalog provenance, content selection | SURPS / MicroBundleDomain contracts |
| Resident, place, visit, and other City-owned records and facts | Singularity City |
| Specialized facts and evaluators | Their owning domain repositories |
| Campaign progress and destination state | The participating experience |
| Runtime resolution, access, persistence, and execution | Host / runtime owners |

An `OntologyAddress` is not a character ID, person/resident ID, MicroBundle ID, content-record ID, or evidence ID. It must not replace any of those identities or the catalog's provenance. A record without an Ontology address must remain valid unless a future SURPS-owned schema explicitly declares that particular semantic field required.

Ontology must not become a character database, cross-repository record resolver, rule evaluator, campaign service, or truth authority.

## 3. The exact reference contract matters

The current Ontology address contains:

- non-zero `OntologyId`;
- exact `OntologyVersion`;
- semantic `Path`;
- an `OntologyIndex` (scalar or N-dimensional), defaulting to scalar zero when constructed through `OntologyAddress.Create`.

The current `OntologyAddressSerializer` emits a versioned, lossless JSON representation. It preserves the full UInt64 identity and coordinate values as invariant decimal strings, and distinguishes scalar from N-dimensional index shape.

**Do not serialize an address using `OntologyAddress.ToString()` as if it were lossless.** Its URI-like display intentionally omits the index. Two addresses that differ only by index can therefore share the same display string. The display form is useful for readable navigation, not as a complete wire identity. The regression test `Address_serializer_distinguishes_addresses_with_identical_display_text` in `tests/TheSingularityWorkshop.Ontology.Tests/OntologyTests.cs` proves that two addresses with the same display string but different indexes serialize to distinct complete payloads.

Before adopting a SURPS field, the owners must decide whether a reference means:
1. a complete OntologyAddress including index; or
2. a path-only concept/definition locator with a separately specified rule for its index semantics.

Do not silently drop an index, substitute a newer ontology version, infer an address from a display name, or interpret a path as a domain record identity. Prefer the existing versioned serializer contract over inventing a second Ontology address format, but the final SURPS field shape belongs to SURPS issue #7 and must be agreed by both owners.

The address currently identifies a qualified semantic location; it does not prove that the path resolves to a separately registered concept record. Ontology has no concept inventory or resolver today.

## 4. Narrow first integration

Once the SURPS canonical character contract is accepted and a real owner-approved record fixture exists, the smallest useful proof is an **optional semantic-address reference** on one selected record or field that genuinely needs cross-domain semantic identification.

The first fixture should include:
- one SURPS-owned definition or content record whose semantics are explicitly approved by SURPS;
- one City-owned canonical resident/NPC record or another domain-owned record, with stable identity and a real registered MicroBundle;
- the exact Ontology definition identity/version and address the record intends to reference.

The current City NPC pipeline has produced candidate suggestions, not canonical resident/person identities or canonical SURPS character payloads. Candidate IDs and suggested names must not be treated as stable people. Do not use a generated candidate as the acceptance fixture until City promotes it through its domain-owned identity and registration process.

## 5. Acceptance tests before claiming integration

A future consumer PR should prove all of the following:

1. A record without a semantic address remains valid and selectable.
2. A record with an address preserves the complete agreed identity through source document → catalog generation → picker selection → local save → export → import.
3. The semantic reference does not alter the record ID, MicroBundle ID/version, owner repository, content path, or other source provenance.
4. Unknown optional semantic references are preserved as opaque data; the consumer does not claim they have been resolved.
5. Unsupported required semantic-reference formats fail clearly rather than silently degrading.
6. An exact ontology version is preserved; there is no implicit latest-version substitution.
7. If the address index is part of the agreed reference identity, scalar and multidimensional indexes round-trip without loss.
8. A URI-like display string is never substituted for the full serialized address.
9. The consumer can operate without Ontology package/runtime dependency unless a separately reviewed requirement proves that dependency necessary.
10. Tests cover malformed address payloads, missing fields, unsupported serializer versions, invalid IDs, and unknown optional extensions.

The SURPS Character Studio picker must explicitly preserve the agreed optional field in its selected-record projection. The current projection does not automatically preserve arbitrary source fields.

## 6. Implementation sequence and decision owners

1. SURPS closes the canonical character identity/serialization and extension rules in issue #7.
2. City supplies a canonical domain-owned record fixture; the current candidate-only NPC generator is insufficient.
3. SURPS proposes the field shape and selection/export/import behavior in its own contract. Ontology reviews whether its existing address serializer satisfies the semantic reference without adding a second identity system.
4. Both owners agree whether the field represents a complete address or a path-only locator.
5. SURPS implements and validates the consumer field; Ontology adds no new API unless a concrete missing semantic capability is demonstrated.
6. Add cross-repository fixtures and conformance tests only after ownership and source artifacts exist.

SURPS issue [#9](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/issues/9) tracks book contribution registration and experience-driven character creation. Ontology's coordination thread is [issue #10](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/issues/10).

## 7. Current decision

**Proceed with consumer coordination and a narrow optional-reference proof. Do not add a resolver, concept inventory, typed predicate framework, observation/assertion system, or runtime integration to Ontology on this evidence alone.**

The Character Studio demonstrates a genuine product seam. It does not yet demonstrate a finalized portable field contract or a canonical satellite-owned record. Keep that distinction visible in code, tests, package metadata, docs, and the Ontology Archive.
