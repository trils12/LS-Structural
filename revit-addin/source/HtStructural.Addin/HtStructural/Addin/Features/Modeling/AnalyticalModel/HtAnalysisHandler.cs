using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class HtAnalysisHandler : IExternalEventHandler
{
	private readonly HTAnalysisViewModel jvYNDzjwBUo;

	[CompilerGenerated]
	private HtAnalysisRequestId dG7NbVAp1DB;

	[CompilerGenerated]
	private int rMfNbngEOvI;

	[CompilerGenerated]
	private int[] Ay0NbsrfaWM = Array.Empty<int>();

	[CompilerGenerated]
	private int dJ2NbHbowpa;

	private static object qctGCd64DK6CwvN9AIKL;

	public HtAnalysisRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return dG7NbVAp1DB;
		}
		[CompilerGenerated]
		set
		{
			dG7NbVAp1DB = value;
		}
	}

	public int SelectedRevitId
	{
		[CompilerGenerated]
		get
		{
			return rMfNbngEOvI;
		}
		[CompilerGenerated]
		set
		{
			rMfNbngEOvI = value;
		}
	}

	public int[] SelectedRevitIds
	{
		[CompilerGenerated]
		get
		{
			return Ay0NbsrfaWM;
		}
		[CompilerGenerated]
		set
		{
			Ay0NbsrfaWM = value;
		}
	}

	public int PushMode
	{
		[CompilerGenerated]
		get
		{
			return dJ2NbHbowpa;
		}
		[CompilerGenerated]
		set
		{
			dJ2NbHbowpa = value;
		}
	}

	public HtAnalysisHandler(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		jvYNDzjwBUo = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("vm");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			if (uIDocument == null)
			{
				return;
			}
			switch (Request)
			{
			case HtAnalysisRequestId.AssignWindLoadsToRevit:
				jvYNDzjwBUo.GyaNdtxcDpA(uIDocument);
				break;
			case HtAnalysisRequestId.LoadSessionFromRevit:
				jvYNDzjwBUo.XBjNddBFrSb(uIDocument);
				break;
			case HtAnalysisRequestId.PushMappedRebarToRevit:
				jvYNDzjwBUo.Qd7Ndm3q6Ol(uIDocument);
				break;
			case HtAnalysisRequestId.SaveSessionToRevit:
				jvYNDzjwBUo.Y66Npy8m57G(uIDocument);
				break;
			case HtAnalysisRequestId.PushRebarToRevit:
				jvYNDzjwBUo.QUBNdix7Eyd(uIDocument, PushMode);
				break;
			case HtAnalysisRequestId.SyncTopologyAndPushRebar:
				jvYNDzjwBUo.CjsNd9u8IEo(uIDocument);
				break;
			case HtAnalysisRequestId.ExtractFromRevit:
				jvYNDzjwBUo.CuFNp1a1V52(uIDocument);
				break;
			case HtAnalysisRequestId.SelectElement:
			case HtAnalysisRequestId.ZoomToElement:
				if (SelectedRevitId > 0)
				{
					jvYNDzjwBUo.Cn6NtlGfTts(uIDocument, SelectedRevitId);
				}
				break;
			case HtAnalysisRequestId.ScanRevitBeamSpans:
				jvYNDzjwBUo.nK1NpuwJXTB(uIDocument);
				break;
			case HtAnalysisRequestId.SelectElements:
				jvYNDzjwBUo.rvwNtM8nnfJ(uIDocument, SelectedRevitIds);
				break;
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Request = HtAnalysisRequestId.None;
		}
	}

	public string GetName()
	{
		return "HtAnalysisHandler";
	}

	internal static bool FQaxtc64bNNrWAlpiouM()
	{
		return qctGCd64DK6CwvN9AIKL == null;
	}
}
