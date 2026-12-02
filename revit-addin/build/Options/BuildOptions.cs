using System.ComponentModel.DataAnnotations;
using JetBrains.Annotations;

namespace Build.Options;

/// <summary>
///     Represents the options of the build pipeline.
/// </summary>
[PublicAPI]
public sealed record BuildOptions
{
    /// <summary>
    ///     The name of the configuration section that contains the options.
    /// </summary>
    public const string ConfigurationSectionName = "Build";

    /// <summary>
    ///     Gets the version the add-in is compiled and published under.
    /// </summary>
    /// <remarks>If the value is empty, GitVersion calculates the version from the Git history.</remarks>
    /// <example>
    ///     1.0.0-alpha.1.250101 <br />
    ///     1.0.0-beta.2.250101 <br />
    ///     1.0.0
    /// </example>
    public string? Version { get; init; }

    /// <summary>
    ///     Gets the path to the output directory of the build artifacts.
    /// </summary>
    /// <value>A path relative to the repository root.</value>
    [Required]
    public string OutputDirectory { get; init; } = null!;

    /// <summary>
    ///     Gets the configuration family the add-in is compiled and packed in.
    /// </summary>
    /// <remarks>
    ///     <c>Release</c> selects the <c>Release.R*</c> configurations. <c>Debug</c> selects <c>Debug.R*</c>, which bypass licensing,
    ///     and appends <c>-Debug</c> to the installer file names.
    /// </remarks>
    /// <example>
    ///     Release <br />
    ///     Debug
    /// </example>
    [Required]
    public string Configuration { get; init; } = "Release";

    /// <summary>
    ///     Gets a value indicating whether the selected configuration is not the release configuration.
    /// </summary>
    public bool IsDebug => !Configuration.Equals("Release", StringComparison.OrdinalIgnoreCase);
}
