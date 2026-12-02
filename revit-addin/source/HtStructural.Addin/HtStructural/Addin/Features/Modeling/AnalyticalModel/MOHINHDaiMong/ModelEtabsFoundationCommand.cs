using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.MOHINHDaiMong;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class ModelEtabsFoundationCommand : IExternalCommand
{
	private static object aEQSQl6QZ2ofm9i0BmYC;

	public static string CommandClassName => MethodBase.GetCurrentMethod()?.DeclaringType?.FullName;

	public static string Title => "Mô hình Đài Cọc ETABS";

	public static string Tooltip => "Công cụ hỗ trợ định vị và mô hình Đài Móng, Cọc vào phần mềm ETABS thông qua API.";

	public static string IconPath => "pack://application:,,,/LSTool;component/Resources/Icons/foundation_etabs.ico";

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			ModelEtabsFoundationWindow modelEtabsFoundationWindow2 = new ModelEtabsFoundationWindow(new ModelEtabsFoundationViewModel(externalCommandData_0.Application.ActiveUIDocument));
			new WindowInteropHelper(modelEtabsFoundationWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			modelEtabsFoundationWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool fV8mJS6QPeBFJJ1QtTIq()
	{
		return aEQSQl6QZ2ofm9i0BmYC == null;
	}
}
