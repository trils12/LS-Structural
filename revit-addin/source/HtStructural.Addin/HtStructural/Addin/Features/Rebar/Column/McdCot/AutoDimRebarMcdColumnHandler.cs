using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Column.McdCot;

public class AutoDimRebarMcdColumnHandler : IExternalEventHandler
{
	private readonly AutoDimRebarMcdColumnViewModel K4lCQ624i58;

	[CompilerGenerated]
	private McdColumnRequestId WYICQrUa2iE;

	private static object XZsbZ3wkSVCKjoINESnP;

	public McdColumnRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return WYICQrUa2iE;
		}
		[CompilerGenerated]
		set
		{
			WYICQrUa2iE = value;
		}
	}

	public AutoDimRebarMcdColumnHandler(AutoDimRebarMcdColumnViewModel autoDimRebarMcdColumnViewModel_1)
	{
		K4lCQ624i58 = autoDimRebarMcdColumnViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (Request == McdColumnRequestId.Execute)
			{
				K4lCQ624i58.AbFC6WC6sDH(uiapplication_0.ActiveUIDocument);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
		finally
		{
			Request = McdColumnRequestId.None;
		}
	}

	public string GetName()
	{
		return "AutoDimRebarMcdColumnHandler";
	}

	internal static bool QQRdw5wkWpRD7rPvPt9d()
	{
		return XZsbZ3wkSVCKjoINESnP == null;
	}
}
