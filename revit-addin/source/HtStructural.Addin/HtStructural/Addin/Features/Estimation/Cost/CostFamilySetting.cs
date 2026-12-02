using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Estimation.Cost;

public class CostFamilySetting : INotifyPropertyChanged
{
	private string wPon4IAiVc5 = string.Empty;

	private string wv2n4y62FEq = string.Empty;

	private string aGMn4SIorJs = string.Empty;

	private string Iegn4Wl08qF = string.Empty;

	private string FNMn48XqnU1 = "Default";

	private string zlCn45IkglY = string.Empty;

	[CompilerGenerated]
	private string C47n4uEqxIR = string.Empty;

	[CompilerGenerated]
	private string N0An41ce2pW = string.Empty;

	internal static object LqBprxhtdDVpWKY4EO1E;

	public string OriginalCategory
	{
		[CompilerGenerated]
		get
		{
			return C47n4uEqxIR;
		}
		[CompilerGenerated]
		set
		{
			C47n4uEqxIR = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return N0An41ce2pW;
		}
		[CompilerGenerated]
		set
		{
			N0An41ce2pW = value;
		}
	}

	public string ConcreteCode
	{
		get
		{
			return wv2n4y62FEq;
		}
		set
		{
			Ou8n4Xito2d(ref wv2n4y62FEq, value, "ConcreteCode");
		}
	}

	public string FormworkCode
	{
		get
		{
			return aGMn4SIorJs;
		}
		set
		{
			Ou8n4Xito2d(ref aGMn4SIorJs, value, "FormworkCode");
		}
	}

	public string RebarCode
	{
		get
		{
			return Iegn4Wl08qF;
		}
		set
		{
			Ou8n4Xito2d(ref Iegn4Wl08qF, value, "RebarCode");
		}
	}

	public string RebarMemberCountMethod
	{
		get
		{
			return FNMn48XqnU1;
		}
		set
		{
			Ou8n4Xito2d(ref FNMn48XqnU1, value, "RebarMemberCountMethod");
		}
	}

	public string RebarMemberCountValue
	{
		get
		{
			return zlCn45IkglY;
		}
		set
		{
			Ou8n4Xito2d(ref zlCn45IkglY, value, "RebarMemberCountValue");
		}
	}

	public string TargetCategory
	{
		get
		{
			return wPon4IAiVc5;
		}
		set
		{
			if (Ou8n4Xito2d(ref wPon4IAiVc5, value, "TargetCategory"))
			{
				hg5n4fD5aWR("IsColumn");
				hg5n4fD5aWR("IsBeam");
				hg5n4fD5aWR("IsFloor");
				hg5n4fD5aWR("IsFoundation");
				hg5n4fD5aWR("IsSteelColumn");
				hg5n4fD5aWR("IsSteelBeam");
				hg5n4fD5aWR("IsIgnore");
			}
		}
	}

	public bool IsColumn
	{
		get
		{
			return TargetCategory == "Column";
		}
		set
		{
			if (!value)
			{
				if (TargetCategory == "Column")
				{
					TargetCategory = string.Empty;
				}
			}
			else
			{
				TargetCategory = "Column";
			}
		}
	}

	public bool IsBeam
	{
		get
		{
			return TargetCategory == "Beam";
		}
		set
		{
			if (!value)
			{
				if (TargetCategory == "Beam")
				{
					TargetCategory = string.Empty;
				}
			}
			else
			{
				TargetCategory = "Beam";
			}
		}
	}

	public bool IsFloor
	{
		get
		{
			return TargetCategory == "Floor";
		}
		set
		{
			if (!value)
			{
				if (TargetCategory == "Floor")
				{
					TargetCategory = string.Empty;
				}
			}
			else
			{
				TargetCategory = "Floor";
			}
		}
	}

	public bool IsFoundation
	{
		get
		{
			return TargetCategory == "Foundation";
		}
		set
		{
			if (value)
			{
				TargetCategory = "Foundation";
			}
			else if (TargetCategory == "Foundation")
			{
				TargetCategory = string.Empty;
			}
		}
	}

	public bool IsSteelColumn
	{
		get
		{
			return TargetCategory == "SteelColumn";
		}
		set
		{
			if (!value)
			{
				if (TargetCategory == "SteelColumn")
				{
					TargetCategory = string.Empty;
				}
			}
			else
			{
				TargetCategory = "SteelColumn";
			}
		}
	}

	public bool IsSteelBeam
	{
		get
		{
			return TargetCategory == "SteelBeam";
		}
		set
		{
			if (value)
			{
				TargetCategory = "SteelBeam";
			}
			else if (TargetCategory == "SteelBeam")
			{
				TargetCategory = string.Empty;
			}
		}
	}

	public bool IsIgnore
	{
		get
		{
			return TargetCategory == "Ignore";
		}
		set
		{
			if (!value)
			{
				if (TargetCategory == "Ignore")
				{
					TargetCategory = string.Empty;
				}
			}
			else
			{
				TargetCategory = "Ignore";
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected bool Ou8n4Xito2d<T>(ref T gparam_0, T gparam_1, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(gparam_0, gparam_1))
		{
			gparam_0 = gparam_1;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			return true;
		}
		return false;
	}

	protected void hg5n4fD5aWR([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool oCRyckhtpZj8oRsTyvGt()
	{
		return LqBprxhtdDVpWKY4EO1E == null;
	}
}
