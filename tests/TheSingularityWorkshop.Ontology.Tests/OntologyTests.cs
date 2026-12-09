using System.Numerics;
using Xunit;

namespace TheSingularityWorkshop.Ontology.Tests;

public sealed class OntologyTests
{
    [Fact]
    public void Workshop_schema_exposes_the_nine_canonical_layers_in_order()
    {
        Assert.Equal(9, WorkshopOntologySchema.LayerCount);
        Assert.Equal(
            ["Paradigm", "Domain", "Kingdom", "Phylum", "Class", "Order", "Family", "Genus", "Species"],
            WorkshopOntologySchema.LayerNames);

        var definition = WorkshopOntologySchema.CreateDefinition(
            9001,
            "Workshop",
            "1.0.0",
            101, 102, 103, 104, 105, 106, 107, 108, 109);

        Assert.True(WorkshopOntologySchema.IsCanonical(definition));
        Assert.Equal(9, definition.Layers.Count);
        Assert.Equal(0, definition.Layers[0].Order);
        Assert.Equal("Paradigm", definition.Layers[0].Name);
        Assert.Equal(8, definition.Layers[8].Order);
        Assert.Equal("Species", definition.Layers[8].Name);
    }

    [Fact]
    public void Workshop_schema_requires_nine_unique_nonzero_layer_ids()
    {
        Assert.Throws<ArgumentException>(() =>
            WorkshopOntologySchema.CreateLayers(1, 2, 3));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            WorkshopOntologySchema.CreateLayers(1, 2, 3, 4, 5, 6, 7, 8, 0));

        Assert.Throws<ArgumentException>(() =>
            WorkshopOntologySchema.CreateLayers(1, 2, 3, 4, 5, 6, 7, 8, 8));
    }

    [Fact]
    public void Generic_ontology_definitions_remain_free_to_use_other_layer_counts()
    {
        var fiveLayerOntology = new OntologyDefinition(
            100,
            "FiveLayerExample",
            "1.0.0",
            [
                new(1, "One", 0),
                new(2, "Two", 1),
                new(3, "Three", 2),
                new(4, "Four", 3),
                new(5, "Five", 4)
            ]);

        fiveLayerOntology.Validate();

        Assert.Equal(5, fiveLayerOntology.Layers.Count);
        Assert.False(WorkshopOntologySchema.IsCanonical(fiveLayerOntology));
    }

    [Fact]
    public void Workshop_schema_reports_invalid_layer_orders_as_noncanonical()
    {
        var invalid = new OntologyDefinition(
            9002,
            "InvalidWorkshop",
            "1.0.0",
            [
                new(101, "Paradigm", 0),
                new(102, "Domain", 1),
                new(103, "Kingdom", 2),
                new(104, "Phylum", 3),
                new(105, "Class", 4),
                new(106, "Order", 5),
                new(107, "Family", 6),
                new(108, "Genus", 7),
                new(109, "Species", 7)
            ]);

        Assert.False(WorkshopOntologySchema.IsCanonical(invalid));
    }

    [Fact]
    public void Workshop_schema_creates_addresses_only_with_nine_coordinates()
    {
        var definition = WorkshopOntologySchema.CreateDefinition(
            9003,
            "Workshop",
            "1.0.0",
            101, 102, 103, 104, 105, 106, 107, 108, 109);

        var address = WorkshopOntologySchema.CreateAddress(
            definition,
            "life/animal/fish",
            OntologyIndex.Create(1, 2, 3, 4, 5, 6, 7, 8, 9));

        Assert.Equal(9, address.Index.Rank);
        Assert.Equal("ontology://9003/1.0.0/life/animal/fish", address.ToString());

        Assert.Throws<ArgumentException>(() =>
            WorkshopOntologySchema.CreateAddress(definition, "life/animal/fish", new OntologyIndex(42)));
    }

    [Fact]
    public void Ontology_allows_arbitrary_layer_count()
    {
        var ontology = new OntologyDefinition(
            100,
            "FiveLayerExample",
            "1.0.0",
            [
                new(1, "One", 0),
                new(2, "Two", 1),
                new(3, "Three", 2),
                new(4, "Four", 3),
                new(5, "Five", 4)
            ]);

        ontology.Validate();

        Assert.Equal(5, ontology.Layers.Count);
    }



    [Fact]
    public void Ontology_rejects_invalid_layer_declarations()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new OntologyDefinition(1, "Invalid", "1.0.0", [new(0, "Layer", 0)]).Validate());

        Assert.Throws<ArgumentException>(() =>
            new OntologyDefinition(1, "Invalid", "1.0.0", [new(1, "", 0)]).Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new OntologyDefinition(1, "Invalid", "1.0.0", [new(1, "Layer", -1)]).Validate());

        Assert.Throws<ArgumentException>(() =>
            new OntologyDefinition(
                1,
                "Invalid",
                "1.0.0",
                [new(1, "One", 0), new(2, "Two", 0)]).Validate());
    }

    [Fact]
    public void Ontologies_can_coexist_by_identity_and_version()
    {
        var set = new OntologySet();

        set.Add(new OntologyDefinition(1, "Animals", "1.0.0", []));
        set.Add(new OntologyDefinition(2, "AEC", "1.0.0", []));
        set.Add(new OntologyDefinition(1, "Animals", "2.0.0", []));

        Assert.Equal(3, set.Definitions.Count);
        Assert.True(set.TryGet(1, "2.0.0", out var animals));
        Assert.Equal("Animals", animals!.Name);
    }

    [Fact]
    public void Ontology_set_snapshots_layer_collections_on_registration()
    {
        var callerLayers = new List<OntologyLayerDefinition>
        {
            new(1, "Original", 0)
        };
        var definition = new OntologyDefinition(77, "Snapshot", "1.0.0", callerLayers);
        var set = new OntologySet();

        set.Add(definition);
        callerLayers[0] = new OntologyLayerDefinition(2, "Mutated", 0);
        callerLayers.Add(new OntologyLayerDefinition(3, "Added later", 1));

        Assert.True(set.TryGet(77, "1.0.0", out var registered));
        Assert.Single(registered!.Layers);
        Assert.Equal(new OntologyLayerDefinition(1, "Original", 0), registered.Layers[0]);
        Assert.IsNotType<List<OntologyLayerDefinition>>(registered.Layers);
    }

    [Fact]
    public void Address_is_qualified_by_ontology_identity()
    {
        var address = OntologyAddress.Create(42, "1.0.0", "/life/animal/fish/locomotion/swim");

        Assert.Equal("ontology://42/1.0.0/life/animal/fish/locomotion/swim", address.ToString());
    }

    [Fact]
    public void Address_can_carry_a_scalar_integer_index()
    {
        var address = OntologyAddress.Create(
            42,
            "1.0.0",
            "life/animal/fish",
            new OntologyIndex(17));

        Assert.True(address.Index.IsScalar);
        Assert.Equal(17UL, address.Index.Value);
    }

    [Fact]
    public void Address_can_carry_a_multidimensional_integer_index()
    {
        var address = OntologyAddress.Create(
            42,
            "1.0.0",
            "life/animal/fish",
            OntologyIndex.Create(2, 14, 7, 3));

        Assert.Equal(4, address.Index.Rank);
        Assert.Equal(2UL, address.Index[0]);
        Assert.Equal(14UL, address.Index[1]);
        Assert.Equal(7UL, address.Index[2]);
        Assert.Equal(3UL, address.Index[3]);
        Assert.Equal("[2,14,7,3]", address.Index.ToString());
    }

    [Fact]
    public void Scalar_and_single_coordinate_forms_have_the_same_identity()
    {
        Assert.Equal(new OntologyIndex(17), OntologyIndex.Create(17));
    }

    [Fact]
    public void Empty_multidimensional_index_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => OntologyIndex.Create());
    }

    [Fact]
    public void Full_ulong_address_space_scales_exponentially_with_rank()
    {
        var fiveDimensions = OntologyIndexSpace.FullUInt64(5);
        var nineDimensions = OntologyIndexSpace.FullUInt64(9);

        Assert.Equal(BigInteger.One << 320, fiveDimensions.Cardinality);
        Assert.Equal(BigInteger.One << 576, nineDimensions.Cardinality);
    }

    [Fact]
    public void Bounded_N_dimensional_space_can_flatten_and_unflatten()
    {
        var space = OntologyIndexSpace.Create(3, 20, 10, 5);
        var index = OntologyIndex.Create(2, 14, 7, 3);

        var offset = space.Flatten(index);

        Assert.Equal(new BigInteger(2738), offset);
        Assert.Equal(index, space.Unflatten(offset));
    }

    [Fact]
    public void Index_space_rejects_invalid_coordinates()
    {
        var space = OntologyIndexSpace.Create(3, 20, 10);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => space.Flatten(OntologyIndex.Create(3, 0, 0)));

        Assert.Throws<ArgumentException>(
            () => space.Flatten(new OntologyIndex(1)));
    }

    [Fact]
    public void Full_ulong_index_space_round_trips_the_maximum_coordinate()
    {
        var space = OntologyIndexSpace.FullUInt64(2);
        var maximum = OntologyIndex.Create(ulong.MaxValue, ulong.MaxValue);

        var offset = space.Flatten(maximum);

        Assert.Equal((BigInteger.One << 128) - BigInteger.One, offset);
        Assert.Equal(maximum, space.Unflatten(offset));
    }

    [Fact]
    public void Index_space_rejects_zero_and_unrepresentable_dimension_extents()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => OntologyIndexSpace.Create(3, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new OntologyIndexSpace(BigInteger.One << 64 + 1));
    }

    [Fact]
    public void Index_space_rejects_offsets_outside_its_cardinality()
    {
        var space = OntologyIndexSpace.Create(2, 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => space.Unflatten(BigInteger.MinusOne));
        Assert.Throws<ArgumentOutOfRangeException>(() => space.Unflatten(space.Cardinality));
    }

    [Fact]
    public void Relationships_can_cross_ontology_boundaries()
    {
        var source = OntologyAddress.Create(1, "1.0.0", "life/animal/fish");
        var target = OntologyAddress.Create(2, "1.0.0", "animation/swim");

        var relationship = new OntologyRelationship(source, "manifests-as", target);

        relationship.Validate();

        Assert.Equal(target, relationship.Target);
    }
    [Fact]
    public void Address_rejects_invalid_identity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            OntologyAddress.Create(0, "1.0.0", "life"));

        Assert.Throws<ArgumentException>(() =>
            OntologyAddress.Create(42, "", "life"));

        Assert.Throws<ArgumentException>(() =>
            OntologyAddress.Create(42, "1.0.0", ""));

        Assert.Throws<ArgumentNullException>(() =>
            OntologyAddress.Create(42, "1.0.0", null!));
    }

    [Fact]
    public void Default_address_is_rejected_by_validation()
    {
        var address = default(OntologyAddress);

        Assert.Throws<ArgumentOutOfRangeException>(() => address.Validate());
    }

    [Fact]
    public void Relationships_reject_invalid_addresses_and_predicates()
    {
        var invalidSource = new OntologyRelationship(
            default,
            "manifests-as",
            OntologyAddress.Create(2, "1.0.0", "animation/swim"));

        Assert.Throws<ArgumentOutOfRangeException>(() => invalidSource.Validate());

        var invalidPredicate = new OntologyRelationship(
            OntologyAddress.Create(1, "1.0.0", "life/animal/fish"),
            " ",
            OntologyAddress.Create(2, "1.0.0", "animation/swim"));

        Assert.Throws<ArgumentException>(() => invalidPredicate.Validate());
    }


    [Fact]
    public void Ontology_definition_rejects_null_layer_collections_and_entries()
    {
        var missingLayers = new OntologyDefinition(1, "MissingLayers", "1.0.0", null!);
        Assert.Throws<ArgumentNullException>(() => missingLayers.Validate());

        var nullEntry = new OntologyDefinition(
            2,
            "NullLayer",
            "1.0.0",
            new OntologyLayerDefinition[] { null! });
        Assert.Throws<ArgumentException>(() => nullEntry.Validate());
    }


    [Fact]
    public void Address_serializer_round_trips_scalar_identity_and_escaped_path_content()
    {
        var address = OntologyAddress.Create(
            42,
            "release/candidate 1",
            "life/animal/fish/%spawn?mode=deep",
            new OntologyIndex(ulong.MaxValue));

        var serialized = OntologyAddressSerializer.Serialize(address);
        var restored = OntologyAddressSerializer.Deserialize(serialized);

        Assert.Equal(address, restored);

        using var document = System.Text.Json.JsonDocument.Parse(serialized);
        var root = document.RootElement;
        Assert.Equal(1, root.GetProperty("formatVersion").GetInt32());
        Assert.Equal("scalar", root.GetProperty("indexKind").GetString());
        Assert.Equal("42", root.GetProperty("ontologyId").GetString());
        Assert.Equal("18446744073709551615", root.GetProperty("coordinates")[0].GetString());
    }

    [Fact]
    public void Address_serializer_round_trips_multidimensional_maximum_coordinates()
    {
        var address = OntologyAddress.Create(
            ulong.MaxValue,
            "1.0.0",
            "world/region/sector",
            OntologyIndex.Create(0, 1, ulong.MaxValue, 3));

        var restored = OntologyAddressSerializer.Deserialize(
            OntologyAddressSerializer.Serialize(address));

        Assert.Equal(address, restored);
        Assert.Equal(4, restored.Index.Rank);
        Assert.Equal(ulong.MaxValue, restored.Index[2]);
        var serialized = OntologyAddressSerializer.Serialize(address);
        using var document = System.Text.Json.JsonDocument.Parse(serialized);
        var root = document.RootElement;
        Assert.Equal("18446744073709551615", root.GetProperty("ontologyId").GetString());
        Assert.Equal("18446744073709551615", root.GetProperty("coordinates")[2].GetString());
        Assert.Equal("coordinates", root.GetProperty("indexKind").GetString());
    }

    [Fact]
    public void Address_serializer_rejects_unsupported_or_inconsistent_formats()
    {
        Assert.Throws<System.Text.Json.JsonException>(() =>
            OntologyAddressSerializer.Deserialize(
                """{"formatVersion":2,"ontologyId":"1","ontologyVersion":"1.0.0","path":"x","indexKind":"scalar","coordinates":["0"]}"""));

        Assert.Throws<System.Text.Json.JsonException>(() =>
            OntologyAddressSerializer.Deserialize(
                """{"formatVersion":1,"ontologyId":"1","ontologyVersion":"1.0.0","path":"x","indexKind":"coordinates","coordinates":["0"]}"""));

        Assert.Throws<System.Text.Json.JsonException>(() =>
            OntologyAddressSerializer.Deserialize(
                """{"formatVersion":1,"ontologyId":"1","ontologyVersion":"1.0.0","path":"x","indexKind":"scalar","coordinates":[]}"""));
    }

    [Fact]
    public void Address_serializer_rejects_null_input_and_invalid_addresses()
    {
        Assert.Throws<ArgumentNullException>(() =>
            OntologyAddressSerializer.Deserialize(null!));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            OntologyAddressSerializer.Serialize(default));
    }


    [Fact]
    public void Address_serializer_distinguishes_addresses_with_identical_display_text()
    {
        var first = OntologyAddress.Create(42, "1.0.0", "life/animal/fish", new OntologyIndex(1));
        var second = OntologyAddress.Create(42, "1.0.0", "life/animal/fish", new OntologyIndex(2));

        Assert.Equal(first.ToString(), second.ToString());
        Assert.NotEqual(first, second);
        Assert.NotEqual(
            OntologyAddressSerializer.Serialize(first),
            OntologyAddressSerializer.Serialize(second));
    }

}
