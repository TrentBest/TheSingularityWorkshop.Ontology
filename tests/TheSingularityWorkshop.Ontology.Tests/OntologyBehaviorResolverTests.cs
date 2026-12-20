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
