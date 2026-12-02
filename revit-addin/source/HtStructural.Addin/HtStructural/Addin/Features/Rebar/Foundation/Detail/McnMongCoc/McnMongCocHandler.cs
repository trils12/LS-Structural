using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;

public class McnMongCocHandler : IExternalEventHandler
{
	private readonly McnMongCocViewModel OBPiGgBODtL;

	[CompilerGenerated]
	private McnMongCocRequestId olliGasFjBk;

	private static object wTlquuQn5Yp5Cicn5kau;

	public McnMongCocRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return olliGasFjBk;
		}
		[CompilerGenerated]
		set
		{
			olliGasFjBk = value;
		}
	}

	public McnMongCocHandler(McnMongCocViewModel mcnMongCocViewModel_1)
	{
		OBPiGgBODtL = mcnMongCocViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			switch (Request)
			{
			case McnMongCocRequestId.Execute:
				OBPiGgBODtL.jFiiwsFOnLW(uiapplication_0.ActiveUIDocument);
				break;
			case McnMongCocRequestId.ScanView:
				OBPiGgBODtL.BNbiwUaydkP(uiapplication_0.ActiveUIDocument);
				break;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
		finally
		{
			Request = McnMongCocRequestId.None;
		}
	}

	public string GetName()
	{
		return "McnMongCocHandler";
	}

	internal static bool kYqYIsQnuqeAjtj2VULH()
	{
		return wTlquuQn5Yp5Cicn5kau == null;
	}
}
