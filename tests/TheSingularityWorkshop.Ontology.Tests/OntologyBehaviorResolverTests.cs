using Xunit;

namespace TheSingularityWorkshop.Ontology.Tests;

public sealed class OntologyBehaviorResolverTests
{
    private static OntologyAddress Concept(string path) =>
        OntologyAddress.Create(7001, "1.0.0", path);

    private static BehaviorAssociation Association(
        OntologyAddress concept,
        string id,
        BehaviorAssociationKind kind = BehaviorAssociationKind.Behavior) =>
        new(concept, new BehaviorContractReference(id, "1.0.0"), kind,
            BehaviorContractRequirement.Required, "experience:any", "fixture:bunnies");

    [Fact]
    public void Resolver_orders_same_identity_declarations_independently_of_input_order()
    {
        var rabbit = Concept("rabbit");
        var required = Association(rabbit, "locomotion.general") with
        {
            Scope = "global",
            Requirement = BehaviorContractRequirement.Required,
            Provenance = "fixture:z-source"
        };
        var optional = Association(rabbit, "locomotion.general") with
        {
            Scope = "global",
            Requirement = BehaviorContractRequirement.Optional,
            Provenance = "fixture:a-source"
        };

        var forward = OntologyBehaviorResolver.Resolve(rabbit, [], [required, optional]);
        var reverse = OntologyBehaviorResolver.Resolve(rabbit, [], [optional, required]);

        Assert.Equal(forward.Select(item => item.Association), reverse.Select(item => item.Association));
        Assert.Equal(
            new[] { BehaviorContractRequirement.Optional, BehaviorContractRequirement.Required },
            forward.Select(item => item.Association.Requirement));
    }

    [Fact]
    public void Resolver_inherits_explicitly_declared_contracts_without_copying_them()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };
        var declarations = new[] { Association(animal, "life.basic") };

        var resolved = OntologyBehaviorResolver.Resolve(rabbit, relationships, declarations);

        var result = Assert.Single(resolved);
        Assert.Equal("life.basic", result.Association.Contract.Id);
        Assert.True(result.IsInherited);
        Assert.Equal(new[] { rabbit, animal }, result.InheritancePath);
    }

    [Fact]
    public void Resolver_includes_direct_and_multiple_inherited_contracts_deterministically()
    {
        var animal = Concept("animal");
        var mammal = Concept("mammal");
        var social = Concept("social-animal");
        var rabbit = Concept("rabbit");
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, social),
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, mammal),
            new OntologyRelationship(mammal, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };
        var declarations = new[]
        {
            Association(animal, "life.basic"),
            Association(mammal, "locomotion.general"),
            Association(social, "social.response"),
            Association(rabbit, "perception.attention", BehaviorAssociationKind.Capability)
        };

        var first = OntologyBehaviorResolver.Resolve(rabbit, relationships, declarations);
        var second = OntologyBehaviorResolver.Resolve(rabbit, relationships.Reverse(), declarations.Reverse());

        Assert.Equal(
            first.Select(item => (item.Association, string.Join(" > ", item.InheritancePath))),
            second.Select(item => (item.Association, string.Join(" > ", item.InheritancePath))));
        Assert.Equal(
            new[] { "life.basic", "locomotion.general", "perception.attention", "social.response" },
            first.Select(item => item.Association.Contract.Id));
        Assert.Single(first, item => !item.IsInherited);
    }

    [Fact]
    public void Resolver_rejects_cycles_in_reachable_specialization_graph()
    {
        var rabbit = Concept("rabbit");
        var mammal = Concept("mammal");
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, mammal),
            new OntologyRelationship(mammal, OntologyBehaviorResolver.SpecializesPredicate, rabbit)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, []));
    }

    [Fact]
    public void Resolver_rejects_cycle_reachable_through_one_multiple_inheritance_branch()
    {
        var rabbit = Concept("rabbit");
        var healthyBranch = Concept("healthy-branch");
        var cyclicBranch = Concept("cyclic-branch");
        var cyclePartner = Concept("cycle-partner");
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, healthyBranch),
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, cyclicBranch),
            new OntologyRelationship(cyclicBranch, OntologyBehaviorResolver.SpecializesPredicate, cyclePartner),
            new OntologyRelationship(cyclePartner, OntologyBehaviorResolver.SpecializesPredicate, cyclicBranch)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, []));
    }

    [Fact]
    public void Resolver_handles_exponential_path_dag_with_bounded_graph_traversal()
    {
        const int layers = 28;
        var root = Concept("root");
        var bottom = Concept("bottom");
        var relationships = new List<OntologyRelationship>
        {
            new(root, OntologyBehaviorResolver.SpecializesPredicate, Concept("layer-27-a")),
            new(root, OntologyBehaviorResolver.SpecializesPredicate, Concept("layer-27-b"))
        };

        relationships.Add(new OntologyRelationship(
            Concept("layer-0-a"), OntologyBehaviorResolver.SpecializesPredicate, bottom));
        relationships.Add(new OntologyRelationship(
            Concept("layer-0-b"), OntologyBehaviorResolver.SpecializesPredicate, bottom));

        for (var layer = 1; layer < layers; layer++)
        {
            foreach (var branch in new[] { "a", "b" })
            foreach (var parentBranch in new[] { "a", "b" })
            {
                relationships.Add(new OntologyRelationship(
                    Concept($"layer-{layer}-{branch}"),
                    OntologyBehaviorResolver.SpecializesPredicate,
                    Concept($"layer-{layer - 1}-{parentBranch}")));
            }
        }

        var resolved = OntologyBehaviorResolver.Resolve(
            root, relationships, [Association(bottom, "life.basic")]);

        var result = Assert.Single(resolved);
        var expectedPath = new List<OntologyAddress> { root };
        for (var layer = layers - 1; layer >= 0; layer--)
            expectedPath.Add(Concept($"layer-{layer}-a"));
        expectedPath.Add(bottom);

        Assert.Equal(expectedPath, result.InheritancePath);
    }

    [Fact]
    public void Resolver_ignores_non_specialization_relationships()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, "related-to", animal)
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, relationships, [Association(animal, "life.basic")]);

        Assert.Empty(resolved);
    }

    [Fact]
    public void Resolver_filters_typed_scopes_against_explicit_context()
    {
        var rabbit = Concept("rabbit");
        var declarations = new[]
        {
            Association(rabbit, "global.contract") with { Scope = "global" },
            Association(rabbit, "experience.contract") with { Scope = "experience:habitat-sim" },
            Association(rabbit, "environment.contract") with { Scope = "environment:meadow" },
            Association(rabbit, "instance.contract") with { Scope = "instance:rabbit-17" },
            Association(rabbit, "other-experience.contract") with { Scope = "experience:arena" }
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, [], declarations,
            new BehaviorResolutionContext("habitat-sim", "meadow", "rabbit-17"));

        Assert.Equal(
            new[] { "environment.contract", "experience.contract", "global.contract", "instance.contract" },
            resolved.Select(item => item.Association.Contract.Id));
    }

    [Fact]
    public void Resolver_excludes_scoped_associations_when_context_is_missing()
    {
        var rabbit = Concept("rabbit");
        var declarations = new[]
        {
            Association(rabbit, "global.contract") with { Scope = "global" },
            Association(rabbit, "experience.contract") with { Scope = "experience:any" }
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, [], declarations, new BehaviorResolutionContext());

        var result = Assert.Single(resolved);
        Assert.Equal("global.contract", result.Association.Contract.Id);
    }

    [Fact]
    public void Typed_scope_rejects_unknown_kinds_and_wildcard_targets()
    {
        Assert.Throws<ArgumentException>(() => BehaviorAssociationScope.Parse("planet:earth"));
        Assert.Throws<ArgumentException>(() => BehaviorAssociationScope.Parse("experience:*"));
        Assert.Throws<ArgumentException>(() =>
            new BehaviorAssociationScope(BehaviorAssociationScopeKind.Global, "habitat-sim").Validate());
    }

    [Fact]
    public void Resolver_applies_only_an_explicit_override_of_an_inherited_association()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var inherited = Association(animal, "locomotion.general");
        var replacement = Association(rabbit, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                animal,
                new BehaviorContractReference("locomotion.general", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, relationships, [inherited, replacement], new BehaviorResolutionContext(ExperienceId: "bunnies-fixture"));

        var result = Assert.Single(resolved);
        Assert.Equal("locomotion.rabbit-specific", result.Association.Contract.Id);
        Assert.False(result.IsInherited);
    }

    [Fact]
    public void Resolver_rejects_override_target_outside_the_specialization_ancestry()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var fox = Concept("fox");
        var replacement = Association(rabbit, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                fox,
                new BehaviorContractReference("locomotion.general", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [replacement], new BehaviorResolutionContext()));
    }

    [Fact]
    public void Resolver_rejects_override_without_exactly_one_inherited_target()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var replacement = Association(rabbit, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                animal,
                new BehaviorContractReference("locomotion.missing", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [replacement], new BehaviorResolutionContext()));
    }

    [Fact]
    public void Resolver_requires_context_before_applying_explicit_overrides()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var replacement = Association(rabbit, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                animal,
                new BehaviorContractReference("locomotion.general", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [replacement]));
    }

    [Fact]
    public void Resolver_exclusion_removes_only_the_named_inherited_association_without_replacement()
    {
        var animal = Concept("animal");
        var socialAnimal = Concept("social-animal");
        var rabbit = Concept("rabbit");
        var animalDeclaration = Association(animal, "locomotion.general") with { Scope = "global" };
        var socialDeclaration = Association(socialAnimal, "social.response") with { Scope = "global" };
        var rabbitDeclaration = Association(rabbit, "perception.attention") with
        {
            Scope = "global",
            Excludes = new[]
            {
                new BehaviorAssociationExclusion(
                    animal,
                    new BehaviorContractReference("locomotion.general", "1.0.0"),
                    BehaviorAssociationKind.Behavior)
            }
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, socialAnimal),
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, relationships, [animalDeclaration, socialDeclaration, rabbitDeclaration],
            new BehaviorResolutionContext(ExperienceId: "bunnies-fixture"));

        Assert.Equal(
            new[] { "perception.attention", "social.response" },
            resolved.Select(item => item.Association.Contract.Id));
        Assert.DoesNotContain(resolved, item => item.Association == animalDeclaration);
        Assert.Contains(resolved, item => item.Association == socialDeclaration && item.IsInherited);
    }
    [Fact]
    public void Resolver_override_suppresses_only_the_named_parent_in_multiple_inheritance()
    {
        var animal = Concept("animal");
        var socialAnimal = Concept("social-animal");
        var rabbit = Concept("rabbit");
        var animalDeclaration = Association(animal, "locomotion.general") with { Scope = "global" };
        var socialDeclaration = Association(socialAnimal, "locomotion.general") with { Scope = "global" };
        var replacement = Association(rabbit, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                animal,
                new BehaviorContractReference("locomotion.general", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, socialAnimal),
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, relationships, [animalDeclaration, socialDeclaration, replacement],
            new BehaviorResolutionContext(ExperienceId: "bunnies-fixture"));

        Assert.Equal(
            new[] { "locomotion.general", "locomotion.rabbit-specific" },
            resolved.Select(item => item.Association.Contract.Id));
        Assert.Contains(resolved, item => item.Association == socialDeclaration && item.IsInherited);
        Assert.Contains(resolved, item => item.Association == replacement && !item.IsInherited);
        Assert.DoesNotContain(resolved, item => item.Association == animalDeclaration);
    }

    [Fact]
    public void Association_requires_exact_contract_version_scope_and_provenance()
    {
        var valid = Association(Concept("rabbit"), "rabbit.behavior.rest");
        valid.Validate();

        var emptyContract = valid with
        {
            Contract = new BehaviorContractReference("", "1.0.0")
        };
        var emptyScope = valid with { Scope = " " };
        var emptyProvenance = valid with { Provenance = "" };

        Assert.Throws<ArgumentException>(() => emptyContract.Validate());
        Assert.Throws<ArgumentException>(() => emptyScope.Validate());
        Assert.Throws<ArgumentException>(() => emptyProvenance.Validate());
    }

    [Fact]
    public void Resolver_rejects_exclusion_target_outside_specialization_ancestry()
    {
        var animal = Concept("animal");
        var fox = Concept("fox");
        var rabbit = Concept("rabbit");
        var declaration = Association(rabbit, "rabbit.special") with
        {
            Scope = "global",
            Excludes = new[]
            {
                new BehaviorAssociationExclusion(
                    fox,
                    new BehaviorContractReference("locomotion.general", "1.0.0"),
                    BehaviorAssociationKind.Behavior)
            }
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [declaration],
                new BehaviorResolutionContext(ExperienceId: "bunnies-fixture")));
    }

    [Fact]
    public void Resolver_rejects_exclusion_without_exactly_one_applicable_target()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var declaration = Association(rabbit, "rabbit.special") with
        {
            Scope = "global",
            Excludes = new[]
            {
                new BehaviorAssociationExclusion(
                    animal,
                    new BehaviorContractReference("locomotion.missing", "1.0.0"),
                    BehaviorAssociationKind.Behavior)
            }
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [declaration],
                new BehaviorResolutionContext(ExperienceId: "bunnies-fixture")));
    }

    [Fact]
    public void Resolver_requires_context_before_applying_explicit_exclusions()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var inherited = Association(animal, "locomotion.general") with { Scope = "global" };
        var declaration = Association(rabbit, "rabbit.special") with
        {
            Scope = "global",
            Excludes = new[]
            {
                new BehaviorAssociationExclusion(
                    animal,
                    new BehaviorContractReference("locomotion.general", "1.0.0"),
                    BehaviorAssociationKind.Behavior)
            }
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [inherited, declaration]));
    }

    [Fact]
    public void Resolver_rejects_duplicate_target_across_override_and_exclusion()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var target = new BehaviorContractReference("locomotion.general", "1.0.0");
        var inherited = Association(animal, target.Id) with { Scope = "global" };
        var declaration = Association(rabbit, "rabbit.special") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(animal, target, BehaviorAssociationKind.Behavior),
            Excludes = new[]
            {
                new BehaviorAssociationExclusion(animal, target, BehaviorAssociationKind.Behavior)
            }
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [inherited, declaration],
                new BehaviorResolutionContext(ExperienceId: "bunnies-fixture")));
    }

    [Fact]
    public void Resolver_ignores_out_of_scope_exclusion_declarations()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var inherited = Association(animal, "locomotion.general") with { Scope = "global" };
        var declaration = Association(rabbit, "rabbit.special") with
        {
            Scope = "experience:arena",
            Excludes = new[]
            {
                new BehaviorAssociationExclusion(
                    animal,
                    new BehaviorContractReference("locomotion.general", "1.0.0"),
                    BehaviorAssociationKind.Behavior)
            }
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, relationships, [inherited, declaration],
            new BehaviorResolutionContext(ExperienceId: "habitat-sim"));

        var result = Assert.Single(resolved);
        Assert.Equal("locomotion.general", result.Association.Contract.Id);
    }


    [Fact]
    public void Resolver_requires_exact_contract_version_when_overriding()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var inherited = Association(animal, "locomotion.general") with
        {
            Contract = new BehaviorContractReference("locomotion.general", "2.0.0"),
            Scope = "global"
        };
        var replacement = Association(rabbit, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                animal,
                new BehaviorContractReference("locomotion.general", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [inherited, replacement],
                new BehaviorResolutionContext(ExperienceId: "bunnies-fixture")));
    }

    [Fact]
    public void Resolver_requires_exact_association_kind_when_overriding()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var inherited = Association(animal, "locomotion.general", BehaviorAssociationKind.Capability)
            with { Scope = "global" };
        var replacement = Association(rabbit, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                animal,
                new BehaviorContractReference("locomotion.general", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [inherited, replacement],
                new BehaviorResolutionContext(ExperienceId: "bunnies-fixture")));
    }

    [Fact]
    public void Resolver_rejects_ambiguous_duplicate_inherited_declarations_for_override()
    {
        var animal = Concept("animal");
        var rabbit = Concept("rabbit");
        var first = Association(animal, "locomotion.general") with { Scope = "global" };
        var duplicate = first with { Provenance = "fixture:duplicate-source" };
        var replacement = Association(rabbit, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                animal,
                new BehaviorContractReference("locomotion.general", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, animal)
        };

        Assert.Throws<InvalidOperationException>(() =>
            OntologyBehaviorResolver.Resolve(rabbit, relationships, [first, duplicate, replacement],
                new BehaviorResolutionContext(ExperienceId: "bunnies-fixture")));
    }


    [Theory]
    [InlineData(" locomotion.general", "1.0.0")]
    [InlineData("locomotion.general ", "1.0.0")]
    [InlineData("locomotion.general", " 1.0.0")]
    [InlineData("locomotion.general", "1.0.0 ")]
    public void Contract_reference_rejects_surrounding_whitespace(string id, string version)
    {
        var contract = new BehaviorContractReference(id, version);

        Assert.Throws<ArgumentException>(() => contract.Validate());
    }

    [Fact]
    public void Resolver_accepts_override_when_declaring_branch_is_not_the_canonical_shortest_path()
    {
        var rabbit = Concept("rabbit");
        var shortBranch = Concept("short-branch");
        var longBranch = Concept("long-branch");
        var middle = Concept("middle");
        var sharedAncestor = Concept("shared-ancestor");

        var inherited = Association(sharedAncestor, "locomotion.general") with { Scope = "global" };
        var replacement = Association(longBranch, "locomotion.rabbit-specific") with
        {
            Scope = "global",
            Overrides = new BehaviorAssociationOverride(
                sharedAncestor,
                new BehaviorContractReference("locomotion.general", "1.0.0"),
                BehaviorAssociationKind.Behavior)
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, shortBranch),
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, longBranch),
            new OntologyRelationship(shortBranch, OntologyBehaviorResolver.SpecializesPredicate, sharedAncestor),
            new OntologyRelationship(longBranch, OntologyBehaviorResolver.SpecializesPredicate, middle),
            new OntologyRelationship(middle, OntologyBehaviorResolver.SpecializesPredicate, sharedAncestor)
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, relationships, [inherited, replacement],
            new BehaviorResolutionContext(ExperienceId: "bunnies-fixture"));

        var result = Assert.Single(resolved);
        Assert.Equal("locomotion.rabbit-specific", result.Association.Contract.Id);
        Assert.Equal(new[] { rabbit, longBranch }, result.InheritancePath);
    }

    [Fact]
    public void Resolver_accepts_exclusion_when_declaring_branch_is_not_the_canonical_shortest_path()
    {
        var rabbit = Concept("rabbit");
        var shortBranch = Concept("short-branch");
        var longBranch = Concept("long-branch");
        var middle = Concept("middle");
        var sharedAncestor = Concept("shared-ancestor");

        var inherited = Association(sharedAncestor, "locomotion.general") with { Scope = "global" };
        var exclusion = Association(longBranch, "perception.special") with
        {
            Scope = "global",
            Excludes = new[]
            {
                new BehaviorAssociationExclusion(
                    sharedAncestor,
                    new BehaviorContractReference("locomotion.general", "1.0.0"),
                    BehaviorAssociationKind.Behavior)
            }
        };
        var relationships = new[]
        {
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, shortBranch),
            new OntologyRelationship(rabbit, OntologyBehaviorResolver.SpecializesPredicate, longBranch),
            new OntologyRelationship(shortBranch, OntologyBehaviorResolver.SpecializesPredicate, sharedAncestor),
            new OntologyRelationship(longBranch, OntologyBehaviorResolver.SpecializesPredicate, middle),
            new OntologyRelationship(middle, OntologyBehaviorResolver.SpecializesPredicate, sharedAncestor)
        };

        var resolved = OntologyBehaviorResolver.Resolve(
            rabbit, relationships, [inherited, exclusion],
            new BehaviorResolutionContext(ExperienceId: "bunnies-fixture"));

        Assert.Equal(new[] { "perception.special" }, resolved.Select(item => item.Association.Contract.Id));
        Assert.Equal(new[] { rabbit, longBranch }, Assert.Single(resolved).InheritancePath);
    }
}
