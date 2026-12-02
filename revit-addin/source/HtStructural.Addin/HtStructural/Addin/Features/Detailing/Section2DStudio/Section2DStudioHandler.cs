using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio;

public class Section2DStudioHandler : IExternalEventHandler
{
	private readonly Section2DStudioViewModel sIXC3vSDFjM;

	[CompilerGenerated]
	private Section2DStudioRequestId ObvC3BKkwKs;

	internal static object rAdQvqwEbOKbcBOBbPtU;

	public Section2DStudioRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return ObvC3BKkwKs;
		}
		[CompilerGenerated]
		set
		{
			ObvC3BKkwKs = value;
		}
	}

	public Section2DStudioHandler(Section2DStudioViewModel section2DStudioViewModel_1)
	{
		sIXC3vSDFjM = section2DStudioViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			if (uIDocument != null)
			{
				switch (Request)
				{
				case Section2DStudioRequestId.ScanActiveView:
					sIXC3vSDFjM.SXnCPyfXMDA(uIDocument, bool_1: true);
					break;
				case Section2DStudioRequestId.ScanEntireModel:
					sIXC3vSDFjM.SXnCPyfXMDA(uIDocument, bool_1: false);
					break;
				case Section2DStudioRequestId.CreateSingleSectionView:
					sIXC3vSDFjM.JZgCPuDXbgh(uIDocument, bool_1: false);
					break;
				case Section2DStudioRequestId.ExportToDraftingSheet:
					sIXC3vSDFjM.d5qCPaWt1Jl(uIDocument);
					break;
				case Section2DStudioRequestId.PickTargetSheets:
					sIXC3vSDFjM.Mo3CPZEgoG9(uIDocument);
					break;
				case Section2DStudioRequestId.PickElements:
					sIXC3vSDFjM.sWACPIxR2ev(uIDocument);
					break;
				case Section2DStudioRequestId.BatchCreateSectionViews:
					sIXC3vSDFjM.JZgCPuDXbgh(uIDocument, bool_1: true);
					break;
				case Section2DStudioRequestId.SaveElementsToBim:
					sIXC3vSDFjM.I6cCPKFjkOt(uIDocument);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Section 2D Studio", "Lỗi thực thi lệnh: " + ex.Message);
		}
		finally
		{
			Request = Section2DStudioRequestId.None;
		}
	}

	public string GetName()
	{
		return "Section2DStudioHandler";
	}

	internal static bool JTJWsvwEvmLynJvE0Nkt()
	{
		return rAdQvqwEbOKbcBOBbPtU == null;
	}
}
