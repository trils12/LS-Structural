using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public class AnalyticalFloorLoadHandler : IExternalEventHandler
{
	private AnalyticalFloorLoadViewModel EoyjN5fUaxD;

	[CompilerGenerated]
	private AnalyticalFloorLoadRequestId s1kjNuk3Utx;

	internal static object nsG04262ltQkl1V6ODCm;

	public AnalyticalFloorLoadRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return s1kjNuk3Utx;
		}
		[CompilerGenerated]
		set
		{
			s1kjNuk3Utx = value;
		}
	}

	public void X6fjN8o9gqr(AnalyticalFloorLoadViewModel analyticalFloorLoadViewModel_1)
	{
		EoyjN5fUaxD = analyticalFloorLoadViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (EoyjN5fUaxD != null)
			{
				switch (Request)
				{
				case AnalyticalFloorLoadRequestId.PickObjects:
					EoyjN5fUaxD.dZXjcRS6geK(uiapplication_0.ActiveUIDocument);
					break;
				case AnalyticalFloorLoadRequestId.ApplyLoads:
					EoyjN5fUaxD.XEUjcPhsggv(uiapplication_0.ActiveUIDocument);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi Floor Load Handler", ex.Message);
		}
		finally
		{
			Request = AnalyticalFloorLoadRequestId.None;
		}
	}

	public string GetName()
	{
		return "Analytical Floor Load Handler";
	}

	internal static bool pWRcIm62MEKWRoFL7iWh()
	{
		return nsG04262ltQkl1V6ODCm == null;
	}
}
