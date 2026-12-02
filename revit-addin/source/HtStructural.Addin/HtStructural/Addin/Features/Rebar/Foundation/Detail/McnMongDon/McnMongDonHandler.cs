using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public class McnMongDonHandler : IExternalEventHandler
{
	private readonly McnMongDonViewModel z64icwHkiBe;

	[CompilerGenerated]
	private McnMongDonRequestId oJ0icQtW4FV;

	internal static object YIvA9KQV2fhnj81NXnA1;

	public McnMongDonRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return oJ0icQtW4FV;
		}
		[CompilerGenerated]
		set
		{
			oJ0icQtW4FV = value;
		}
	}

	public McnMongDonHandler(McnMongDonViewModel mcnMongDonViewModel_1)
	{
		z64icwHkiBe = mcnMongDonViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			switch (Request)
			{
			case McnMongDonRequestId.ExportScheduleDrafting:
				z64icwHkiBe.jf7i3nvso9h(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongDonRequestId.ExportDraftingView:
				z64icwHkiBe.u8PiTXB2KFY(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongDonRequestId.ScanView:
				z64icwHkiBe.GcmiTk0WLUY(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongDonRequestId.Generate3DRebar:
				z64icwHkiBe.BVsiTrMutCe(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongDonRequestId.UpdateDrawingsAndSchedule:
				z64icwHkiBe.oB3i3eYJg7H(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongDonRequestId.Execute:
				z64icwHkiBe.SfQiT4v5Ynw(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongDonRequestId.PickFootingsOnPlan:
				z64icwHkiBe.TIdiT6Y8kja(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongDonRequestId.ExportAllDraftingSheets:
				z64icwHkiBe.Qsai3CLAbtW(uiapplication_0.ActiveUIDocument, bool_5: true);
				break;
			case McnMongDonRequestId.CreateRevitViewsAndSheet:
				z64icwHkiBe.V8Gi3iYsr7G(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongDonRequestId.ExportDraftingSheet:
				z64icwHkiBe.Qsai3CLAbtW(uiapplication_0.ActiveUIDocument, bool_5: false);
				break;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Structural", ex.Message);
		}
		finally
		{
			Request = McnMongDonRequestId.None;
		}
	}

	public string GetName()
	{
		return "McnMongDonHandler";
	}

	internal static bool im6lfsQVfG1yKsqthH2b()
	{
		return YIvA9KQV2fhnj81NXnA1 == null;
	}
}
