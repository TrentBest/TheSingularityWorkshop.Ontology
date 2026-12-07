# Ontology Archive Pages experience

The Ontology Archive is the repository's visitor-facing destination in the shared Singularity Workshop. Its premise is **meaning becomes addressable**: visitors inspect semantic identity, ontology versions, scalar or N-dimensional indexes, qualified addresses, and predicate-labelled relationships before following links to repositories that own a manifestation.

## StoryBuilder alignment

StoryBuilder owns authored worlds, narrative canon, chronology, scenes, claims, observer knowledge, authorship, and narrative provenance. Ontology owns reusable semantic identity, ontology definitions and versions, indexes, addresses, classifications, and relationships.

The Archive is an institution/place in the shared Workshop story, not a second narrative authority. StoryBuilder may author a scene that references an Ontology address; that does not make the scene the semantic source of truth. Ontology may provide a stable address used by a StoryBuilder record; that does not make the address fictional canon.

Coordination: [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21), [StoryBuilder #17](https://github.com/TrentBest/StoryBuilder/issues/17), [Ontology #11](https://github.com/TrentBest/TheSingularityWorkshop.Ontology/issues/11).

## Technical content represented

The walkthrough reflects the repository's current contracts: independently versioned ontology definitions; scalar or ordered N-dimensional indexes; dense row-major address-space mathematics through OntologyIndexSpace; addresses qualified by ontology ID/version; predicate-labelled relationships; coexisting definitions through OntologySet; validated half-open semantic intervals through OntologyRange; placement-neutral server coverage metadata through OntologyCoverage; and the canonical nine-position Workshop profile. These are separate contracts: a range orders semantic coordinates, an index space supplies optional bounded-space flattening, and coverage associates an opaque server identifier with a range without resolving or contacting that server.

The current `OntologyRelationship` contract stores a source address, a string predicate, and a target address; validation requires valid endpoints and a non-empty predicate. The core does not yet define a controlled predicate vocabulary, typed domain/range constraints, or relationship-specific cardinality rules. The Archive therefore describes these as predicate-labelled relationships, not as a fully typed relationship system.

Examples are illustrative. They are not loaded from a live registry. The static site does not implement query, inference, graph traversal, provider discovery, or runtime execution. Automatic behavior inheritance/provider resolution remains design work, not a delivered capability of this package.

## Ownership boundaries

| Concern | Owner |
|---|---|
| Narrative worlds, scenes, chronology, authored claims and provenance | StoryBuilder |
| Semantic definitions, versions, indexes, addresses and relationships | Ontology |
| Specialized domain facts and implementation | Domain repositories |
| Portable MicroBundle contracts and composition identity | MicroBundleDomain |
| Physical artifact storage and retrieval | MicroBundleRepository |
| Runtime composition | FSM_COS |
| Workflow execution and lifecycle | FSM_Execution |
| Presentation and runnable manifestations | GUI, Renderer, Visualize, Experiences and hosts |
| CI evidence, repository policy and reusable Pages deployment | CiAi |

A navigation link is not a package dependency. The Archive adds no runtime dependency on StoryBuilder.

## Build and deployment

The site source is in site/. scripts/build-pages.py copies it into _site/, validates the document language/title, local asset references, visible Jazz Hands signature, and exact StoryBuilder Archive return link, then writes build-info.json with exact source ref/SHA and workflow-run provenance. The single-page artifact must visibly carry the shared signature; a successful check proves the visual handshake is present, not that domain behavior is implemented.

.github/workflows/pages.yml builds and validates pull requests and development pushes, then uploads the validated artifact. Pull requests never deploy. Push-triggered runs also never deploy: the deploy job is restricted to an explicit `workflow_dispatch` on `development` with the boolean input `deploy: true`. This manual gate is deliberate; a successful build or artifact upload is not publication authorization. When explicitly dispatched, deployment is serialized without cancelling an in-progress publication and delegates to the CiAi reusable workflow pinned to immutable commit `1f47f5b2a3e806ba0ab70fcc2d5ca53e48bdabdf`.

CiAi's reusable deployer deploys the caller's already-built artifact; it does not build this site. The broader CiAi Pages policy/host-adapter work in [CiAi #91](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/91) is separate and is not represented as complete.

Local build:

```bash
python3 scripts/build-pages.py
```

The generated _site/ folder is the Pages artifact. A successful Pages build is evidence about this static site only; it is not evidence that the Ontology package tests passed or that every linked domain capability is implemented.
