using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

public class LoadVisibilityHandler : IExternalEventHandler
{
	private LoadVisibilityViewModel fICjx6TSlPQ;

	[CompilerGenerated]
	private LoadVisibilityRequestId gypjxraLfHP;

	private static object huBhig60wRL3K2whooX3;

	public LoadVisibilityRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return gypjxraLfHP;
		}
		[CompilerGenerated]
		set
		{
			gypjxraLfHP = value;
		}
	}

	public void FacjxQslwWj(LoadVisibilityViewModel loadVisibilityViewModel_1)
	{
		fICjx6TSlPQ = loadVisibilityViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (fICjx6TSlPQ != null)
			{
				switch (Request)
				{
				case LoadVisibilityRequestId.ApplyLoadColor:
					fICjx6TSlPQ.hGEjmktmGI3(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ToggleComponentVisibility:
					fICjx6TSlPQ.rRdjmoYwIge(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ZoomTo:
					fICjx6TSlPQ.TwqjmAR0RLk(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.IsolateSelected:
					fICjx6TSlPQ.yncjmKxI27j(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ToggleGroupVisibility:
					fICjx6TSlPQ.SHejm4e952N(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ResetLoadCaseColors:
					fICjx6TSlPQ.pL4jmtAKxe8(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.HideSelected:
					fICjx6TSlPQ.GUMjmaUVDYf(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ApplyNodeColors:
					fICjx6TSlPQ.GdEjmzvDJxR(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ResetAll:
					fICjx6TSlPQ.TmCjmEwIqRp(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ApplyComponentColors:
					fICjx6TSlPQ.KwFjmYK29OX(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ResetComponentColors:
					fICjx6TSlPQ.Px4jmdHVGNo(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ResetNodeColors:
					fICjx6TSlPQ.XgfjjVy7qBU(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.Refresh:
					fICjx6TSlPQ.pZnjmFamiQl(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ApplyLoadCaseColors:
					fICjx6TSlPQ.Mgujmpd3tee(uiapplication_0.ActiveUIDocument);
					break;
				case LoadVisibilityRequestId.ShowSelected:
					fICjx6TSlPQ.oxljmgPb1d9(uiapplication_0.ActiveUIDocument);
					break;
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Request = LoadVisibilityRequestId.None;
		}
	}

	public string GetName()
	{
		return "Load Visibility Handler";
	}

	internal static bool C6dC3N60QLSLbPTBNVcq()
	{
		return huBhig60wRL3K2whooX3 == null;
	}
}
