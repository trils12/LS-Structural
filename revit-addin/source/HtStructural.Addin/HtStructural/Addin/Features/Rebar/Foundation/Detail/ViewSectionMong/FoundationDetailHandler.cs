using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.ViewSectionMong;

public class FoundationDetailHandler : IExternalEventHandler
{
	private readonly Action<UIApplication> xCkicb7Ztnn;

	internal static object ladoXaQVBJfmrPiUBXKv;

	public FoundationDetailHandler(Action<UIApplication> action_1)
	{
		xCkicb7Ztnn = action_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			xCkicb7Ztnn?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
	}

	public string GetName()
	{
		return "FoundationDetailHandler";
	}

	internal static bool rgnjPgQVGEHsQFq1IFZf()
	{
		return ladoXaQVBJfmrPiUBXKv == null;
	}
}
