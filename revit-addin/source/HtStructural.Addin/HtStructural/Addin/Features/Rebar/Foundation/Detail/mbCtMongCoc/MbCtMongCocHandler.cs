using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;

public class MbCtMongCocHandler : IExternalEventHandler
{
	private readonly MbCtMongCocViewModel zafi5fquNNx;

	[CompilerGenerated]
	private MbCtMongCocRequestId EKBi5InW2pH;

	internal static object qAk3ObQUVmAHTGwxSY0O;

	public MbCtMongCocRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return EKBi5InW2pH;
		}
		[CompilerGenerated]
		set
		{
			EKBi5InW2pH = value;
		}
	}

	public MbCtMongCocHandler(MbCtMongCocViewModel mbCtMongCocViewModel_1)
	{
		zafi5fquNNx = mbCtMongCocViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			switch (Request)
			{
			case MbCtMongCocRequestId.ExtractPreview:
				zafi5fquNNx.EDMi7ZHWiEY(uiapplication_0.ActiveUIDocument);
				break;
			case MbCtMongCocRequestId.ScanView:
				zafi5fquNNx.nbVi7NHbw0h(uiapplication_0.ActiveUIDocument);
				break;
			case MbCtMongCocRequestId.PickEdge:
				zafi5fquNNx.rLDi7TO6qvw(uiapplication_0.ActiveUIDocument);
				break;
			case MbCtMongCocRequestId.Execute:
				zafi5fquNNx.d9ji73pE8GD(uiapplication_0.ActiveUIDocument);
				break;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
		finally
		{
			Request = MbCtMongCocRequestId.None;
		}
	}

	public string GetName()
	{
		return "MbCtMongCocHandler";
	}

	internal static bool OpxR0YQUn0NX2ohq4oam()
	{
		return qAk3ObQUVmAHTGwxSY0O == null;
	}
}
