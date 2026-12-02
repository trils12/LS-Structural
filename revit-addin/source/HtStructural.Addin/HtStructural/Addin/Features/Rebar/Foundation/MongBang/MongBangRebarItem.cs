using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangRebarItem : MongBangObservableObject
{
	private bool ropCEZa3FOs = true;

	[CompilerGenerated]
	private MongBangRebarType R69CEPPaJ6q;

	[CompilerGenerated]
	private string lLECERfaaJ0;

	private int i7pCEJiJSfH = 2;

	private string ry7CEDINu75 = "D16";

	private double tD9CEblMcyU = 200.0;

	internal static object IXdZDqwpeSabmD9WkawG;

	public bool IsEnabled
	{
		get
		{
			return ropCEZa3FOs;
		}
		set
		{
			ropCEZa3FOs = value;
			xrHCEcTLJ7U("IsEnabled");
		}
	}

	public MongBangRebarType Type
	{
		[CompilerGenerated]
		get
		{
			return R69CEPPaJ6q;
		}
		[CompilerGenerated]
		set
		{
			R69CEPPaJ6q = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return lLECERfaaJ0;
		}
		[CompilerGenerated]
		set
		{
			lLECERfaaJ0 = value;
		}
	}

	public int Quantity
	{
		get
		{
			return i7pCEJiJSfH;
		}
		set
		{
			i7pCEJiJSfH = value;
			xrHCEcTLJ7U("Quantity");
		}
	}

	public string Diameter
	{
		get
		{
			return ry7CEDINu75;
		}
		set
		{
			ry7CEDINu75 = value;
			xrHCEcTLJ7U("Diameter");
		}
	}

	public double Spacing
	{
		get
		{
			return tD9CEblMcyU;
		}
		set
		{
			tD9CEblMcyU = value;
			xrHCEcTLJ7U("Spacing");
		}
	}

	public bool ShowQuantity
	{
		get
		{
			if (Type == MongBangRebarType.BeamTop || Type == MongBangRebarType.BeamBottom)
			{
				return true;
			}
			return Type == MongBangRebarType.SideBar;
		}
	}

	public bool ShowSpacing
	{
		get
		{
			if (ShowQuantity)
			{
				return false;
			}
			return Type != MongBangRebarType.SingleLegStirrup;
		}
	}

	public MongBangRebarItem(MongBangRebarType mongBangRebarType_1, string string_2, string string_3, int int_1 = 0, double double_1 = 0.0)
	{
		Type = mongBangRebarType_1;
		Name = string_2;
		Diameter = string_3;
		if (int_1 > 0)
		{
			Quantity = int_1;
		}
		if (double_1 > 0.0)
		{
			Spacing = double_1;
		}
	}

	internal static bool JQgQPYwplfNDfxSflnRX()
	{
		return IXdZDqwpeSabmD9WkawG == null;
	}
}
