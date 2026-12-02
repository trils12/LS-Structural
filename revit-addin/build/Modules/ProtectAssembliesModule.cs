using Build.Options;
using Microsoft.Extensions.Options;
using ModularPipelines.Attributes;
using ModularPipelines.Context;
using ModularPipelines.FileSystem;
using ModularPipelines.Git.Extensions;
using ModularPipelines.Modules;
using ModularPipelines.Options;
using Shouldly;
using Sourcy.DotNet;
using File = ModularPipelines.FileSystem.File;

namespace Build.Modules;

/// <summary>
///     Represents the pipeline step that protects the shipped assemblies with .NET Reactor.
/// </summary>
/// <remarks>
///     Reactor reads the compiler output in <c>bin\Release.R##\</c> and writes the protected assemblies over the copies in
///     <c>bin\Release.R##\publish\LSTool\</c>, the folder the installer packs. Reading the clean side keeps a second run from
///     protecting an already protected assembly.
/// </remarks>
[DependsOn<ResolveVersioningModule>]
[DependsOn<ResolveConfigurationsModule>]
[DependsOn<CompileProjectModule>]
public sealed class ProtectAssembliesModule(IOptions<ProtectOptions> protectOptions) : Module
{
    // Reactor skips a switch it does not know without a word (-antidebug protects nothing, -anti_debug does), so a name is accepted
    // only when the console's -help lists it or its step was seen in reactor.log.
    private static readonly HashSet<string> KnownSwitches =
    [
        "obfuscation", "obfuscate_public_types", "naming", "suppressildasm", "stringencryption", "control_flow", "flow_level",
        "hide_calls", "hide_calls_internals", "necrobit", "necrobit_comp", "antitamp", "anti_debug", "virtualization", "antistrong",
        "resourceencryption", "resourcecompression", "declarative_protection", "mapping_file"
    ];

    protected override async Task ExecuteModuleAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var unknownSwitches = protectOptions.Value.Switches.Keys.Where(name => !KnownSwitches.Contains(name)).ToArray();
        unknownSwitches.ShouldBeEmpty("Cannot protect the assemblies. Reactor ignores an unknown switch silently. Run it once by hand, find the step in the log, then add the name to KnownSwitches.");

        var reactorExe = ResolveReactorExecutable();

        if (protectOptions.Value.AllowTrial)
        {
            context.Summary.KeyValue("Protect", "WARNING", "allow-trial: an unlicensed Reactor stamps a 14-day kill switch into the assemblies. Do not ship this build.");
        }

        var versioningResult = await context.GetModule<ResolveVersioningModule>();
        var configurationsResult = await context.GetModule<ResolveConfigurationsModule>();
        var versioning = versioningResult.ValueOrDefault!;
        var configurations = configurationsResult.ValueOrDefault!;

        // Each configuration has its own bin, publish and log folder.
        await Task.WhenAll(configurations.Select(configuration =>
            context.SubModule(configuration, async () => await ProtectAsync(context, reactorExe, configuration, versioning, cancellationToken))));
    }

    private async Task ProtectAsync(
        IModuleContext context,
        string reactorExe,
        string configuration,
        ResolveVersioningResult versioning,
        CancellationToken cancellationToken)
    {
        var addinProject = new File(Projects.HtStructural_Addin.FullName);

        var outputFolder = addinProject.Folder!.GetFolder("bin").GetFolder(configuration);
        outputFolder.Exists.ShouldBeTrue($"Cannot protect the assemblies. No compiler output was found in '{outputFolder.Path}'.");

        // The add-in publishes into publish\<AssemblyName>\, named after the main assembly (LSTool), which differs from the project name.
        var assemblies = protectOptions.Value.Assemblies
            .Select(name => outputFolder.GetFile(name))
            .ToArray();

        var publishFolder = outputFolder.GetFolder("publish").GetFolder(assemblies[0].NameWithoutExtension);
        publishFolder.Exists.ShouldBeTrue($"Cannot protect the assemblies. No publish output was found in '{publishFolder.Path}'.");

        foreach (var assembly in assemblies)
        {
            assembly.Exists.ShouldBeTrue($"Cannot protect the assemblies. '{assembly.Path}' was not found.");
        }

        var logFolder = context.Git().RootDirectory
            .CreateFolder("build-logs")
            .CreateFolder("reactor")
            .CreateFolder(versioning.Version)
            .CreateFolder(configuration);

        var logFile = logFolder.GetFile("reactor.log");
        if (logFile.Exists)
        {
            new FileInfo(logFile.Path).Delete();
        }

        var revitApiFiles = CopyRevitApi(configuration, outputFolder);
        try
        {
            await context.Shell.Command.ExecuteCommandLineTool(
                new GenericCommandLineToolOptions(reactorExe)
                {
                    Arguments =
                    [
                        "-file", assemblies[0].Path,
                        .. assemblies.Length > 1 ? new[] { "-files", string.Join(';', assemblies.Skip(1).Select(assembly => assembly.Path)) } : Array.Empty<string>(),
                        "-targetfile", Path.Combine(publishFolder.Path, "<AssemblyFileName>"),
                        .. protectOptions.Value.Switches.SelectMany(option => new[] { $"-{option.Key}", option.Value }),
                        "-logfile", logFile.Path,

                        // Unlicensed, Reactor exits with 101 instead of stamping the 14-day kill switch.
                        .. protectOptions.Value.AllowTrial ? Array.Empty<string>() : ["-licensed"],
                        "-q",
                        "-nodialog"
                    ]
                },
                new CommandExecutionOptions
                {
                    WorkingDirectory = outputFolder
                }, cancellationToken);
        }
        finally
        {
            foreach (var revitApiFile in revitApiFiles)
            {
                new FileInfo(revitApiFile.Path).Delete();
            }
        }

        CollectReactorArtifacts(publishFolder, logFolder, assemblies);
        await VerifyProtectedAsync(context, configuration, assemblies, publishFolder, logFile, cancellationToken);
    }

    /// <summary>
    ///     Copies the Revit API assemblies beside the compiler output so Reactor can resolve them.
    /// </summary>
    private File[] CopyRevitApi(string configuration, Folder outputFolder)
    {
        var year = RevitYear(configuration);
        var revitFolder = new Folder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Autodesk", $"Revit {year}"));

        var copied = new List<File>();
        foreach (var name in protectOptions.Value.RevitApiAssemblies)
        {
            // The Revit API assemblies sit in the Revit root; the Advance Steel assemblies sit under AddIns\SteelConnections\. Search
            // the whole Revit folder so both resolve, and fall back to the reference-only Nice3point package for a machine without Revit.
            var source = (revitFolder.Exists ? revitFolder.FindFile(file => file.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) : null)
                         ?? new File(ApiAssemblyInNuGetPath(name, year));
            source.Exists.ShouldBeTrue($"Cannot protect the assemblies. '{name}' was not found at '{source.Path}'.");

            var destination = outputFolder.GetFile(name);
            destination.Exists.ShouldBeFalse($"Cannot protect the assemblies. '{name}' is already in '{outputFolder.Path}': the build copies it there itself now, and deleting it after the Reactor run would break the output.");

            source.CopyTo(destination.Path);
            copied.Add(destination);
        }

        return copied.ToArray();
    }

    /// <summary>
    ///     Converts the trailing number of the configuration to a four-digit Revit version.
    /// </summary>
    /// <example>
    ///     Release.R26 → 2026 <br />
    ///     Release.R2026 → 2026
    /// </example>
    private static string RevitYear(string configuration)
    {
        var digits = configuration[(configuration.LastIndexOf('R') + 1)..];
        (digits.Length is 2 or 4 && digits.All(char.IsDigit)).ShouldBeTrue($"Cannot protect the assemblies. The Revit version of '{configuration}' cannot be resolved.");

        return digits.Length == 2 ? $"20{digits}" : digits;
    }

    /// <summary>
    ///     Gets the path of a Revit API assembly in the Nice3point package the compile took it from, for a machine without that Revit.
    /// </summary>
    private static string ApiAssemblyInNuGetPath(string name, string year)
    {
        var packages = Environment.GetEnvironmentVariable("NUGET_PACKAGES")
                       ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");
        var package = Path.Combine(packages, $"nice3point.revit.api.{Path.GetFileNameWithoutExtension(name).ToLowerInvariant()}");
        var version = Directory.Exists(package) ? Directory.GetDirectories(package, $"{year}.*").OrderBy(path => path).LastOrDefault() : null;
        version.ShouldNotBeNull($"Cannot protect the assemblies. Revit {year} is not installed, and no {year} package of '{name}' is in '{package}'.");

        var framework = Directory.GetDirectories(Path.Combine(version, "ref")).Single();
        return Path.Combine(framework, name);
    }

    /// <summary>
    ///     Takes what Reactor leaves beside a protected assembly out of the publish output.
    /// </summary>
    /// <remarks>
    ///     The <c>.nrmap</c> files turn an obfuscated stack trace back into names: kept in the log folder, never shipped. The PDB of a
    ///     protected assembly describes the clean code and no longer matches it.
    /// </remarks>
    private static void CollectReactorArtifacts(Folder publishFolder, Folder logFolder, File[] assemblies)
    {
        foreach (var mappingFile in publishFolder.GetFiles(file => file.Extension == ".nrmap").ToArray())
        {
            mappingFile.CopyTo(logFolder.GetFile(mappingFile.Name).Path);
            new FileInfo(mappingFile.Path).Delete();
        }

        foreach (var assembly in assemblies)
        {
            var symbolFile = publishFolder.GetFile($"{assembly.NameWithoutExtension}.pdb");
            if (symbolFile.Exists)
            {
                new FileInfo(symbolFile.Path).Delete();
            }
        }
    }

    /// <summary>
    ///     Checks that every listed assembly was protected.
    /// </summary>
    /// <remarks>
    ///     Reactor copies an assembly it could not protect to the target folder unchanged and still exits with 0, so the file being
    ///     there proves nothing. Size is no test either: renaming can shrink a library.
    /// </remarks>
    private static async Task VerifyProtectedAsync(
        IModuleContext context,
        string configuration,
        File[] assemblies,
        Folder publishFolder,
        File logFile,
        CancellationToken cancellationToken)
    {
        logFile.Exists.ShouldBeTrue($"Cannot verify the protection. Reactor wrote no log to '{logFile.Path}'.");
        var log = await logFile.ReadAsync(cancellationToken);

        foreach (var assembly in assemblies)
        {
            var protectedFile = publishFolder.GetFile(assembly.Name);
            protectedFile.Exists.ShouldBeTrue($"Cannot verify the protection. '{assembly.Name}' was not written to '{publishFolder.Path}'.");

            log.ShouldContain($"{assembly.NameWithoutExtension} - Successfully Protected!", customMessage: $"Reactor did not report '{assembly.Name}' of {configuration} as protected. See '{logFile.Path}'.");

            var compiledBytes = await System.IO.File.ReadAllBytesAsync(assembly.Path, cancellationToken);
            var protectedBytes = await System.IO.File.ReadAllBytesAsync(protectedFile.Path, cancellationToken);
            compiledBytes.AsSpan().SequenceEqual(protectedBytes).ShouldBeFalse($"'{assembly.Name}' of {configuration} is identical to the compiler output: Reactor copied it through unprotected.");

            context.Summary.KeyValue($"Protected {configuration}", assembly.Name, $"{compiledBytes.Length / 1024} KB -> {protectedBytes.Length / 1024} KB");
        }
    }

    /// <summary>
    ///     Locates the .NET Reactor console.
    /// </summary>
    private static string ResolveReactorExecutable()
    {
        var reactorRoot = Environment.GetEnvironmentVariable("DOTNET_REACTOR")
                          ?? Environment.GetEnvironmentVariable("DOTNETREACTORROOT");

        reactorRoot.ShouldNotBeNullOrWhiteSpace("Cannot protect the assemblies. Neither DOTNET_REACTOR nor DOTNETREACTORROOT is set. Point one at the .NET Reactor folder.");

        var reactorExe = Path.Combine(reactorRoot, "dotNET_Reactor.Console.exe");
        System.IO.File.Exists(reactorExe).ShouldBeTrue($"Cannot protect the assemblies. No Reactor console was found at '{reactorExe}'.");

        return reactorExe;
    }
}
