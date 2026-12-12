#:package Isotope.DotNet
// The repository's build (docs/adr/0039): `dotnet run build.cs -- <targets> [--configuration Debug]`.
// CI runs `test`, the release runs `test pack`; the front-end checks (styles, D3 bundle, JS tests) stay
// in the workflow, which runs them with Node.
using Isotope;

return await new RepoBuild(args).Run();

partial class RepoBuild(string[] args) : IsotopeBuild(args)
{
    string Configuration => Option("Release");

    [Target]
    Cmd Restore() => DotNet.Restore();

    [Target, After(nameof(Restore))]
    Cmd Compile() => DotNet.Build(configuration: Configuration, noRestore: true);

    [Target, After(nameof(Compile))]
    Cmd Test() => DotNet.Test(configuration: Configuration, noBuild: true);

    // The solution packs its four packages (the others set IsPackable false).
    [Target, After(nameof(Compile))]
    Cmd Pack() => DotNet.Pack("DaisyBlazor.slnx", Configuration, noBuild: true, output: "artifacts");
}
