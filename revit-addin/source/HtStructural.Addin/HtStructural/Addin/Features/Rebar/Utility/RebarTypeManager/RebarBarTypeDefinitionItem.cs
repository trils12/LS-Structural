using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

public class RebarBarTypeDefinitionItem : INotifyPropertyChanged
{
	private bool arPeMnwNwu2 = true;

	private string dq1eMsJO6Om = string.Empty;

	private double m0GeMHFYV88;

	private double u7MeMUx67ad = 4.0;

	private double VmeeMLSofQg = 2.5;

	private double I9ZeMCjYbYF = 4.0;

	private bool p22eMiKHM1d = true;

	private string pQ6eMeNoEcb = "Thép CB400-V";

	private string ekUeMl1Znms = "Chua co trong du an";

	private bool RRIeMMI6Urh;

	private ElementId? T1qeM9cPxYH;

	internal static object fqc2gMQ96N7UjkMdDCoP;

	public bool IsSelected
	{
		get
		{
			return arPeMnwNwu2;
		}
		set
		{
			if (arPeMnwNwu2 != value)
			{
				arPeMnwNwu2 = value;
				UWveMVqHWAG("IsSelected");
			}
		}
	}

	public string MaterialName
	{
		get
		{
			return pQ6eMeNoEcb;
		}
		set
		{
			if (pQ6eMeNoEcb != value)
			{
				pQ6eMeNoEcb = value;
				UWveMVqHWAG("MaterialName");
			}
		}
	}

	public string Name
	{
		get
		{
			return dq1eMsJO6Om;
		}
		set
		{
			if (dq1eMsJO6Om != value)
			{
				dq1eMsJO6Om = value;
				UWveMVqHWAG("Name");
			}
		}
	}

	public double DiameterMm
	{
		get
		{
			return m0GeMHFYV88;
		}
		set
		{
			if (Math.Abs(m0GeMHFYV88 - value) > 0.001)
			{
				m0GeMHFYV88 = value;
				UWveMVqHWAG("DiameterMm");
				UWveMVqHWAG("StandardBendDiameterMm");
				UWveMVqHWAG("StirrupBendDiameterMm");
				UWveMVqHWAG("HookBendDiameterMm");
			}
		}
	}

	public double StandardBendMultiplier
	{
		get
		{
			return u7MeMUx67ad;
		}
		set
		{
			if (Math.Abs(u7MeMUx67ad - value) > 0.001)
			{
				u7MeMUx67ad = value;
				UWveMVqHWAG("StandardBendMultiplier");
				UWveMVqHWAG("StandardBendDiameterMm");
			}
		}
	}

	public double StandardBendDiameterMm => Math.Round(m0GeMHFYV88 * u7MeMUx67ad, 1);

	public double StirrupBendMultiplier
	{
		get
		{
			return VmeeMLSofQg;
		}
		set
		{
			if (Math.Abs(VmeeMLSofQg - value) > 0.001)
			{
				VmeeMLSofQg = value;
				UWveMVqHWAG("StirrupBendMultiplier");
				UWveMVqHWAG("StirrupBendDiameterMm");
			}
		}
	}

	public double StirrupBendDiameterMm => Math.Round(m0GeMHFYV88 * VmeeMLSofQg, 1);

	public double HookBendMultiplier
	{
		get
		{
			return I9ZeMCjYbYF;
		}
		set
		{
			if (Math.Abs(I9ZeMCjYbYF - value) > 0.001)
			{
				I9ZeMCjYbYF = value;
				UWveMVqHWAG("HookBendMultiplier");
				UWveMVqHWAG("HookBendDiameterMm");
			}
		}
	}

	public double HookBendDiameterMm => Math.Round(m0GeMHFYV88 * I9ZeMCjYbYF, 1);

	public bool IsDeformed
	{
		get
		{
			return p22eMiKHM1d;
		}
		set
		{
			if (p22eMiKHM1d != value)
			{
				p22eMiKHM1d = value;
				UWveMVqHWAG("IsDeformed");
			}
		}
	}

	public string Status
	{
		get
		{
			return ekUeMl1Znms;
		}
		set
		{
			if (ekUeMl1Znms != value)
			{
				ekUeMl1Znms = value;
				UWveMVqHWAG("Status");
			}
		}
	}

	public bool IsAlreadyInProject
	{
		get
		{
			return RRIeMMI6Urh;
		}
		set
		{
			if (RRIeMMI6Urh != value)
			{
				RRIeMMI6Urh = value;
				UWveMVqHWAG("IsAlreadyInProject");
			}
		}
	}

	public ElementId? ExistingTypeId
	{
		get
		{
			return T1qeM9cPxYH;
		}
		set
		{
			if (T1qeM9cPxYH != value)
			{
				T1qeM9cPxYH = value;
				UWveMVqHWAG("ExistingTypeId");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void UWveMVqHWAG([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool wEpnW8Q9rjdOnTuVXEKq()
	{
		return fqc2gMQ96N7UjkMdDCoP == null;
	}
}
