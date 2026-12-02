using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

using Parameter = Autodesk.Revit.DB.Parameter;

public class TinhMongDonRobotRevitMongDonHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private RobotPadFootingResult g6v9frAxTlr;

	[CompilerGenerated]
	private string eDY9fXK7fSw;

	internal static object py9Z5KQzNUqQrro7Gt1R;

	public RobotPadFootingResult PendingResult
	{
		[CompilerGenerated]
		get
		{
			return g6v9frAxTlr;
		}
		[CompilerGenerated]
		set
		{
			g6v9frAxTlr = value;
		}
	}

	public string FootingUniqueId
	{
		[CompilerGenerated]
		get
		{
			return eDY9fXK7fSw;
		}
		[CompilerGenerated]
		set
		{
			eDY9fXK7fSw = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (PendingResult == null || string.IsNullOrEmpty(FootingUniqueId))
		{
			return;
		}
		Document document = uiapplication_0.ActiveUIDocument.Document;
		Element element = document.GetElement(FootingUniqueId);
		if (element == null)
		{
			return;
		}
		using (Transaction transaction = new Transaction(document, "Design Footing (Mong Don)"))
		{
			transaction.Start();
			Parameter parameter = element.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter != null && !parameter.IsReadOnly)
			{
				string value = $"[MongDon] LX={PendingResult.Chosen_x.Diameter_mm}a{PendingResult.Chosen_x.Spacing_mm} LY={PendingResult.Chosen_y.Diameter_mm}a{PendingResult.Chosen_y.Spacing_mm}";
				parameter.Set(value);
			}
			transaction.Commit();
		}
		PendingResult = null;
		FootingUniqueId = null;
	}

	public string GetName()
	{
		return "RevitMongDonHandler";
	}

	internal static bool q2MZx8QzcMoKjLMsJVHE()
	{
		return py9Z5KQzNUqQrro7Gt1R == null;
	}
}
