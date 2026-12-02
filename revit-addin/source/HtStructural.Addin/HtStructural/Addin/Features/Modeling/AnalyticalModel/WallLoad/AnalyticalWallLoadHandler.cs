using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public class AnalyticalWallLoadHandler : IExternalEventHandler
{
	private AnalyticalWallLoadViewModel RfU9RyCmwAx;

	[CompilerGenerated]
	private AnalyticalWallLoadRequestId JBP9RSeUrPv;

	internal static object euY1g8QY17t5QvCjrQYp;

	public AnalyticalWallLoadRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return JBP9RSeUrPv;
		}
		[CompilerGenerated]
		set
		{
			JBP9RSeUrPv = value;
		}
	}

	public void onx9RIbeUWw(AnalyticalWallLoadViewModel analyticalWallLoadViewModel_1)
	{
		RfU9RyCmwAx = analyticalWallLoadViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (RfU9RyCmwAx != null)
			{
				switch (Request)
				{
				case AnalyticalWallLoadRequestId.DeleteLoads:
					RfU9RyCmwAx.PuI9Jw4iFOR(uiapplication_0.ActiveUIDocument);
					break;
				case AnalyticalWallLoadRequestId.CreateNoneAndRemap:
					RfU9RyCmwAx.TeN9JhseS6Z(uiapplication_0.ActiveUIDocument);
					break;
				case AnalyticalWallLoadRequestId.ScanWallsFromCad:
					RfU9RyCmwAx.whu9JvWxDyK(uiapplication_0.ActiveUIDocument);
					break;
				case AnalyticalWallLoadRequestId.Bake2D:
					RfU9RyCmwAx.dgu9Jr0vx0B(uiapplication_0.ActiveUIDocument);
					break;
				case AnalyticalWallLoadRequestId.ApplyLoads:
					RfU9RyCmwAx.Ewb9JjR00Hm(uiapplication_0.ActiveUIDocument);
					break;
				case AnalyticalWallLoadRequestId.PickObjects:
					RfU9RyCmwAx.vVr9JN7SM39(uiapplication_0.ActiveUIDocument);
					break;
				case AnalyticalWallLoadRequestId.ScanWallsFromLink:
					RfU9RyCmwAx.QqE9JBRaxmB(uiapplication_0.ActiveUIDocument);
					break;
				case AnalyticalWallLoadRequestId.ReadFrom2D:
					RfU9RyCmwAx.SWh9JXw27vg(uiapplication_0.ActiveUIDocument);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi Wall Load Handler", ex.Message);
		}
		finally
		{
			Request = AnalyticalWallLoadRequestId.None;
		}
	}

	public string GetName()
	{
		return "Analytical Wall Load Handler";
	}

	internal static bool mJxBDlQY7ykA2NeyebX5()
	{
		return euY1g8QY17t5QvCjrQYp == null;
	}
}
