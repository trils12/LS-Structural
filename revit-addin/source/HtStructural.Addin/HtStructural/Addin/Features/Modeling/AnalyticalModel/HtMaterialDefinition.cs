using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class HtMaterialDefinition
{
	[CompilerGenerated]
	private string XyqNX3VkDnf = "B20";

	[CompilerGenerated]
	private string OV4NXZcC7b0 = "Concrete";

	[CompilerGenerated]
	private double NRXNXPLyvFl = 27500000.0;

	[CompilerGenerated]
	private double ft2NXRREV6t = 0.2;

	[CompilerGenerated]
	private double maGNXJu5Jlb = 25.0;

	[CompilerGenerated]
	private double S7GNXDy3DlR = 11.5;

	[CompilerGenerated]
	private double E9KNXbEH8XX = 0.9;

	[CompilerGenerated]
	private double hpqNXvZcFGR = 350.0;

	[CompilerGenerated]
	private double RexNXBgFFQ0 = 235.0;

	[CompilerGenerated]
	private double Ml1NXGHyZad = 400.0;

	internal static object rZXww36kzH9p6HYn5rQu;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return XyqNX3VkDnf;
		}
		[CompilerGenerated]
		set
		{
			XyqNX3VkDnf = value;
		}
	}

	public string Type
	{
		[CompilerGenerated]
		get
		{
			return OV4NXZcC7b0;
		}
		[CompilerGenerated]
		set
		{
			OV4NXZcC7b0 = value;
		}
	}

	public double E
	{
		[CompilerGenerated]
		get
		{
			return NRXNXPLyvFl;
		}
		[CompilerGenerated]
		set
		{
			NRXNXPLyvFl = value;
		}
	}

	public double Nu
	{
		[CompilerGenerated]
		get
		{
			return ft2NXRREV6t;
		}
		[CompilerGenerated]
		set
		{
			ft2NXRREV6t = value;
		}
	}

	public double Density
	{
		[CompilerGenerated]
		get
		{
			return maGNXJu5Jlb;
		}
		[CompilerGenerated]
		set
		{
			maGNXJu5Jlb = value;
		}
	}

	public double Rb
	{
		[CompilerGenerated]
		get
		{
			return S7GNXDy3DlR;
		}
		[CompilerGenerated]
		set
		{
			S7GNXDy3DlR = value;
		}
	}

	public double Rbt
	{
		[CompilerGenerated]
		get
		{
			return E9KNXbEH8XX;
		}
		[CompilerGenerated]
		set
		{
			E9KNXbEH8XX = value;
		}
	}

	public double Rs
	{
		[CompilerGenerated]
		get
		{
			return hpqNXvZcFGR;
		}
		[CompilerGenerated]
		set
		{
			hpqNXvZcFGR = value;
		}
	}

	public double Fy
	{
		[CompilerGenerated]
		get
		{
			return RexNXBgFFQ0;
		}
		[CompilerGenerated]
		set
		{
			RexNXBgFFQ0 = value;
		}
	}

	public double Fu
	{
		[CompilerGenerated]
		get
		{
			return Ml1NXGHyZad;
		}
		[CompilerGenerated]
		set
		{
			Ml1NXGHyZad = value;
		}
	}

	public double EGpa => E / 1000000.0;

	public string EDisplay => $"{EGpa:F1} GPa";

	public string StrengthDisplay
	{
		get
		{
			if (!(Type == "Concrete"))
			{
				if (Type == "Steel")
				{
					return $"Fy={Fy:F0}, Fu={Fu:F0} MPa";
				}
				return $"Rs={Rs:F0} MPa";
			}
			return $"Rb={Rb:F1}, Rbt={Rbt:F2} MPa";
		}
	}

	public string DisplayName
	{
		get
		{
			if (!(Type == "Concrete"))
			{
				if (!(Type == "Steel"))
				{
					return $"{Name} (Rs = {Rs:F0} MPa, E = {E / 1000000.0:F0} GPa)";
				}
				return $"{Name} (E = {E / 1000000.0:F0} GPa, Fy = {Fy:F0} MPa)";
			}
			return $"{Name} (E = {E / 1000000.0:F1} GPa, Rb = {Rb:F1} MPa)";
		}
	}

	public string ComboDisplay
	{
		get
		{
			if (!(Type == "Concrete"))
			{
				if (Type == "Steel")
				{
					return $"{Name} (Fy = {Fy:F0} MPa)";
				}
				return $"{Name} (Rs = {Rs:F0} MPa)";
			}
			return $"{Name} (E = {E / 1000000.0:F1} GPa)";
		}
	}

	public override string ToString()
	{
		return ComboDisplay;
	}

	internal static bool b2dQPo6AVgvwhUFe4Hqu()
	{
		return rZXww36kzH9p6HYn5rQu == null;
	}
}
