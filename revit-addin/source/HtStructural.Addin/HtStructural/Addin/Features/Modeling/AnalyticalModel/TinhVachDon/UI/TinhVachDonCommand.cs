using System.Windows;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Text = "Tính Vách Đơn", Tooltip = "Tính toán thiết kế vách đơn theo TCVN 5574:2018 (Từ nội lực ETABS)")]
public class TinhVachDonCommand : IExternalCommand
{
	private static TinhVachDonWindow? Hxxjpre3D5N;

	private static object lIquIb67O1UvPHMFhq4i;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (Hxxjpre3D5N == null || !Hxxjpre3D5N.IsLoaded)
		{
			Hxxjpre3D5N = new TinhVachDonWindow(new TinhVachDonViewModel(externalCommandData_0.Application));
			Hxxjpre3D5N.Show();
		}
		else
		{
			if (Hxxjpre3D5N.WindowState == WindowState.Minimized)
			{
				Hxxjpre3D5N.WindowState = WindowState.Normal;
			}
			Hxxjpre3D5N.Activate();
		}
		return Result.Succeeded;
	}

	internal static bool fR4mSI67qh4WZyKsgse6()
	{
		return lIquIb67O1UvPHMFhq4i == null;
	}
}
