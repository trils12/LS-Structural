using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public sealed class SteelBoxColumnDesignExternalEventHandler : IExternalEventHandler
{
	private readonly SteelBoxColumnDesignViewModel MLw9ewwoyBS;

	internal static object uePp57QAkt6X88p4qQBm;

	public SteelBoxColumnDesignExternalEventHandler(SteelBoxColumnDesignViewModel steelBoxColumnDesignViewModel_1)
	{
		MLw9ewwoyBS = steelBoxColumnDesignViewModel_1 ?? throw new ArgumentNullException("viewModel");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			MLw9ewwoyBS.omc9M7DTPvH(uiapplication_0.ActiveUIDocument);
		}
		catch (Exception ex)
		{
			MLw9ewwoyBS.gwK9M1dXRiS("Không thể đọc lựa chọn Revit: " + ex.Message, bool_1: true);
		}
	}

	public string GetName()
	{
		return "SteelBoxColumnDesignExternalEventHandler";
	}

	internal static bool FALZb2QAA7nB5oqGoYWp()
	{
		return uePp57QAkt6X88p4qQBm == null;
	}
}
