namespace TheSingularityWorkshop.Ontology;

/// <summary>The semantic category of a reusable contract associated with a concept.</summary>
public enum BehaviorAssociationKind
{
    /// <summary>Associates a concept with a behavior contract.</summary>
    Behavior,
    /// <summary>Associates a concept with a control contract.</summary>
    Control,
    /// <summary>Associates a concept with a capability contract.</summary>
    Capability
}

/// <summary>The context dimension that constrains a semantic association.</summary>
public enum BehaviorAssociationScopeKind
{
    /// <summary>The association applies in every resolution context.</summary>
    Global,
    /// <summary>The association applies to one experience.</summary>
    Experience,
    /// <summary>The association applies in one environment.</summary>
    Environment,
    /// <summary>The association applies to one entity instance.</summary>
    Instance
}

/// <summary>A validated, typed scope for a behavior association.</summary>
public sealed record BehaviorAssociationScope(BehaviorAssociationScopeKind Kind, string? Target = null)
{
    /// <summary>Creates an association scope that applies globally.</summary>
    public static BehaviorAssociationScope Global { get; } = new(BehaviorAssociationScopeKind.Global);

    /// <summary>Validates the scope kind and target.</summary>
    public void Validate()
    {
        if (!Enum.IsDefined(Kind))
            throw new ArgumentOutOfRangeException(nameof(Kind));
        if (Kind == BehaviorAssociationScopeKind.Global)
        {
            if (!string.IsNullOrWhiteSpace(Target))
                throw new ArgumentException("Global scope cannot have a target.", nameof(Target));
            return;
        }
        if (string.IsNullOrWhiteSpace(Target) || Target.Trim() != Target || Target == "*")
            throw new ArgumentException("A non-global scope requires a specific, non-wildcard target.", nameof(Target));
    }

    /// <summary>Parses the stable textual form kind:target; global is written as global.</summary>
    public static BehaviorAssociationScope Parse(string value)
    {
        if (string.Equals(value, "global", StringComparison.Ordinal))
            return Global;
        var separator = value.IndexOf(':');
        if (separator <= 0 || separator == value.Length - 1)
            throw new ArgumentException("Scope must be 'global' or '<kind>:<target>'.", nameof(value));
        var kind = value[..separator] switch
        {
            "experience" => BehaviorAssociationScopeKind.Experience,
            "environment" => BehaviorAssociationScopeKind.Environment,
            "instance" => BehaviorAssociationScopeKind.Instance,
            _ => throw new ArgumentException("Unknown association scope kind.", nameof(value))
        };
        var scope = new BehaviorAssociationScope(kind, value[(separator + 1)..]);
        scope.Validate();
        return scope;
    }
}

/// <summary>The context dimension that may satisfy a scoped association.</summary>
public sealed record BehaviorResolutionContext(string? ExperienceId = null, string? EnvironmentId = null, string? InstanceId = null)
{
    /// <summary>Validates any supplied context identifiers.</summary>
    public void Validate()
    {
        ValidateIdentifier(ExperienceId, nameof(ExperienceId));
        ValidateIdentifier(EnvironmentId, nameof(EnvironmentId));
        ValidateIdentifier(InstanceId, nameof(InstanceId));
    }

    private static void ValidateIdentifier(string? value, string name)
    {
        if (value is not null && (string.IsNullOrWhiteSpace(value) || value.Trim() != value))
            throw new ArgumentException("Context identifiers must be non-empty and have no surrounding whitespace.", name);
    }
}

/// <summary>Whether a consumer must satisfy an associated contract.</summary>
public enum BehaviorContractRequirement
{
    /// <summary>The contract may be used when available.</summary>
    Optional,
    /// <summary>The contract must be satisfied by a compatible consumer.</summary>
    Required
}

/// <summary>A stable, independently versioned semantic contract identity.</summary>
public sealed record BehaviorContractReference(string Id, string Version)
{
    /// <summary>Validates that the contract identity and version are present.</summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id) || Id.Trim() != Id)
            throw new ArgumentException("Contract IDs are required and cannot have surrounding whitespace.", nameof(Id));
        if (string.IsNullOrWhiteSpace(Version) || Version.Trim() != Version)
            throw new ArgumentException("Contract versions are required and cannot have surrounding whitespace.", nameof(Version));
    }
}

/// <summary>An exact inherited association identity that an explicit declaration replaces.</summary>
public sealed record BehaviorAssociationOverride(
    OntologyAddress Concept,
    BehaviorContractReference Contract,
    BehaviorAssociationKind Kind)
{
    /// <summary>Validates the exact association identity being replaced.</summary>
    public void Validate()
    {
        Concept.Validate();
        ArgumentNullException.ThrowIfNull(Contract);
        Contract.Validate();
        if (!Enum.IsDefined(Kind))
            throw new ArgumentOutOfRangeException(nameof(Kind));
    }
}

/// <summary>An exact inherited association identity that a concept explicitly excludes.</summary>
public sealed record BehaviorAssociationExclusion(
    OntologyAddress Concept,
    BehaviorContractReference Contract,
    BehaviorAssociationKind Kind)
{
    /// <summary>Validates the exact association identity being excluded.</summary>
    public void Validate()
    {
        Concept.Validate();
        ArgumentNullException.ThrowIfNull(Contract);
        Contract.Validate();
        if (!Enum.IsDefined(Kind))
            throw new ArgumentOutOfRangeException(nameof(Kind));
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
    string Provenance,
    BehaviorAssociationOverride? Overrides = null,
    IReadOnlyList<BehaviorAssociationExclusion>? Excludes = null)
{
    /// <summary>Gets the typed scope represented by the stable textual scope value.</summary>
    public BehaviorAssociationScope TypedScope => BehaviorAssociationScope.Parse(Scope);

    /// <summary>Creates an association using a typed scope.</summary>
    public BehaviorAssociation(
        OntologyAddress concept,
        BehaviorContractReference contract,
        BehaviorAssociationKind kind,
        BehaviorContractRequirement requirement,
        BehaviorAssociationScope scope,
        string provenance)
        : this(concept, contract, kind, requirement,
            scope is null ? throw new ArgumentNullException(nameof(scope)) :
                scope.Kind == BehaviorAssociationScopeKind.Global ? "global" :
                $"{scope.Kind.ToString().ToLowerInvariant()}:{scope.Target}", provenance)
    {
        scope.Validate();
    }

    /// <summary>Validates the concept, contract, classification, scope, and provenance.</summary>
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
        TypedScope.Validate();
        Overrides?.Validate();
        if (Excludes is not null)
        {
            foreach (var exclusion in Excludes)
            {
                ArgumentNullException.ThrowIfNull(exclusion);
                exclusion.Validate();
                if (exclusion.Concept == Concept)
                    throw new ArgumentException("An association can only exclude an association declared on an ancestor concept.", nameof(Excludes));
            }
        }
        if (Overrides is not null && Overrides.Concept == Concept)
            throw new ArgumentException("An association can only override an association declared on an ancestor concept.", nameof(Overrides));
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
    /// <summary>Gets whether the association was inherited from an ancestor concept.</summary>
    public bool IsInherited => InheritancePath.Count > 1;
}

/// <summary>
/// Deterministically resolves typed semantic associations over explicit
/// <c>specializes</c> relationships. It does not load providers or execute behavior.
/// Relationship direction is child (Source) to parent (Target).
/// </summary>
public static class OntologyBehaviorResolver
{
    /// <summary>The exact predicate used for child-to-parent specialization edges.</summary>
    public const string SpecializesPredicate = "specializes";

    /// <summary>
    /// Resolves direct and inherited contract associations for a concept using
    /// explicit specialization edges, rejecting reachable inheritance cycles.
    /// </summary>
    /// <param name="concept">The concept whose applicable associations are requested.</param>
    /// <param name="relationships">The ontology relationships to inspect.</param>
    /// <param name="associations">The declared semantic contract associations.</param>
    /// <returns>Deterministically ordered associations with their inheritance paths.</returns>
    public static IReadOnlyList<ResolvedBehaviorAssociation> Resolve(
        OntologyAddress concept,
        IEnumerable<OntologyRelationship> relationships,
        IEnumerable<BehaviorAssociation> associations) =>
        ResolveCore(concept, relationships, associations, null);

    /// <summary>
    /// Resolves associations and retains only global declarations or declarations
    /// whose typed scope target exactly matches the supplied context.
    /// </summary>
    public static IReadOnlyList<ResolvedBehaviorAssociation> Resolve(
        OntologyAddress concept,
        IEnumerable<OntologyRelationship> relationships,
        IEnumerable<BehaviorAssociation> associations,
        BehaviorResolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Validate();
        return ResolveCore(concept, relationships, associations, context);
    }

    private static IReadOnlyList<ResolvedBehaviorAssociation> ResolveCore(
        OntologyAddress concept,
        IEnumerable<OntologyRelationship> relationships,
        IEnumerable<BehaviorAssociation> associations,
        BehaviorResolutionContext? context)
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

        var paths = BuildCanonicalPaths(concept, parents);

        var applicable = declarations
            .Where(declaration => paths.ContainsKey(declaration.Concept))
            .Where(declaration => context is null || IsInScope(declaration.TypedScope, context))
            .ToArray();

        var overrides = applicable.Where(declaration => declaration.Overrides is not null).ToArray();
        var exclusions = applicable.Where(declaration => declaration.Excludes is { Count: > 0 }).ToArray();
        if ((overrides.Length > 0 || exclusions.Length > 0) && context is null)
            throw new InvalidOperationException("Explicit association overrides and exclusions require a resolution context.");

        var suppressed = new HashSet<BehaviorAssociation>();
        var explicitTargets = new HashSet<(OntologyAddress Concept, string ContractId, string ContractVersion, BehaviorAssociationKind Kind)>();
        foreach (var declaration in overrides)
        {
            var target = declaration.Overrides!;
            if (!IsAncestorOf(declaration.Concept, target.Concept, parents))
                throw new InvalidOperationException($"Override target '{target.Concept}' is not an ancestor of '{declaration.Concept}'.");

            var matches = applicable.Where(candidate =>
                candidate.Concept == target.Concept &&
                candidate.Contract == target.Contract &&
                candidate.Kind == target.Kind).ToArray();
            if (matches.Length != 1)
                throw new InvalidOperationException(
                    $"Override from '{declaration.Concept}' must identify exactly one applicable inherited association; found {matches.Length}.");

            var key = (target.Concept, target.Contract.Id, target.Contract.Version, target.Kind);
            if (!explicitTargets.Add(key))
                throw new InvalidOperationException($"Multiple declarations override or exclude the same inherited association '{target.Contract.Id}@{target.Contract.Version}'.");

            suppressed.Add(matches[0]);
        }

        foreach (var declaration in exclusions)
        {
            foreach (var target in declaration.Excludes!)
            {
                if (!IsAncestorOf(declaration.Concept, target.Concept, parents))
                    throw new InvalidOperationException($"Exclusion target '{target.Concept}' is not an ancestor of '{declaration.Concept}'.");

                var matches = applicable.Where(candidate =>
                    candidate.Concept == target.Concept &&
                    candidate.Contract == target.Contract &&
                    candidate.Kind == target.Kind).ToArray();
                if (matches.Length != 1)
                    throw new InvalidOperationException(
                        $"Exclusion from '{declaration.Concept}' must identify exactly one applicable inherited association; found {matches.Length}.");

                var key = (target.Concept, target.Contract.Id, target.Contract.Version, target.Kind);
                if (!explicitTargets.Add(key))
                    throw new InvalidOperationException($"Multiple declarations override or exclude the same inherited association '{target.Contract.Id}@{target.Contract.Version}'.");

                suppressed.Add(matches[0]);
            }
        }

        var resolved = applicable
            .Where(declaration => !suppressed.Contains(declaration))
            .Select(declaration => new ResolvedBehaviorAssociation(
                declaration,
                paths[declaration.Concept]))
            .OrderBy(item => item.Association.Contract.Id, StringComparer.Ordinal)
            .ThenBy(item => item.Association.Contract.Version, StringComparer.Ordinal)
            .ThenBy(item => item.Association.Kind)
            .ThenBy(item => AddressKey(item.Association.Concept), StringComparer.Ordinal)
            .ThenBy(item => item.Association.Scope, StringComparer.Ordinal)
            .ThenBy(item => item.Association.Requirement)
            .ThenBy(item => item.Association.Provenance, StringComparer.Ordinal)
            .ThenBy(item => item.Association.Overrides?.ToString(), StringComparer.Ordinal)
            .ThenBy(item => string.Join("|", (item.Association.Excludes ?? Array.Empty<BehaviorAssociationExclusion>())
                .OrderBy(exclusion => AddressKey(exclusion.Concept), StringComparer.Ordinal)
                .ThenBy(exclusion => exclusion.Contract.Id, StringComparer.Ordinal)
                .ThenBy(exclusion => exclusion.Contract.Version, StringComparer.Ordinal)
                .ThenBy(exclusion => exclusion.Kind)
                .Select(exclusion => $"{AddressKey(exclusion.Concept)}:{exclusion.Contract.Id}@{exclusion.Contract.Version}:{exclusion.Kind}")), StringComparer.Ordinal)
            .ToArray();

        return Array.AsReadOnly(resolved);
    }

    private static bool IsAncestorOf(
        OntologyAddress descendant,
        OntologyAddress ancestor,
        IReadOnlyDictionary<OntologyAddress, OntologyAddress[]> parents)
    {
        var pending = new Stack<OntologyAddress>();
        var visited = new HashSet<OntologyAddress>();
        pending.Push(descendant);

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (!visited.Add(current))
                continue;
            if (current == ancestor)
                return true;
            if (parents.TryGetValue(current, out var directParents))
            {
                foreach (var parent in directParents)
                    pending.Push(parent);
            }
        }

        return false;
    }

    private static bool IsInScope(BehaviorAssociationScope scope, BehaviorResolutionContext context) =>
        scope.Kind switch
        {
            BehaviorAssociationScopeKind.Global => true,
            BehaviorAssociationScopeKind.Experience => scope.Target == "any" ? context.ExperienceId is not null : string.Equals(scope.Target, context.ExperienceId, StringComparison.Ordinal),
            BehaviorAssociationScopeKind.Environment => scope.Target == "any" ? context.EnvironmentId is not null : string.Equals(scope.Target, context.EnvironmentId, StringComparison.Ordinal),
            BehaviorAssociationScopeKind.Instance => scope.Target == "any" ? context.InstanceId is not null : string.Equals(scope.Target, context.InstanceId, StringComparison.Ordinal),
            _ => false
        };

    private static Dictionary<OntologyAddress, IReadOnlyList<OntologyAddress>> BuildCanonicalPaths(
        OntologyAddress root,
        IReadOnlyDictionary<OntologyAddress, OntologyAddress[]> parents)
    {
        // First collect the reachable subgraph once. This bounds work by vertices and edges,
        // rather than by the potentially exponential number of distinct inheritance paths.
        var reachable = new HashSet<OntologyAddress>();
        var pending = new Stack<OntologyAddress>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (!reachable.Add(current))
                continue;
            if (parents.TryGetValue(current, out var directParents))
            {
                foreach (var parent in directParents)
                    pending.Push(parent);
            }
        }

        // Kahn's algorithm detects any cycle in the reachable child-to-parent graph.
        // It is iterative, so deep ontologies do not consume the call stack.
        var incoming = reachable.ToDictionary(address => address, _ => 0);
        foreach (var child in reachable)
        {
            if (!parents.TryGetValue(child, out var directParents))
                continue;
            foreach (var parent in directParents)
                if (reachable.Contains(parent))
                    incoming[parent]++;
        }

        var acyclic = new Queue<OntologyAddress>(
            incoming.Where(pair => pair.Value == 0)
                .Select(pair => pair.Key)
                .OrderBy(AddressKey, StringComparer.Ordinal));
        var processed = 0;
        while (acyclic.Count > 0)
        {
            var current = acyclic.Dequeue();
            processed++;
            if (!parents.TryGetValue(current, out var directParents))
                continue;
            foreach (var parent in directParents)
            {
                if (!incoming.TryGetValue(parent, out var count))
                    continue;
                count--;
                incoming[parent] = count;
                if (count == 0)
                    acyclic.Enqueue(parent);
            }
        }

        if (processed != reachable.Count)
            throw new InvalidOperationException($"Specialization cycle detected in the inheritance graph reachable from '{root}'.");

        // Breadth-first traversal chooses a shortest path. Since each node's parents
        // are pre-sorted and the queue is FIFO, ties are resolved deterministically.
        var paths = new Dictionary<OntologyAddress, IReadOnlyList<OntologyAddress>>
        {
            [root] = Array.AsReadOnly(new[] { root })
        };
        var queue = new Queue<OntologyAddress>();
        queue.Enqueue(root);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!parents.TryGetValue(current, out var directParents))
                continue;

            foreach (var parent in directParents)
            {
                if (paths.ContainsKey(parent))
                    continue;
                paths[parent] = Array.AsReadOnly(paths[current].Append(parent).ToArray());
                queue.Enqueue(parent);
            }
        }

        return paths;
    }

    private static string AddressKey(OntologyAddress address) =>
        $"{address.OntologyId:D20}|{address.OntologyVersion}|{address.Path}|{address.Index}";
}
