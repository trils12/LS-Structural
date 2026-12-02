using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class SteelGradeInfo
{
	[CompilerGenerated]
	private string RmbNx1cUyrD = "CB400-V";

	[CompilerGenerated]
	private double XWwNx7wwrSh = 350.0;

	[CompilerGenerated]
	private double iTWNxOq4LWD = 350.0;

	[CompilerGenerated]
	private double ajtNxqCcnNH = 280.0;

	[CompilerGenerated]
	private double tcqNxgLHfBq = 200000.0;

	internal static object CZyAEn6awirEhcrs4dCZ;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return RmbNx1cUyrD;
		}
		[CompilerGenerated]
		set
		{
			RmbNx1cUyrD = value;
		}
	}

	public double Rs
	{
		[CompilerGenerated]
		get
		{
			return XWwNx7wwrSh;
		}
		[CompilerGenerated]
		set
		{
			XWwNx7wwrSh = value;
		}
	}

	public double Rsc
	{
		[CompilerGenerated]
		get
		{
			return iTWNxOq4LWD;
		}
		[CompilerGenerated]
		set
		{
			iTWNxOq4LWD = value;
		}
	}

	public double Rsw
	{
		[CompilerGenerated]
		get
		{
			return ajtNxqCcnNH;
		}
		[CompilerGenerated]
		set
		{
			ajtNxqCcnNH = value;
		}
	}

	public double Es
	{
		[CompilerGenerated]
		get
		{
			return tcqNxgLHfBq;
		}
		[CompilerGenerated]
		set
		{
			tcqNxgLHfBq = value;
		}
	}

	public static SteelGradeInfo EBdNxu6Jj2q(string string_1)
	{
		SteelGradeInfo steelGradeInfo2 = new SteelGradeInfo();
		steelGradeInfo2.Name = string_1;
		switch (string_1?.ToUpperInvariant())
		{
		case "CB240-T":
			steelGradeInfo2.Rs = 210.0;
			steelGradeInfo2.Rsc = 210.0;
			steelGradeInfo2.Rsw = 170.0;
			break;
		case "CB300-V":
			steelGradeInfo2.Rs = 260.0;
			steelGradeInfo2.Rsc = 260.0;
			steelGradeInfo2.Rsw = 210.0;
			break;
		case "CB500-V":
			steelGradeInfo2.Rs = 435.0;
			steelGradeInfo2.Rsc = 435.0;
			steelGradeInfo2.Rsw = 300.0;
			break;
		default:
			steelGradeInfo2.Rs = 350.0;
			steelGradeInfo2.Rsc = 350.0;
			steelGradeInfo2.Rsw = 280.0;
			break;
		}
		return steelGradeInfo2;
	}

	internal static bool vIdAhc6aQCg56P4D9fke()
	{
		return CZyAEn6awirEhcrs4dCZ == null;
	}
}
