using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

using Parameter = Autodesk.Revit.DB.Parameter;

public class RevitMongDonHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private FootingResult Whp9u62iTfQ;

	[CompilerGenerated]
	private string jFl9urXd4P2;

	internal static object EQ3Pq06VAlbU8QF10RuJ;

	public FootingResult PendingResult
	{
		[CompilerGenerated]
		get
		{
			return Whp9u62iTfQ;
		}
		[CompilerGenerated]
		set
		{
			Whp9u62iTfQ = value;
		}
	}

	public string FootingUniqueId
	{
		[CompilerGenerated]
		get
		{
			return jFl9urXd4P2;
		}
		[CompilerGenerated]
		set
		{
			jFl9urXd4P2 = value;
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

	internal static bool TPgQHI6VFid1ApkmPBgR()
	{
		return EQ3Pq06VAlbU8QF10RuJ == null;
	}
}
