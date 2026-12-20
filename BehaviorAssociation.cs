namespace TheSingularityWorkshop.Ontology;

/// <summary>The semantic category of a reusable contract associated with a concept.</summary>
public enum BehaviorAssociationKind
{
    Behavior,
    Control,
    Capability
}

/// <summary>Whether a consumer must satisfy an associated contract.</summary>
public enum BehaviorContractRequirement
{
    Optional,
    Required
}

/// <summary>A stable, independently versioned semantic contract identity.</summary>
public sealed record BehaviorContractReference(string Id, string Version)
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
            throw new ArgumentException("Contract IDs are required.", nameof(Id));
        if (string.IsNullOrWhiteSpace(Version))
            throw new ArgumentException("Contract versions are required.", nameof(Version));
    }
}

/// <summary>
/// Declares that a concept is associated with a semantic contract. This is a
/// requirement declaration only; it does not identify or execute a provider.
/// </summary>
public sealed record BehaviorAssociation(
    OntologyAddress Concept,
    BehaviorContractReference Contract,
    BehaviorAssociationKind Kind,
    BehaviorContractRequirement Requirement,
    string Scope,
    string Provenance)
{
    public void Validate()
    {
        Concept.Validate();
        ArgumentNullException.ThrowIfNull(Contract);
        Contract.Validate();
        if (!Enum.IsDefined(Kind))
            throw new ArgumentOutOfRangeException(nameof(Kind));
        if (!Enum.IsDefined(Requirement))
            throw new ArgumentOutOfRangeException(nameof(Requirement));
        if (string.IsNullOrWhiteSpace(Scope))
            throw new ArgumentException("Association scope is required.", nameof(Scope));
        if (string.IsNullOrWhiteSpace(Provenance))
            throw new ArgumentException("Association provenance is required.", nameof(Provenance));
    }
}

/// <summary>
/// One resolved semantic requirement and the explicit specialization chain
/// through which it applies. The path starts at the requested concept and
/// ends at the concept where the association was declared.
/// </summary>
public sealed record ResolvedBehaviorAssociation(
    BehaviorAssociation Association,
    IReadOnlyList<OntologyAddress> InheritancePath)
{
    public bool IsInherited => InheritancePath.Count > 1;
}

/// <summary>
/// Deterministically resolves typed semantic associations over explicit
/// <c>specializes</c> relationships. It does not load providers or execute behavior.
/// Relationship direction is child (Source) to parent (Target).
/// </summary>
public static class OntologyBehaviorResolver
{
    public const string SpecializesPredicate = "specializes";

    public static IReadOnlyList<ResolvedBehaviorAssociation> Resolve(
        OntologyAddress concept,
        IEnumerable<OntologyRelationship> relationships,
        IEnumerable<BehaviorAssociation> associations)
    {
        concept.Validate();
        ArgumentNullException.ThrowIfNull(relationships);
        ArgumentNullException.ThrowIfNull(associations);

        var edges = relationships.ToArray();
        var declarations = associations.ToArray();

        foreach (var edge in edges)
        {
            ArgumentNullException.ThrowIfNull(edge);
            edge.Validate();
        }

        foreach (var declaration in declarations)
        {
            ArgumentNullException.ThrowIfNull(declaration);
            declaration.Validate();
        }

        var parents = edges
            .Where(edge => string.Equals(edge.Predicate, SpecializesPredicate, StringComparison.Ordinal))
            .GroupBy(edge => edge.Source)
            .ToDictionary(
                group => group.Key,
                group => group.Select(edge => edge.Target).Distinct().OrderBy(AddressKey, StringComparer.Ordinal).ToArray());

        var paths = new Dictionary<OntologyAddress, IReadOnlyList<OntologyAddress>>();
        var active = new HashSet<OntologyAddress>();
        Visit(concept, [concept], parents, paths, active);

        var resolved = declarations
            .Where(declaration => paths.ContainsKey(declaration.Concept))
            .Select(declaration => new ResolvedBehaviorAssociation(
                declaration,
                paths[declaration.Concept]))
            .OrderBy(item => item.Association.Contract.Id, StringComparer.Ordinal)
            .ThenBy(item => item.Association.Contract.Version, StringComparer.Ordinal)
            .ThenBy(item => item.Association.Kind)
            .ThenBy(item => AddressKey(item.Association.Concept), StringComparer.Ordinal)
            .ThenBy(item => item.Association.Scope, StringComparer.Ordinal)
            .ToArray();

        return Array.AsReadOnly(resolved);
    }

    private static void Visit(
        OntologyAddress current,
        IReadOnlyList<OntologyAddress> path,
        IReadOnlyDictionary<OntologyAddress, OntologyAddress[]> parents,
        IDictionary<OntologyAddress, IReadOnlyList<OntologyAddress>> paths,
        ISet<OntologyAddress> active)
    {
        if (!active.Add(current))
            throw new InvalidOperationException($"Specialization cycle detected at '{current}'.");

        if (!paths.TryGetValue(current, out var existing) ||
            ComparePaths(path, existing) < 0)
            paths[current] = Array.AsReadOnly(path.ToArray());

        if (parents.TryGetValue(current, out var ancestors))
        {
            foreach (var parent in ancestors)
            {
                var nextPath = path.Append(parent).ToArray();
                Visit(parent, nextPath, parents, paths, active);
            }
        }

        active.Remove(current);
    }

    private static int ComparePaths(IReadOnlyList<OntologyAddress> left, IReadOnlyList<OntologyAddress> right)
    {
        var length = left.Count.CompareTo(right.Count);
        if (length != 0)
            return length;

        for (var index = 0; index < left.Count; index++)
        {
            var comparison = string.Compare(AddressKey(left[index]), AddressKey(right[index]), StringComparison.Ordinal);
            if (comparison != 0)
                return comparison;
        }

        return 0;
    }

    private static string AddressKey(OntologyAddress address) =>
        $"{address.OntologyId:D20}|{address.OntologyVersion}|{address.Path}|{address.Index}";
}
