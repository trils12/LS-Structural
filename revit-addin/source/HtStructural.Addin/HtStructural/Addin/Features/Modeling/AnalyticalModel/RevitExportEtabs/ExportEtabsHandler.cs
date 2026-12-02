using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class ExportEtabsHandler : IExternalEventHandler
{
	private readonly ExportEtabsViewModel LuEjDfQhW6X;

	[CompilerGenerated]
	private ExportEtabsRequestId swXjDInOO4A;

	internal static object uhPsTa6IPu6NB0wwLbVl;

	public ExportEtabsRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return swXjDInOO4A;
		}
		[CompilerGenerated]
		set
		{
			swXjDInOO4A = value;
		}
	}

	public ExportEtabsHandler(ExportEtabsViewModel exportEtabsViewModel_1)
	{
		LuEjDfQhW6X = exportEtabsViewModel_1 ?? throw new ArgumentNullException("vm");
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
				case ExportEtabsRequestId.PickPlanPoint:
					LuEjDfQhW6X.PYjjDpxfy7x(activeUIDocument);
					break;
				case ExportEtabsRequestId.Export:
					LuEjDfQhW6X.ifLjDg37DZC(activeUIDocument);
					break;
				case ExportEtabsRequestId.CollectData:
					LuEjDfQhW6X.eQZjD7arh9y(activeUIDocument);
					break;
				case ExportEtabsRequestId.PickOrigin:
					LuEjDfQhW6X.HG5jDtx6ItB(activeUIDocument);
					break;
				case ExportEtabsRequestId.PickAnalyticalNode:
					LuEjDfQhW6X.w5mjDdPdiBR(activeUIDocument);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			LuEjDfQhW6X.DGqjDuZmeib("Loi: " + ex.Message, StatusType.Error);
		}
		finally
		{
			Request = ExportEtabsRequestId.None;
		}
	}

	public string GetName()
	{
		return "ExportEtabsHandler";
	}

	internal static bool mfIAFt6IRbRI6wGKMYbx()
	{
		return uhPsTa6IPu6NB0wwLbVl == null;
	}
}
