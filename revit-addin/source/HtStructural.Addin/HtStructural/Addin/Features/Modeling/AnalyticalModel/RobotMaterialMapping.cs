using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RobotMaterialMapping : INotifyPropertyChanged
{
	private string d5VmuLAHDCl;

	private string zVdmuC1c5vP;

	[CompilerGenerated]
	private string eoSmuiksY9w;

	[CompilerGenerated]
	private string ceimue5oQXm;

	[CompilerGenerated]
	private double TaZmuloWnaR;

	[CompilerGenerated]
	private double rIAmuMHAHgJ;

	[CompilerGenerated]
	private double fu3mu9Kk2KP;

	[CompilerGenerated]
	private double b7OmuxOh4uC;

	[CompilerGenerated]
	private double EwgmumGiE53;

	[CompilerGenerated]
	private int RL8mujHEoNo;

	internal static object uqv3ST6G0jAXrgBDXl5U;

	public string RevitMaterialName
	{
		[CompilerGenerated]
		get
		{
			return eoSmuiksY9w;
		}
		[CompilerGenerated]
		set
		{
			eoSmuiksY9w = value;
		}
	}

	public string MaterialType
	{
		[CompilerGenerated]
		get
		{
			return ceimue5oQXm;
		}
		[CompilerGenerated]
		set
		{
			ceimue5oQXm = value;
		}
	}

	public double E
	{
		[CompilerGenerated]
		get
		{
			return TaZmuloWnaR;
		}
		[CompilerGenerated]
		set
		{
			TaZmuloWnaR = value;
		}
	}

	public double Poisson
	{
		[CompilerGenerated]
		get
		{
			return rIAmuMHAHgJ;
		}
		[CompilerGenerated]
		set
		{
			rIAmuMHAHgJ = value;
		}
	}

	public double UnitWeight
	{
		[CompilerGenerated]
		get
		{
			return fu3mu9Kk2KP;
		}
		[CompilerGenerated]
		set
		{
			fu3mu9Kk2KP = value;
		}
	}

	public double Fc
	{
		[CompilerGenerated]
		get
		{
			return b7OmuxOh4uC;
		}
		[CompilerGenerated]
		set
		{
			b7OmuxOh4uC = value;
		}
	}

	public double Fy
	{
		[CompilerGenerated]
		get
		{
			return EwgmumGiE53;
		}
		[CompilerGenerated]
		set
		{
			EwgmumGiE53 = value;
		}
	}

	public int UsageCount
	{
		[CompilerGenerated]
		get
		{
			return RL8mujHEoNo;
		}
		[CompilerGenerated]
		set
		{
			RL8mujHEoNo = value;
		}
	}

	public string EDisplay
	{
		get
		{
			if (!(E <= 0.0))
			{
				return $"{E / 1000000.0:F1} GPa";
			}
			return "—";
		}
	}

	public string RobotMaterialName
	{
		get
		{
			return d5VmuLAHDCl;
		}
		set
		{
			d5VmuLAHDCl = value;
			ujPmuU8ZhBD("RobotMaterialName");
		}
	}

	public string Status
	{
		get
		{
			return zVdmuC1c5vP;
		}
		set
		{
			zVdmuC1c5vP = value;
			ujPmuU8ZhBD("Status");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void ujPmuU8ZhBD([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool DwHrsb6G2eA9fShbsS92()
	{
		return uqv3ST6G0jAXrgBDXl5U == null;
	}
}
