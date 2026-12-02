using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamDetailingHandler : IExternalEventHandler
{
	private BeamDetailingViewModel vs9NtqG9eR;

	[CompilerGenerated]
	private Action gsXNzZHybo;

	internal static object jTfxkIhWjgXc7u4sdwjZ;

	public Action CustomAction
	{
		[CompilerGenerated]
		get
		{
			return gsXNzZHybo;
		}
		[CompilerGenerated]
		set
		{
			gsXNzZHybo = value;
		}
	}

	public void NZcNpugl1y(BeamDetailingViewModel beamDetailingViewModel_1)
	{
		vs9NtqG9eR = beamDetailingViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (vs9NtqG9eR == null)
		{
			return;
		}
		vs9NtqG9eR.IsInRevitApiContext = true;
		try
		{
			vs9NtqG9eR.xKRsoMcYFZw(uiapplication_0.ActiveUIDocument);
			if (!(vs9NtqG9eR.PendingAction == "CreateReinforcement"))
			{
				if (CustomAction != null)
				{
					CustomAction();
					CustomAction = null;
				}
			}
			else
			{
				vs9NtqG9eR.CreateReinforcement();
			}
			vs9NtqG9eR.PendingAction = string.Empty;
		}
		catch (Exception ex)
		{
			LogHelper.Log("BeamDetailingHandler Error: " + ex.Message);
			TaskDialog.Show("Error", "Lỗi khi thực thi lệnh: " + ex.Message);
		}
		finally
		{
			vs9NtqG9eR.IsInRevitApiContext = false;
		}
	}

	public string GetName()
	{
		return "Beam Detailing External Event Handler";
	}

	internal static bool z49SMJhWNuHUK4pPmWMM()
	{
		return jTfxkIhWjgXc7u4sdwjZ == null;
	}
}
