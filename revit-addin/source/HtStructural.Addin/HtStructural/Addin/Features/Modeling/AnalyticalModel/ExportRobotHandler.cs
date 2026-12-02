using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportRobot;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ExportRobotHandler : IExternalEventHandler
{
	private readonly ExportRobotViewModel lmxmWiK0BZC;

	[CompilerGenerated]
	private ExportRobotRequestId FhmmWel4lCJ;

	internal static object vOFL6K6GinDCsQe9JYvF;

	public ExportRobotRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return FhmmWel4lCJ;
		}
		[CompilerGenerated]
		set
		{
			FhmmWel4lCJ = value;
		}
	}

	public ExportRobotHandler(ExportRobotViewModel exportRobotViewModel_1)
	{
		lmxmWiK0BZC = exportRobotViewModel_1 ?? throw new ArgumentNullException("vm");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				switch (Request)
				{
				case ExportRobotRequestId.AddSelectionToRobot:
					lmxmWiK0BZC.P0LmWrJuBGJ(activeUIDocument);
					break;
				case ExportRobotRequestId.Export:
					lmxmWiK0BZC.k86mWDw91Ov(activeUIDocument);
					break;
				case ExportRobotRequestId.PickElements:
					lmxmWiK0BZC.Y6vmWBsjuHB(activeUIDocument);
					break;
				case ExportRobotRequestId.PickOrigin:
					lmxmWiK0BZC.FIFmW0sf6oF(activeUIDocument);
					break;
				case ExportRobotRequestId.CollectData:
					lmxmWiK0BZC.f8CmWj5iu1Z(activeUIDocument);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			lmxmWiK0BZC.Rt0mW9EhSYT("Lỗi: " + ex.Message, StatusType.Error);
		}
		finally
		{
			Request = ExportRobotRequestId.None;
		}
	}

	public string GetName()
	{
		return "ExportRobotHandler";
	}

	internal static bool rEVwRp6GeG42t4UP6SwG()
	{
		return vOFL6K6GinDCsQe9JYvF == null;
	}
}
