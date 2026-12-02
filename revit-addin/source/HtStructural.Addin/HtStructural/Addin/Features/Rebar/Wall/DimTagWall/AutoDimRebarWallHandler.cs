using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Wall.DimTagWall;

public class AutoDimRebarWallHandler : IExternalEventHandler
{
	private readonly AutoDimRebarWallViewModel wsmCWCUSQXa;

	[CompilerGenerated]
	private WallRequestId XtuCWi9Rxtn;

	internal static object x2EKY0wFB3sixmHDAuNt;

	public WallRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return XtuCWi9Rxtn;
		}
		[CompilerGenerated]
		set
		{
			XtuCWi9Rxtn = value;
		}
	}

	public AutoDimRebarWallHandler(AutoDimRebarWallViewModel autoDimRebarWallViewModel_1)
	{
		wsmCWCUSQXa = autoDimRebarWallViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			switch (Request)
			{
			case WallRequestId.ExecuteAll:
				wsmCWCUSQXa.B68CWhG1fAu(uiapplication_0.ActiveUIDocument);
				break;
			case WallRequestId.ExecuteMcd:
				wsmCWCUSQXa.dM5CWQm0f97(uiapplication_0.ActiveUIDocument);
				break;
			case WallRequestId.ExecuteMcn:
				wsmCWCUSQXa.vXJCWwKWV4X(uiapplication_0.ActiveUIDocument);
				break;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi thuc thi", ex.Message);
		}
		finally
		{
			Request = WallRequestId.None;
		}
	}

	public string GetName()
	{
		return "AutoDimRebarWallHandler";
	}

	internal static bool A0RCOYwFG4eAS2DWulpQ()
	{
		return x2EKY0wFB3sixmHDAuNt == null;
	}
}
