using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RobotThicknessMapping : INotifyPropertyChanged
{
	private string wJtmu3nOJwO;

	private string hdsmuZkt7DZ;

	[CompilerGenerated]
	private string oSbmuPebhxR;

	[CompilerGenerated]
	private double edsmuR8xntM;

	[CompilerGenerated]
	private int pNxmuJTMMkQ;

	private static object aRnQUf6GIpoOAFdZMQ0Q;

	public string RevitSectionName
	{
		[CompilerGenerated]
		get
		{
			return oSbmuPebhxR;
		}
		[CompilerGenerated]
		set
		{
			oSbmuPebhxR = value;
		}
	}

	public double ThicknessM
	{
		[CompilerGenerated]
		get
		{
			return edsmuR8xntM;
		}
		[CompilerGenerated]
		set
		{
			edsmuR8xntM = value;
		}
	}

	public int UsageCount
	{
		[CompilerGenerated]
		get
		{
			return pNxmuJTMMkQ;
		}
		[CompilerGenerated]
		set
		{
			pNxmuJTMMkQ = value;
		}
	}

	public string RobotThicknessName
	{
		get
		{
			return wJtmu3nOJwO;
		}
		set
		{
			wJtmu3nOJwO = value;
			EO6muTBPBcs("RobotThicknessName");
		}
	}

	public string Status
	{
		get
		{
			return hdsmuZkt7DZ;
		}
		set
		{
			hdsmuZkt7DZ = value;
			EO6muTBPBcs("Status");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void EO6muTBPBcs([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool viWaXv6GyTOqlDT2jEOZ()
	{
		return aRnQUf6GIpoOAFdZMQ0Q == null;
	}
}
