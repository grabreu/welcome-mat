using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace WelcomeMat.ArchitectureTests.TestSupport;

public static class Solution
{
    private const string ModulePrefix = "WelcomeMat.Modules.";

    public static readonly Architecture Architecture = new ArchLoader()
        .LoadFilteredDirectory(AppContext.BaseDirectory, ModulePrefix + "*.dll")
        .Build();

    public static readonly IReadOnlyList<Assembly> ModuleImplementations = [.. Architecture.Assemblies
        .Where(a => a.Name.StartsWith(ModulePrefix, StringComparison.Ordinal))
        .Where(a => !a.Name.EndsWith(".Contracts", StringComparison.Ordinal))
        .OrderBy(a => a.Name, StringComparer.Ordinal)];

    public static readonly IReadOnlyList<Assembly> ModuleContracts = [.. Architecture.Assemblies
        .Where(a => a.Name.StartsWith(ModulePrefix, StringComparison.Ordinal))
        .Where(a => a.Name.EndsWith(".Contracts", StringComparison.Ordinal))
        .OrderBy(a => a.Name, StringComparer.Ordinal)];

    public static Assembly Get(string name)
    {
        return Architecture.Assemblies.Single(a => a.Name == name);
    }

    public static IObjectProvider<IType> TypesIn(string description, IEnumerable<Assembly> assemblies)
    {
        var list = assemblies.ToArray();

        return list.Length == 0
            ? throw new InvalidOperationException($"'{description}' has no assemblies; the rule would pass without checking anything.")
            : (IObjectProvider<IType>)Types().That().ResideInAssembly(list[0], list[1..]).As(description);
    }
}
