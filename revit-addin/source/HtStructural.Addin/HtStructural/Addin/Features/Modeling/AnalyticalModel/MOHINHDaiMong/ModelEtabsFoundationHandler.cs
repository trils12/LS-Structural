using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.MOHINHDaiMong;

public class ModelEtabsFoundationHandler : IExternalEventHandler
{
	public enum RequestId
	{
		None,
		Execute
	}

	private readonly ModelEtabsFoundationViewModel SPdmksrUkxr;

	[CompilerGenerated]
	private RequestId CmfmkHLkV11;

	[CompilerGenerated]
	private Action<UIApplication> dvymkUaAu7C;

	internal static object ApDjZo6QJIN5MWZQL0vK;

	public RequestId Request
	{
		[CompilerGenerated]
		get
		{
			return CmfmkHLkV11;
		}
		[CompilerGenerated]
		set
		{
			CmfmkHLkV11 = value;
		}
	}

	public Action<UIApplication> CustomAction
	{
		[CompilerGenerated]
		get
		{
			return dvymkUaAu7C;
		}
		[CompilerGenerated]
		set
		{
			dvymkUaAu7C = value;
		}
	}

	public ModelEtabsFoundationHandler(ModelEtabsFoundationViewModel modelEtabsFoundationViewModel_1)
	{
		SPdmksrUkxr = modelEtabsFoundationViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (CustomAction != null)
			{
				CustomAction(uiapplication_0);
				CustomAction = null;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
	}

	public string GetName()
	{
		return "ModelEtabsFoundationHandler";
	}

	internal static bool tMp3GO6QDEm1qrqb1uQh()
	{
		return ApDjZo6QJIN5MWZQL0vK == null;
	}
}
