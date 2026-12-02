using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

public class AnalyticalPreviewHandler : IExternalEventHandler
{
	private readonly AnalyticalPreviewWindow W4gjHuUb0Os;

	[CompilerGenerated]
	private AnalyticalPreviewRequestId cVdjH1QhYCd;

	private static object Ai1F2v6XUgOKgHGONQUS;

	public AnalyticalPreviewRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return cVdjH1QhYCd;
		}
		[CompilerGenerated]
		set
		{
			cVdjH1QhYCd = value;
		}
	}

	public AnalyticalPreviewHandler(AnalyticalPreviewWindow analyticalPreviewWindow_1)
	{
		W4gjHuUb0Os = analyticalPreviewWindow_1 ?? throw new ArgumentNullException("window");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument != null && W4gjHuUb0Os.hpljCMQvQAe(activeUIDocument.Document))
			{
				switch (Request)
				{
				case AnalyticalPreviewRequestId.SaveToRevit:
					W4gjHuUb0Os.PVTjLutnNIq();
					break;
				case AnalyticalPreviewRequestId.DryRunRecalculate:
					W4gjHuUb0Os.SAejLFmYlWm();
					break;
				case AnalyticalPreviewRequestId.PickElements:
					W4gjHuUb0Os.GjgjLADkpro(activeUIDocument);
					break;
				}
			}
			else
			{
				W4gjHuUb0Os.OtAjHYsNK3P("Hãy chuyển về tài liệu Revit đã mở tool trước khi thực hiện lệnh.");
			}
		}
		catch (Exception ex)
		{
			W4gjHuUb0Os.OtAjHYsNK3P("Loi: " + ex.Message);
		}
		finally
		{
			Request = AnalyticalPreviewRequestId.None;
		}
	}

	public string GetName()
	{
		return "AnalyticalPreviewHandler";
	}

	internal static bool xMEe1N6XLhL0G3m5RCSl()
	{
		return Ai1F2v6XUgOKgHGONQUS == null;
	}
}
