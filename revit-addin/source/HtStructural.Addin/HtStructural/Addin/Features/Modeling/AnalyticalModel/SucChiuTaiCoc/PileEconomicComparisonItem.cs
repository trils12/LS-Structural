using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

public class PileEconomicComparisonItem : PileObservableBase
{
	[CompilerGenerated]
	private int Hnq9KsiISTC;

	[CompilerGenerated]
	private PileTypeDefinition FXo9KHfMUyF;

	[CompilerGenerated]
	private double OUY9KUHUMoy;

	[CompilerGenerated]
	private double j859KLED483;

	[CompilerGenerated]
	private double AHK9KCTDrvO;

	[CompilerGenerated]
	private bool j1x9Ki7FXBu;

	[CompilerGenerated]
	private double A699KeobfFO;

	[CompilerGenerated]
	private double Otu9Klo7FF5;

	[CompilerGenerated]
	private double p1O9KMTuCwL;

	[CompilerGenerated]
	private double RwJ9K9MFWgg;

	private static object Ye8Kvn6s5fY13TRM7shZ;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return Hnq9KsiISTC;
		}
		[CompilerGenerated]
		set
		{
			Hnq9KsiISTC = value;
		}
	}

	public bool IsTop1 => Rank == 1;

	public PileTypeDefinition Pile
	{
		[CompilerGenerated]
		get
		{
			return FXo9KHfMUyF;
		}
		[CompilerGenerated]
		set
		{
			FXo9KHfMUyF = value;
		}
	}

	public string PileName
	{
		get
		{
			PileTypeDefinition pile = Pile;
			object obj;
			if (pile == null)
			{
				obj = null;
			}
			else
			{
				obj = pile.Name;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string ShapeDisplay
	{
		get
		{
			PileTypeDefinition pile = Pile;
			object obj;
			if (pile == null)
			{
				obj = null;
			}
			else
			{
				obj = pile.ShapeDisplay;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public double L => Pile?.L ?? 0.0;

	public double Rd
	{
		[CompilerGenerated]
		get
		{
			return OUY9KUHUMoy;
		}
		[CompilerGenerated]
		set
		{
			OUY9KUHUMoy = value;
		}
	}

	public double Rc
	{
		[CompilerGenerated]
		get
		{
			return j859KLED483;
		}
		[CompilerGenerated]
		set
		{
			j859KLED483 = value;
		}
	}

	public double Rtk
	{
		[CompilerGenerated]
		get
		{
			return AHK9KCTDrvO;
		}
		[CompilerGenerated]
		set
		{
			AHK9KCTDrvO = value;
		}
	}

	public bool IsSoilGov
	{
		[CompilerGenerated]
		get
		{
			return j1x9Ki7FXBu;
		}
		[CompilerGenerated]
		set
		{
			j1x9Ki7FXBu = value;
		}
	}

	public string GovDisplay
	{
		get
		{
			if (!IsSoilGov)
			{
				return "VL";
			}
			return "Dat";
		}
	}

	public double Volume
	{
		[CompilerGenerated]
		get
		{
			return A699KeobfFO;
		}
		[CompilerGenerated]
		set
		{
			A699KeobfFO = value;
		}
	}

	public double SteelKg
	{
		[CompilerGenerated]
		get
		{
			return Otu9Klo7FF5;
		}
		[CompilerGenerated]
		set
		{
			Otu9Klo7FF5 = value;
		}
	}

	public double TotalCost
	{
		[CompilerGenerated]
		get
		{
			return p1O9KMTuCwL;
		}
		[CompilerGenerated]
		set
		{
			p1O9KMTuCwL = value;
		}
	}

	public double CostPerKn
	{
		[CompilerGenerated]
		get
		{
			return RwJ9K9MFWgg;
		}
		[CompilerGenerated]
		set
		{
			RwJ9K9MFWgg = value;
		}
	}

	public string Evaluation
	{
		get
		{
			if (!IsTop1)
			{
				return "Kha thi";
			}
			return "Toi uu";
		}
	}

	internal static bool cqjjh36suceSUGoCFpp5()
	{
		return Ye8Kvn6s5fY13TRM7shZ == null;
	}
}
