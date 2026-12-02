using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class TinhDamTCVNHandler : IExternalEventHandler
{
	private readonly TinhDamTCVNViewModel ymljWOjVWn4;

	[CompilerGenerated]
	private BatchBeamRequestId dUUjWqkqN8H;

	private static object KgQF7T6usCuEFykMAxuV;

	public BatchBeamRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return dUUjWqkqN8H;
		}
		[CompilerGenerated]
		set
		{
			dUUjWqkqN8H = value;
		}
	}

	public TinhDamTCVNHandler(TinhDamTCVNViewModel tinhDamTCVNViewModel_1)
	{
		ymljWOjVWn4 = tinhDamTCVNViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			switch (Request)
			{
			case BatchBeamRequestId.SyncSectionEtabsToRevit:
				ymljWOjVWn4.dSxj54NPhNh(uiapplication_0);
				break;
			case BatchBeamRequestId.CreateSafeBatch:
				ymljWOjVWn4.M2wj5m9NFyB(uiapplication_0);
				break;
			case BatchBeamRequestId.LoadSafeCombos:
				ymljWOjVWn4.O9vj59kF69O(uiapplication_0);
				break;
			case BatchBeamRequestId.CalculateBatch:
				ymljWOjVWn4.y0Cj5c68kuA(uiapplication_0);
				break;
			case BatchBeamRequestId.CreateBatch:
				ymljWOjVWn4.Undj8QrW7mk(uiapplication_0);
				break;
			case BatchBeamRequestId.PushDesignToRevit:
				ymljWOjVWn4.hj4j569xG1U(uiapplication_0);
				break;
			case BatchBeamRequestId.LoadEtabsCombos:
				ymljWOjVWn4.uRxj8hDYc3n(uiapplication_0);
				break;
			case BatchBeamRequestId.ScanRevitBeamSpans:
				ymljWOjVWn4.na2j55TMhtt(uiapplication_0);
				break;
			case BatchBeamRequestId.ExportToRevit:
				ymljWOjVWn4.SGRj5JgkHca(uiapplication_0);
				break;
			case BatchBeamRequestId.RefreshPlanCanvas:
				ymljWOjVWn4.CARj5Qv6CEp(uiapplication_0);
				break;
			case BatchBeamRequestId.PushMappedRebarToRevit:
				ymljWOjVWn4.xwPj5adYMvn(uiapplication_0);
				break;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", ex.Message);
		}
		finally
		{
			Request = BatchBeamRequestId.None;
		}
	}

	public string GetName()
	{
		return "TinhDamTCVNHandler";
	}

	internal static bool Ga6u0S6uHepc4BEOLFlK()
	{
		return KgQF7T6usCuEFykMAxuV == null;
	}
}
