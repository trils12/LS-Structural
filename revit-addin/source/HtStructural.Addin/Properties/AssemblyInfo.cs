using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

[assembly: SupportedOSPlatform("Windows7.0")]
[assembly: TargetPlatform("Windows7.0")]
[assembly: AssemblyTitle("LSTool")]
[assembly: AssemblyProduct("HT-Structural")]
[assembly: AssemblyInformationalVersion("9.10")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyFileVersion("9.10")]
[assembly: Obfuscation(Feature = "rule regex: (-renaming) (types=.*Command(V[0-9]+)?$|.*Availability$|.*Updater$|.*Application$) (-typenames; -namespaces)")]
[assembly: Obfuscation(Feature = "rule: (-renaming) where (interface_impl) (namespace=Autodesk.Revit.DB; types=IUpdater) (-typenames; -namespaces)")]
[assembly: Obfuscation(Feature = "rule: (-renaming) where (public_interface_impl) (namespace=Autodesk.Revit.DB; types=IUpdater) (-typenames; -namespaces)")]
[assembly: Obfuscation(Feature = "rule: (-renaming) where (interface_impl) (namespace=Autodesk.Revit.UI; types=IExternalCommand,IExternalCommandAvailability,IExternalApplication) (-typenames; -namespaces)")]
[assembly: Obfuscation(Feature = "rule: (-renaming) where (public_interface_impl) (namespace=Autodesk.Revit.UI; types=IExternalCommand,IExternalCommandAvailability,IExternalApplication) (-typenames; -namespaces)")]
[assembly: AssemblyCompany("HT-Structural")]
[assembly: AssemblyVersion("1.0.0.0")]
