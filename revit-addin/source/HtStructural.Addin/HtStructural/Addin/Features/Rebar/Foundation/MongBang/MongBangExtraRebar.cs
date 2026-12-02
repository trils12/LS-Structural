
namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangExtraRebar : MongBangObservableObject
{
	private string kLNCEk8bVPP;

	private string GbrCEAHkR7i = "D20";

	private int eSFCEFmrG83 = 2;

	private double? bGyCEYFf4FX;

	private double? GvdCEdmsS1e;

	private static object Pk5KJ6wpB0vRoBE2mrTy;

	public string LocationName
	{
		get
		{
			return kLNCEk8bVPP;
		}
		set
		{
			kLNCEk8bVPP = value;
			xrHCEcTLJ7U("LocationName");
		}
	}

	public string Diameter
	{
		get
		{
			return GbrCEAHkR7i;
		}
		set
		{
			GbrCEAHkR7i = value;
			xrHCEcTLJ7U("Diameter");
		}
	}

	public int Quantity
	{
		get
		{
			return eSFCEFmrG83;
		}
		set
		{
			eSFCEFmrG83 = value;
			xrHCEcTLJ7U("Quantity");
		}
	}

	public double? LeftOffset
	{
		get
		{
			return bGyCEYFf4FX;
		}
		set
		{
			bGyCEYFf4FX = value;
			xrHCEcTLJ7U("LeftOffset");
		}
	}

	public double? RightOffset
	{
		get
		{
			return GvdCEdmsS1e;
		}
		set
		{
			GvdCEdmsS1e = value;
			xrHCEcTLJ7U("RightOffset");
		}
	}

	public bool IsValid
	{
		get
		{
			if (Quantity <= 0)
			{
				return false;
			}
			return !string.IsNullOrEmpty(Diameter);
		}
	}

	public MongBangExtraRebar(string string_2, string string_3, int int_1)
	{
		LocationName = string_2;
		Diameter = string_3;
		Quantity = int_1;
	}

	public MongBangExtraRebar()
	{
	}

	internal static bool pUulnfwpG3KIf53JHrCT()
	{
		return Pk5KJ6wpB0vRoBE2mrTy == null;
	}
}
