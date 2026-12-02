using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.Foundation.Main;

public class ModelFoundationHandler : IExternalEventHandler
{
	private readonly ModelFoundationWindow YZPn91UK8nN;

	internal static object YPWYEdha1ojXIErMKrGT;

	public ModelFoundationHandler(ModelFoundationWindow modelFoundationWindow_1)
	{
		YZPn91UK8nN = modelFoundationWindow_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			YZPn91UK8nN.Fr3nMtDInkT(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", ex.Message);
		}
	}

	public string GetName()
	{
		return "ModelFoundationHandler";
	}

	internal static bool k7ZabCha73bXYA7RnLGl()
	{
		return YPWYEdha1ojXIErMKrGT == null;
	}
}
