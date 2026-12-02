using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

internal class AutoDimMongBangHandler : IExternalEventHandler
{
	private readonly AutoDimMongBangViewModel cb6iQH1XUPX;

	private readonly AutoDimMongBangService hpgiQU0qFio;

	[CompilerGenerated]
	private MongBangRequestId SlBiQLh2L3w;

	private static object EmyOurQsnCX5LxgdbcwS;

	public MongBangRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return SlBiQLh2L3w;
		}
		[CompilerGenerated]
		set
		{
			SlBiQLh2L3w = value;
		}
	}

	internal AutoDimMongBangHandler(AutoDimMongBangViewModel autoDimMongBangViewModel_1, AutoDimMongBangService autoDimMongBangService_1)
	{
		cb6iQH1XUPX = autoDimMongBangViewModel_1;
		hpgiQU0qFio = autoDimMongBangService_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			switch (Request)
			{
			case MongBangRequestId.Execute:
				cb6iQH1XUPX.vXfiXCVLWQX(uiapplication_0.ActiveUIDocument);
				break;
			case MongBangRequestId.ScanPreview:
				cb6iQH1XUPX.ARAiXUxcSU5(uiapplication_0.ActiveUIDocument);
				break;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "External Event Error: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "AutoDimMongBangHandler";
	}

	internal static bool DeK85pQsss2lOcHYJV9o()
	{
		return EmyOurQsnCX5LxgdbcwS == null;
	}
}
