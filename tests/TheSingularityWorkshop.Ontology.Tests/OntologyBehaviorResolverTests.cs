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
}
