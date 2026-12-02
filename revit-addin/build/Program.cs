using Build.Modules;
using Build.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModularPipelines;
using ModularPipelines.Extensions;

var builder = Pipeline.CreateBuilder();

builder.Configuration.AddJsonFile("appsettings.json");
builder.Configuration.AddUserSecrets<Program>();
builder.Configuration.AddEnvironmentVariables();

builder.Services.AddOptions<BuildOptions>().Bind(builder.Configuration.GetSection(BuildOptions.ConfigurationSectionName)).ValidateDataAnnotations();
builder.Services.AddOptions<InstallerOptions>().Bind(builder.Configuration.GetSection(InstallerOptions.ConfigurationSectionName)).ValidateDataAnnotations();
builder.Services.AddOptions<ProtectOptions>().Bind(builder.Configuration.GetSection(ProtectOptions.ConfigurationSectionName)).ValidateDataAnnotations();

if (args.Length == 0)
{
    builder.Services.AddModule<CompileProjectModule>();
}

// CreateInstallerModule depends on it optionally: `pack protect` is the release, `pack` alone ships unprotected assemblies.
if (args.Contains("protect"))
{
    builder.Services.AddModule<ProtectAssembliesModule>();
}

// An argument, not a setting: a trial build cannot become the state the repository is left in.
if (args.Contains("allow-trial"))
{
    builder.Configuration[$"{ProtectOptions.ConfigurationSectionName}:{nameof(ProtectOptions.AllowTrial)}"] = "true";
}

if (args.Contains("pack"))
{
    builder.Services.AddModule<CleanProjectModule>();
    builder.Services.AddModule<CreateInstallerModule>();
}

await builder.Build().RunAsync();
