using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExternalService;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public sealed class IfcExporterAdapter
{
	private readonly Assembly M8BL0Hq2SNB;

	private readonly string XpZL0UcrJ0W;

	[CompilerGenerated]
	private readonly bool sX5L0LehwxL;

	private static object cJmhNSw8yH9UCStUQXZN;

	public string Description => M8BL0Hq2SNB.FullName + " | " + XpZL0UcrJ0W;

	public bool SupportsNativeMirror
	{
		[CompilerGenerated]
		get
		{
			return sX5L0LehwxL;
		}
	}

	public IfcExporterAdapter(Document document_0)
	{
		string versionNumber = document_0.Application.VersionNumber;
		if (!int.TryParse(versionNumber, out var result) || result < 2024 || result > 2027)
		{
			throw new NotSupportedException("Hiện hỗ trợ xuất IFC bằng Revit 2024 - 2027. Phiên bản hiện tại (" + versionNumber + ") cần adapter kiểm chứng riêng.");
		}
		Assembly assembly = null;
		string text = "";
		Guid defaultServerId;
		Guid guid;
		IExternalServer externalServer;
		string[] array;
		object obj;
		if (ExternalServiceRegistry.GetService(ExternalServices.BuiltInExternalServices.IFCExporterService) is SingleServerService singleServerService)
		{
			Guid activeServerId = singleServerService.GetActiveServerId(document_0);
			Guid activeServerId2 = singleServerService.GetActiveServerId();
			defaultServerId = singleServerService.GetDefaultServerId();
			guid = activeServerId;
			if (guid == Guid.Empty)
			{
				guid = singleServerService.GetActiveServerId();
			}
			if (guid == Guid.Empty)
			{
				guid = defaultServerId;
			}
			externalServer = ((!(guid == Guid.Empty)) ? singleServerService.GetServer(guid) : null);
			array = new string[8]
			{
				"DocumentServer=",
				activeServerId.ToString(),
				"; ApplicationServer=",
				activeServerId2.ToString(),
				"; DefaultServer=",
				defaultServerId.ToString(),
				"; ServerType=",
				null
			};
			if (externalServer != null)
			{
				obj = externalServer.GetType().FullName;
				if (obj != null)
				{
					goto IL_00cf;
				}
			}
			else
			{
				obj = null;
			}
			obj = "native/default";
			goto IL_00cf;
		}
		goto IL_027c;
		IL_027c:
		if (assembly == null || assembly.GetName().Name != "Revit.IFC.Export" || assembly.GetName().Version.Major != result - 2000)
		{
			throw new NotSupportedException($"Không xác nhận được IFC Exporter tương thích Revit {result}. " + text);
		}
		M8BL0Hq2SNB = assembly;
		XpZL0UcrJ0W = text;
		if (M8BL0Hq2SNB.GetType("Revit.IFC.Export.Utility.ExportOptionsCache")?.GetProperty("FederatedLinkInfo") == null)
		{
			throw new NotSupportedException($"Exporter hiện tại không có hỗ trợ FederatedLinkInfo. Hãy cập nhật IFC for Revit {result}.");
		}
		Type type = M8BL0Hq2SNB.GetType("Revit.IFC.Export.Utility.FederatedLinkManager");
		sX5L0LehwxL = result >= 2027 && type?.GetProperty("IsMirrored") != null && type.GetProperty("BaseLinkTransform") != null && type.GetMethod("Update", new Type[2]
		{
			typeof(ElementId),
			typeof(Transform)
		}) != null;
		return;
		IL_00cf:
		array[7] = (string)obj;
		text = string.Concat(array);
		if (externalServer != null)
		{
			assembly = externalServer.GetType().Assembly;
		}
		Guid guid2 = new Guid("BBE27F6B-E887-4F68-9152-1E664DAD29C3");
		if ((assembly == null || assembly.GetName().Name != "Revit.IFC.Export") && (guid == Guid.Empty || guid == defaultServerId || guid == guid2))
		{
			string text2 = Path.Combine(Path.GetDirectoryName(typeof(Document).Assembly.Location), "Revit.IFC.Export.dll");
			if (!File.Exists(text2))
			{
				throw new FileNotFoundException("Thiếu IFC Exporter đi kèm Revit: " + text2);
			}
			AssemblyName assemblyName = AssemblyName.GetAssemblyName(text2);
			if (assemblyName.Name != "Revit.IFC.Export" || assemblyName.Version.Major != result - 2000)
			{
				throw new NotSupportedException("IFC Exporter trong thư mục Revit không đúng phiên bản: " + assemblyName.FullName);
			}
			assembly = Assembly.LoadFrom(text2);
			if (!string.Equals(Path.GetFullPath(assembly.Location), Path.GetFullPath(text2), StringComparison.OrdinalIgnoreCase))
			{
				throw new NotSupportedException("Có IFC Exporter khác đã nạp trùng tên: " + assembly.Location);
			}
			text = text + "; BuiltInLibrary=" + text2;
		}
		goto IL_027c;
	}

	public IFCExportOptions LE3L0VuaVFn(IfcExportRequest ifcExportRequest_0, IList<RevitLinkInstance> ilist_0, IfcExportResult ifcExportResult_0)
	{
		IFCExportOptions iFCExportOptions = new IFCExportOptions();
		try
		{
			if (!(ifcExportRequest_0.Schema != "IFC2x3CV2") || !(ifcExportRequest_0.Schema != "IFC4") || !(ifcExportRequest_0.Schema != "IFC4RV"))
			{
				if (!(ifcExportRequest_0.CoordinateBase != "Shared") || !(ifcExportRequest_0.CoordinateBase != "Site") || !(ifcExportRequest_0.CoordinateBase != "Project") || !(ifcExportRequest_0.CoordinateBase != "Internal"))
				{
					if (!(ifcExportRequest_0.LinkMode != "ExportSameProject") || !(ifcExportRequest_0.LinkMode != "ExportSameSite"))
					{
						iFCExportOptions.FileVersion = (IFCVersion)Enum.Parse(typeof(IFCVersion), ifcExportRequest_0.Schema);
						if (!ifcExportRequest_0.VisibleElementsOfCurrentView || ifcExportRequest_0.ActiveViewId <= 0L)
						{
							iFCExportOptions.FilterViewId = ElementId.InvalidElementId;
							iFCExportOptions.AddOption("VisibleElementsOfCurrentView", "false");
							iFCExportOptions.AddOption("UseActiveViewGeometry", "false");
						}
						else
						{
							iFCExportOptions.FilterViewId = ElementIdCompat.pgWnAK5KghJ(ifcExportRequest_0.ActiveViewId);
							iFCExportOptions.AddOption("VisibleElementsOfCurrentView", "true");
							iFCExportOptions.AddOption("UseActiveViewGeometry", "true");
							iFCExportOptions.AddOption("ActiveViewId", ifcExportRequest_0.ActiveViewId.ToString(CultureInfo.InvariantCulture));
						}
						iFCExportOptions.ExportBaseQuantities = ifcExportRequest_0.ExportBaseQuantities;
						iFCExportOptions.SpaceBoundaryLevel = 0;
						iFCExportOptions.AddOption("IFCFileType", "Ifc");
						iFCExportOptions.AddOption("SitePlacement", ifcExportRequest_0.CoordinateBase);
						iFCExportOptions.AddOption("StoreIFCGUID", "false");
						iFCExportOptions.AddOption("ExportIFCCommonPropertySets", (!ifcExportRequest_0.ExportIFCCommonPropertySets) ? "false" : "true");
						iFCExportOptions.AddOption("ExportInternalRevitPropertySets", "false");
						string a = ((!string.IsNullOrWhiteSpace(ifcExportRequest_0.LevelOfDetail)) ? ifcExportRequest_0.LevelOfDetail : "Low");
						string value = "0.5";
						if (!string.Equals(a, "ExtraLow", StringComparison.OrdinalIgnoreCase))
						{
							if (!string.Equals(a, "Low", StringComparison.OrdinalIgnoreCase))
							{
								if (!string.Equals(a, "Medium", StringComparison.OrdinalIgnoreCase))
								{
									if (string.Equals(a, "High", StringComparison.OrdinalIgnoreCase))
									{
										value = "1.0";
									}
								}
								else
								{
									value = "0.75";
								}
							}
							else
							{
								value = "0.5";
							}
						}
						else
						{
							value = "0.25";
						}
						iFCExportOptions.AddOption("TessellationLevelOfDetail", value);
						if (string.Equals(a, "ExtraLow", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Low", StringComparison.OrdinalIgnoreCase))
						{
							iFCExportOptions.AddOption("UseCoarseTessellation", "true");
						}
						iFCExportOptions.AddOption("ExportingLinks", (ilist_0.Count != 0) ? ifcExportRequest_0.LinkMode : "DontExport");
						iFCExportOptions.AddOption("GeoRefCRSName", ifcExportRequest_0.CrsName ?? "");
						iFCExportOptions.AddOption("GeoRefEPSGCode", ifcExportRequest_0.EpsgCode ?? "");
						if (!string.IsNullOrWhiteSpace(ifcExportRequest_0.CrsName) || !string.IsNullOrWhiteSpace(ifcExportRequest_0.EpsgCode))
						{
							iFCExportOptions.AddOption("GeoRefMapUnit", "Metre");
						}
						MethodInfo methodInfo = M8BL0Hq2SNB.GetType("Revit.IFC.Export.Utility.GUIDUtil")?.GetMethod("GetSimpleElementIFCGUID", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(Element) }, null);
						if (ilist_0.Count <= 0 || !(methodInfo == null))
						{
							StringBuilder stringBuilder = new StringBuilder();
							HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
							foreach (RevitLinkInstance item in ilist_0)
							{
								string text = methodInfo.Invoke(null, new object[1] { item }) as string;
								if (string.IsNullOrWhiteSpace(text) || text.Contains(",") || text.Contains(";"))
								{
									throw new InvalidOperationException("Không tạo được GUID hợp lệ cho link " + item.Name);
								}
								while (!hashSet.Add(text))
								{
									text += "-";
								}
								long key = item.Id.bqynAg4Pog4();
								ifcExportResult_0.LinkGuids.Add(key, text);
								stringBuilder.Append(key.ToString(CultureInfo.InvariantCulture)).Append(',').Append(text)
									.Append(';');
							}
							iFCExportOptions.AddOption("FederatedLinkInfo", stringBuilder.ToString());
							return iFCExportOptions;
						}
						throw new NotSupportedException("Exporter thiếu phương thức tạo GUID cho linked instance.");
					}
					throw new ArgumentException("Chế độ xuất link không được hỗ trợ.");
				}
				throw new ArgumentException("Coordinate Base không hợp lệ.");
			}
			throw new ArgumentException("IFC schema không được hỗ trợ.");
		}
		catch
		{
			iFCExportOptions.Dispose();
			throw;
		}
	}

	public IFCExportOptions i4QL0n2P5wj(IfcExportRequest ifcExportRequest_0)
	{
		return LE3L0VuaVFn(ifcExportRequest_0, new List<RevitLinkInstance>(), null);
	}

	public IFCExportOptions UTML0sI5nfR(IfcExportRequest ifcExportRequest_0)
	{
		IFCExportOptions iFCExportOptions = new IFCExportOptions();
		try
		{
			iFCExportOptions.FileVersion = (IFCVersion)Enum.Parse(typeof(IFCVersion), ifcExportRequest_0.Schema);
			iFCExportOptions.FilterViewId = ElementId.InvalidElementId;
			iFCExportOptions.AddOption("VisibleElementsOfCurrentView", "false");
			iFCExportOptions.AddOption("UseActiveViewGeometry", "false");
			iFCExportOptions.ExportBaseQuantities = ifcExportRequest_0.ExportBaseQuantities;
			iFCExportOptions.SpaceBoundaryLevel = 0;
			iFCExportOptions.AddOption("IFCFileType", "Ifc");
			iFCExportOptions.AddOption("SitePlacement", "Internal");
			iFCExportOptions.AddOption("StoreIFCGUID", "false");
			iFCExportOptions.AddOption("ExportIFCCommonPropertySets", (!ifcExportRequest_0.ExportIFCCommonPropertySets) ? "false" : "true");
			iFCExportOptions.AddOption("ExportInternalRevitPropertySets", "false");
			string a = (string.IsNullOrWhiteSpace(ifcExportRequest_0.LevelOfDetail) ? "Low" : ifcExportRequest_0.LevelOfDetail);
			string value = "0.5";
			if (string.Equals(a, "ExtraLow", StringComparison.OrdinalIgnoreCase))
			{
				value = "0.25";
			}
			else if (!string.Equals(a, "Low", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.Equals(a, "Medium", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(a, "High", StringComparison.OrdinalIgnoreCase))
					{
						value = "1.0";
					}
				}
				else
				{
					value = "0.75";
				}
			}
			else
			{
				value = "0.5";
			}
			iFCExportOptions.AddOption("TessellationLevelOfDetail", value);
			if (string.Equals(a, "ExtraLow", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Low", StringComparison.OrdinalIgnoreCase))
			{
				iFCExportOptions.AddOption("UseCoarseTessellation", "true");
			}
			iFCExportOptions.AddOption("ExportingLinks", "DontExport");
			return iFCExportOptions;
		}
		catch
		{
			iFCExportOptions.Dispose();
			throw;
		}
	}

	internal static bool ef6MnCw8SuvFCy4nbYQQ()
	{
		return cJmhNSw8yH9UCStUQXZN == null;
	}
}
