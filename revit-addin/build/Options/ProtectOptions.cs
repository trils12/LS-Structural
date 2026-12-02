using System.ComponentModel.DataAnnotations;
using JetBrains.Annotations;

namespace Build.Options;

/// <summary>
///     Represents the options of the .NET Reactor protection.
/// </summary>
[PublicAPI]
public sealed record ProtectOptions
{
    /// <summary>
    ///     The name of the configuration section that contains the options.
    /// </summary>
    public const string ConfigurationSectionName = "Protect";

    /// <summary>
    ///     Gets the file names of the assemblies Reactor protects, main assembly first, resolved against <c>bin\Release.R##\</c> of the add-in project.
    /// </summary>
    /// <remarks>
    ///     Only <c>LSTool.dll</c> is protected: it is the single assembly the solution compiles from the recovered source, and the only
    ///     one holding the add-in's own code. Left in the clear on purpose: <c>HtStructural.Acad.dll</c> is a prebuilt companion copied in
    ///     from the installed runtime assets, not built here, and would need the AutoCAD managed API to be resolved for a Reactor run of its
    ///     own; everything else shipped (<c>Newtonsoft.Json</c>, <c>PdfSharp.*</c>, <c>Microsoft.Data.Sqlite</c>, <c>SQLitePCLRaw.*</c>,
    ///     <c>Microsoft.Web.WebView2.*</c>, <c>HandyControl</c>, <c>Microsoft.Extensions.*</c>, <c>System.*</c>) is a public third-party
    ///     library with nothing of ours to hide.
    /// </remarks>
    [Required]
    [MinLength(1)]
    public string[] Assemblies { get; init; } = null!;

    /// <summary>
    ///     Gets the Revit API assemblies copied beside the compiler output for a Reactor run and deleted afterwards.
    /// </summary>
    /// <remarks>
    ///     Reactor resolves references from the folder of the main assembly and its console has no search path option, while the
    ///     <c>Nice3point.Revit.Api.*</c> packages are reference-only and copy nothing into <c>bin</c>, and the Advance Steel references
    ///     are compile-only (<c>Private=false</c>, Revit loads them at runtime). The copy step searches the installed <c>Revit &lt;year&gt;</c>
    ///     folder recursively, so the Advance Steel assemblies under <c>AddIns\SteelConnections\</c> resolve as well. One entry per
    ///     assembly <c>LSTool.dll</c> references but does not carry into its own output folder.
    /// </remarks>
    [Required]
    [MinLength(1)]
    public string[] RevitApiAssemblies { get; init; } = null!;

    /// <summary>
    ///     Gets the Reactor console switches, name without the dash to value.
    /// </summary>
    /// <remarks>
    ///     Everything is on except two, the set validated on the sibling Sonny.Revit add-in, which shares the shape that matters here (a
    ///     WPF Revit add-in with <c>pack://</c> ribbon icons, XAML resources and reflectively loaded companions):
    ///     <list type="bullet">
    ///         <item>
    ///             <c>resourceencryption</c> stays <c>0</c>. With it on, NecroBit and anti-tampering break WPF resource lookup
    ///             (<c>pack://</c> icons, XAML) and the manifest resources the add-in reads through <c>GetManifestResourceStream</c>.
    ///             The resources are UI strings and icons, nothing to hide.
    ///         </item>
    ///         <item>
    ///             <c>obfuscate_public_types</c> stays <c>0</c>. Revit finds the ribbon commands and the <c>IExternalApplication</c> entry
    ///             point by name, and the add-in loads companion types reflectively by name.
    ///         </item>
    ///     </list>
    ///     Because renaming still touches non-public types and members, the protected build must be smoke-tested in Revit before release:
    ///     recovered code may load an internal type by name somewhere Reactor renamed it.
    /// </remarks>
    [Required]
    [MinLength(1)]
    public Dictionary<string, string> Switches { get; init; } = null!;

    /// <summary>
    ///     Gets a value indicating whether an unlicensed Reactor may protect the assemblies. Set by the <c>allow-trial</c> argument only.
    /// </summary>
    /// <remarks>
    ///     A demo Reactor protects normally and stamps the output to stop working 14 days after the protection, so every installed
    ///     add-in dies at once two weeks after the release was built. For a smoke test in Revit, never for a release.
    /// </remarks>
    public bool AllowTrial { get; init; }
}
