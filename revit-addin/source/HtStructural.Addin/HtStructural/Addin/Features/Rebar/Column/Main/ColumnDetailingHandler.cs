using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnDetailingHandler : IExternalEventHandler
{
	private ColumnDetailingViewModel mnEcH2CJmq;

	[CompilerGenerated]
	private Action eBfcUiRqU3;

	internal static object ANgdhFhWToYdHq46jjTP;

	public Action CustomAction
	{
		[CompilerGenerated]
		get
		{
			return eBfcUiRqU3;
		}
		[CompilerGenerated]
		set
		{
			eBfcUiRqU3 = value;
		}
	}

	public void MN6cskbx2j(ColumnDetailingViewModel columnDetailingViewModel_1)
	{
		mnEcH2CJmq = columnDetailingViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (mnEcH2CJmq == null)
		{
			return;
		}
		try
		{
			mnEcH2CJmq.nU9H0bItX38(uiapplication_0.ActiveUIDocument);
			if (!(mnEcH2CJmq.PendingAction == "CreateReinforcement"))
			{
				if (!(mnEcH2CJmq.PendingAction == "CreateDrawing"))
				{
					if (CustomAction != null)
					{
						CustomAction();
						CustomAction = null;
					}
				}
				else
				{
					mnEcH2CJmq.dX2H2J8kwgU();
				}
			}
			else
			{
				mnEcH2CJmq.o3VH2RS2UQp();
			}
			mnEcH2CJmq.PendingAction = string.Empty;
		}
		catch (Exception ex)
		{
			LogHelper.Log("ColumnDetailingHandler Error: " + ex.Message);
			TaskDialog.Show("Error", "Loi khi thuc thi lenh: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "Column Detailing External Event Handler";
	}

	internal static bool vHxTSrhW3q0dmPO9S1py()
	{
		return ANgdhFhWToYdHq46jjTP == null;
	}
}
