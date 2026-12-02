using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Selection.SelectElement2D;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "SelectElement2D", Text = "Select Element 2D", Tooltip = "Quet va chon cac doi tuong 2D theo bo loc da chon.", Panel = "Select", Order = 5)]
[Transaction(TransactionMode.Manual)]
public class SelectElement2DCommand : IExternalCommand
{
	private static object ms5RnRwRSTuluh97IOu9;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				string_0 = "Khong co tai lieu dang mo.";
				return Result.Cancelled;
			}
			bool bool_ = XhUUJ3t2Xxp(externalCommandData_0.Application);
			Type multiRebarAnnotationType = SGPUJZ5MB9J();
			SelectElement2DWindow selectElement2DWindow2 = new SelectElement2DWindow(activeUIDocument, bool_, multiRebarAnnotationType)
			{
				WindowStartupLocation = WindowStartupLocation.CenterScreen
			};
			nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
			if (mainWindowHandle != IntPtr.Zero)
			{
				new WindowInteropHelper(selectElement2DWindow2).Owner = mainWindowHandle;
			}
			selectElement2DWindow2.ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	private static bool XhUUJ3t2Xxp(UIApplication uiapplication_0)
	{
		if (int.TryParse(uiapplication_0?.Application?.VersionNumber, out var result))
		{
			return result >= 2017;
		}
		return false;
	}

	private static Type? SGPUJZ5MB9J()
	{
		try
		{
			Type type = typeof(Element).Assembly.GetType("Autodesk.Revit.DB.Structure.MultiRebarAnnotation");
			if (type != null)
			{
				return type;
			}
			type = Type.GetType("Autodesk.Revit.DB.Structure.MultiRebarAnnotation, RevitAPI");
			if (!(type != null))
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly in assemblies)
				{
					if (assembly.FullName != null && assembly.FullName.StartsWith("RevitAPI", StringComparison.OrdinalIgnoreCase))
					{
						type = assembly.GetType("Autodesk.Revit.DB.Structure.MultiRebarAnnotation");
						if (type != null)
						{
							return type;
						}
					}
				}
				return null;
			}
			return type;
		}
		catch (Exception)
		{
			return null;
		}
	}

	internal static bool BvB7iuwRWGietRXbNwDc()
	{
		return ms5RnRwRSTuluh97IOu9 == null;
	}
}
