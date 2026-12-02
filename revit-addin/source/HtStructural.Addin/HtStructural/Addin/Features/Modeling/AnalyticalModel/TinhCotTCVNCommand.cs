using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class TinhCotTCVNCommand : IExternalCommand
{
	private static TinhCotTCVNWindow MI6mZhpZ5jQ;

	private static Document mKUmZwHMGm2;

	private static object HZpigv6bUUk5hJ3AFgrt;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (LicenseGuard.tOJnY6IkaNh())
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument == null || activeUIDocument.Document == null)
				{
					string_0 = "Khong tim thay tai lieu Revit dang mo.";
					return Result.Cancelled;
				}
				Document document = activeUIDocument.Document;
				bool flag = mKUmZwHMGm2 != null && mKUmZwHMGm2.IsValidObject && mKUmZwHMGm2.Equals(document);
				if (MI6mZhpZ5jQ != null && MI6mZhpZ5jQ.IsLoaded)
				{
					if (flag)
					{
						if (MI6mZhpZ5jQ.WindowState == WindowState.Minimized)
						{
							MI6mZhpZ5jQ.WindowState = WindowState.Normal;
						}
						if (!MI6mZhpZ5jQ.IsVisible)
						{
							MI6mZhpZ5jQ.Show();
						}
						MI6mZhpZ5jQ.Activate();
						return Result.Succeeded;
					}
					MI6mZhpZ5jQ.Close();
					MI6mZhpZ5jQ = null;
					mKUmZwHMGm2 = null;
				}
				mKUmZwHMGm2 = document;
				MI6mZhpZ5jQ = new TinhCotTCVNWindow(new TinhCotTCVNViewModel(document));
				MI6mZhpZ5jQ.Closed += (object? sender, EventArgs e) =>
				{
					MI6mZhpZ5jQ = null;
					mKUmZwHMGm2 = null;
				};
				new WindowInteropHelper(MI6mZhpZ5jQ).Owner = Process.GetCurrentProcess().MainWindowHandle;
				MI6mZhpZ5jQ.Show();
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool T77r9h6bLGlTPyqD0Bln()
	{
		return HZpigv6bUUk5hJ3AFgrt == null;
	}
}
