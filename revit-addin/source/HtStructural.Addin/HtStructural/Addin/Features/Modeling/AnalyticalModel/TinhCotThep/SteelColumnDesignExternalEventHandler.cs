using System;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public sealed class SteelColumnDesignExternalEventHandler : IExternalEventHandler
{
	private readonly SteelColumnDesignViewModel TBYxjpeeeaW;

	internal static object xNVCiZ6eVIGE1KJ8i0SD;

	public SteelColumnDesignExternalEventHandler(SteelColumnDesignViewModel c1bRWdxT5nn5eY1coLH7_1)
	{
		TBYxjpeeeaW = c1bRWdxT5nn5eY1coLH7_1 ?? throw new ArgumentNullException("viewModel");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			TBYxjpeeeaW.bxlxT7tBfTE(uiapplication_0.ActiveUIDocument);
		}
		catch (Exception ex)
		{
			TBYxjpeeeaW.XEZxT1My4Qf("Không thể đọc lựa chọn Revit: " + ex.Message, bool_1: true);
		}
	}

	public string GetName()
	{
		return "SteelColumnDesignExternalEventHandler";
	}

	internal static bool mG0NBo6enJJDcyMDuuYX()
	{
		return xNVCiZ6eVIGE1KJ8i0SD == null;
	}
}
