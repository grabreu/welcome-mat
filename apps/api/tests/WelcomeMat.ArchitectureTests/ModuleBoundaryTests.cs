using ArchUnitNET.xUnitV3;
using WelcomeMat.ArchitectureTests.TestSupport;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace WelcomeMat.ArchitectureTests;

public class ModuleBoundaryTests
{
    public static TheoryData<string> ModuleNames => [.. Solution.ModuleImplementations.Select(m => m.Name)];

    public static TheoryData<string> ContractNames => [.. Solution.ModuleContracts.Select(m => m.Name)];

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void ModuleReachesOtherModulesOnlyThroughTheirContracts(string module)
    {
        var source = Solution.Get(module);
        var otherImplementations = Solution.TypesIn($"implementations of modules other than {module}", Solution.ModuleImplementations.Where(m => m != source));

        Types()
            .That()
            .ResideInAssembly(source)
            .Should()
            .NotDependOnAny(otherImplementations)
            .Because("modules talk to each other only through Contracts")
            .WithoutRequiringPositiveResults()
            .Check(Solution.Architecture);
    }

    [Theory]
    [MemberData(nameof(ContractNames))]
    public void ContractsDoNotDependOnAnyModuleImplementation(string contracts)
    {
        var source = Solution.Get(contracts);
        var moduleImplementations = Solution.TypesIn("module implementations", Solution.ModuleImplementations);

        Types()
            .That()
            .ResideInAssembly(source)
            .Should()
            .NotDependOnAny(moduleImplementations)
            .Because("contracts are shared with other modules and must not leak implementation types")
            .WithoutRequiringPositiveResults()
            .Check(Solution.Architecture);
    }
}
