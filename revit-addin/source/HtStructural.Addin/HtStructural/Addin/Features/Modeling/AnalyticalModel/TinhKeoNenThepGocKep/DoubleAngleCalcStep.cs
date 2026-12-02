using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public sealed class DoubleAngleCalcStep
{
	[CompilerGenerated]
	private string gXPMYNlHILv = string.Empty;

	[CompilerGenerated]
	private string AE8MYc1QjKF = string.Empty;

	[CompilerGenerated]
	private string IbbMYT1ChPA = string.Empty;

	[CompilerGenerated]
	private string Lf7MY3wK8Sx = string.Empty;

	[CompilerGenerated]
	private string nVAMYZEQ0pM = string.Empty;

	[CompilerGenerated]
	private string Q5MMYPTAY2o = string.Empty;

	[CompilerGenerated]
	private DoubleAngleTrussCheckState RkaMYR02ODH;

	[CompilerGenerated]
	private string NfnMYJO0bq6 = string.Empty;

	internal static object xCwMG6Q4Xnp27vbpIPfY;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return gXPMYNlHILv;
		}
		[CompilerGenerated]
		set
		{
			gXPMYNlHILv = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return AE8MYc1QjKF;
		}
		[CompilerGenerated]
		set
		{
			AE8MYc1QjKF = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return IbbMYT1ChPA;
		}
		[CompilerGenerated]
		set
		{
			IbbMYT1ChPA = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return Lf7MY3wK8Sx;
		}
		[CompilerGenerated]
		set
		{
			Lf7MY3wK8Sx = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return nVAMYZEQ0pM;
		}
		[CompilerGenerated]
		set
		{
			nVAMYZEQ0pM = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return Q5MMYPTAY2o;
		}
		[CompilerGenerated]
		set
		{
			Q5MMYPTAY2o = value;
		}
	}

	public DoubleAngleTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return RkaMYR02ODH;
		}
		[CompilerGenerated]
		set
		{
			RkaMYR02ODH = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return NfnMYJO0bq6;
		}
		[CompilerGenerated]
		set
		{
			NfnMYJO0bq6 = value;
		}
	}

	public string StateBadgeText => State switch
	{
		DoubleAngleTrussCheckState.Fail => "KHÔNG ĐẠT", 
		DoubleAngleTrussCheckState.Pass => "ĐẠT", 
		_ => "MIỄN KIỂM TRA", 
	};

	internal static bool GuNVxTQ40Ne8yE0LKKNu()
	{
		return xCwMG6Q4Xnp27vbpIPfY == null;
	}
}
