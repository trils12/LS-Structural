using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Estimation.Cost;

public class CostEstimationElement : INotifyPropertyChanged
{
	private string IBHnEpnsi0F = string.Empty;

	private string AqxnEtJ6xy4 = string.Empty;

	private string kqonEzwjTmM = string.Empty;

	private string CnQn4Vpel9k = string.Empty;

	private string ibGn4nhE4Ir = string.Empty;

	private string gOxn4sfLNOw = string.Empty;

	private string lArn4H3m4ON = string.Empty;

	[CompilerGenerated]
	private int fmon4UVf60T;

	[CompilerGenerated]
	private double iZfn4Lrawhs;

	[CompilerGenerated]
	private double Wo7n4CCtrfE;

	[CompilerGenerated]
	private double dSQn4idWiH0;

	[CompilerGenerated]
	private double Xtln4e28tPV;

	[CompilerGenerated]
	private double HxKn4lnFG8p;

	[CompilerGenerated]
	private double rnln4MFpGRD;

	[CompilerGenerated]
	private string owGn49FsH4f = string.Empty;

	[CompilerGenerated]
	private string jfGn4xo8UDZ = string.Empty;

	[CompilerGenerated]
	private double ws5n4mS08iJ;

	internal static object JO7qCahtaPA6Gea0XBZR;

	public int ElementId
	{
		[CompilerGenerated]
		get
		{
			return fmon4UVf60T;
		}
		[CompilerGenerated]
		set
		{
			fmon4UVf60T = value;
		}
	}

	public string FamilyName
	{
		get
		{
			return IBHnEpnsi0F;
		}
		set
		{
			NA9nEACIDhH(ref IBHnEpnsi0F, value, "FamilyName");
		}
	}

	public string Category
	{
		get
		{
			return AqxnEtJ6xy4;
		}
		set
		{
			if (NA9nEACIDhH(ref AqxnEtJ6xy4, value, "Category"))
			{
				zBmnEd2sh0m("CategoryVietnamese");
			}
		}
	}

	public string CategoryVietnamese => Category switch
	{
		"Other" => "Cấu kiện khác", 
		"Column" => "Cột BT", 
		"Beam" => "Dầm BT", 
		"SteelStructure" => "Kết Cấu Thép", 
		"Lintel" => "Lanh tô", 
		"Rebar" => "Cốt thép", 
		"Floor" => "Sàn BT", 
		"Excavation" => "Đào đất", 
		"Wall" => "Vách", 
		"LeanConcrete" => "Bê tông lót", 
		"SteelBeam" => "Dầm Thép", 
		"Formwork" => "Ván khuôn", 
		"BrickWall" => "Tường Gạch", 
		"StoneMasonry" => "Đá Hộc", 
		"Staircase" => "Cầu thang", 
		"SteelColumn" => "Cột Thép", 
		"Foundation" => "Móng", 
		"StiffenerColumn" => "Bổ trụ", 
		_ => Category, 
	};

	public string Mark
	{
		get
		{
			return kqonEzwjTmM;
		}
		set
		{
			NA9nEACIDhH(ref kqonEzwjTmM, value, "Mark");
		}
	}

	public string Dimensions
	{
		get
		{
			return CnQn4Vpel9k;
		}
		set
		{
			NA9nEACIDhH(ref CnQn4Vpel9k, value, "Dimensions");
		}
	}

	public double ConcreteVolume
	{
		[CompilerGenerated]
		get
		{
			return iZfn4Lrawhs;
		}
		[CompilerGenerated]
		set
		{
			iZfn4Lrawhs = value;
		}
	}

	public double FormworkArea
	{
		[CompilerGenerated]
		get
		{
			return Wo7n4CCtrfE;
		}
		[CompilerGenerated]
		set
		{
			Wo7n4CCtrfE = value;
		}
	}

	public double RebarWeight
	{
		[CompilerGenerated]
		get
		{
			return dSQn4idWiH0;
		}
		[CompilerGenerated]
		set
		{
			dSQn4idWiH0 = value;
		}
	}

	public double RebarWeightD10
	{
		[CompilerGenerated]
		get
		{
			return Xtln4e28tPV;
		}
		[CompilerGenerated]
		set
		{
			Xtln4e28tPV = value;
		}
	}

	public double RebarWeightD18
	{
		[CompilerGenerated]
		get
		{
			return HxKn4lnFG8p;
		}
		[CompilerGenerated]
		set
		{
			HxKn4lnFG8p = value;
		}
	}

	public double RebarWeightD18Plus
	{
		[CompilerGenerated]
		get
		{
			return rnln4MFpGRD;
		}
		[CompilerGenerated]
		set
		{
			rnln4MFpGRD = value;
		}
	}

	public string LevelId
	{
		[CompilerGenerated]
		get
		{
			return owGn49FsH4f;
		}
		[CompilerGenerated]
		set
		{
			owGn49FsH4f = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return jfGn4xo8UDZ;
		}
		[CompilerGenerated]
		set
		{
			jfGn4xo8UDZ = value;
		}
	}

	public double LevelElevation
	{
		[CompilerGenerated]
		get
		{
			return ws5n4mS08iJ;
		}
		[CompilerGenerated]
		set
		{
			ws5n4mS08iJ = value;
		}
	}

	public string ConcreteCode
	{
		get
		{
			return ibGn4nhE4Ir;
		}
		set
		{
			NA9nEACIDhH(ref ibGn4nhE4Ir, value, "ConcreteCode");
		}
	}

	public string FormworkCode
	{
		get
		{
			return gOxn4sfLNOw;
		}
		set
		{
			NA9nEACIDhH(ref gOxn4sfLNOw, value, "FormworkCode");
		}
	}

	public string RebarCode
	{
		get
		{
			return lArn4H3m4ON;
		}
		set
		{
			NA9nEACIDhH(ref lArn4H3m4ON, value, "RebarCode");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected bool NA9nEACIDhH<T>(ref T gparam_0, T gparam_1, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(gparam_0, gparam_1))
		{
			gparam_0 = gparam_1;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			return true;
		}
		return false;
	}

	protected void zBmnEd2sh0m([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool t17fwUhtK1e25te4jd0O()
	{
		return JO7qCahtaPA6Gea0XBZR == null;
	}
}
