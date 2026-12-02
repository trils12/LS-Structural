using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.Management;

public class TabExternalEventHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private Action<UIApplication> UToOiHA2hn;

	internal static object XpWppKhOBjk4nmjOuH4P;

	public Action<UIApplication> Action
	{
		[CompilerGenerated]
		get
		{
			return UToOiHA2hn;
		}
		[CompilerGenerated]
		set
		{
			UToOiHA2hn = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			Action?.Invoke(uiapplication_0);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Khong the thuc thi lenh: " + ex.Message);
		}
	}

	public string GetName()
	{
		return "TabExternalEventHandler";
	}

	internal static bool jZwcyWhOG6WcfcuJi3to()
	{
		return XpWppKhOBjk4nmjOuH4P == null;
	}
}
