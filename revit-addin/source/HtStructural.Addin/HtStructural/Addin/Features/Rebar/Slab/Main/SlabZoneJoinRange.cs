using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public class SlabZoneJoinRange
{
	[CompilerGenerated]
	private bool X0Pn8JsQ0iu;

	[CompilerGenerated]
	private double PACn8DOg61Q;

	[CompilerGenerated]
	private double PHvn8bIhmVY;

	[CompilerGenerated]
	private double oGqn8vS5XaF;

	[CompilerGenerated]
	private double CnMn8BOJUrv;

	[CompilerGenerated]
	private double daGn8GyEGUC;

	[CompilerGenerated]
	private double OnRn8hqrurV;

	internal static object IApk0YhYAICJPpcVJO6e;

	public bool ForX
	{
		[CompilerGenerated]
		get
		{
			return X0Pn8JsQ0iu;
		}
		[CompilerGenerated]
		set
		{
			X0Pn8JsQ0iu = value;
		}
	}

	public double TargetCoordMin
	{
		[CompilerGenerated]
		get
		{
			return PACn8DOg61Q;
		}
		[CompilerGenerated]
		set
		{
			PACn8DOg61Q = value;
		}
	}

	public double TargetCoordMax
	{
		[CompilerGenerated]
		get
		{
			return PHvn8bIhmVY;
		}
		[CompilerGenerated]
		set
		{
			PHvn8bIhmVY = value;
		}
	}

	public double TargetStart
	{
		[CompilerGenerated]
		get
		{
			return oGqn8vS5XaF;
		}
		[CompilerGenerated]
		set
		{
			oGqn8vS5XaF = value;
		}
	}

	public double TargetEnd
	{
		[CompilerGenerated]
		get
		{
			return CnMn8BOJUrv;
		}
		[CompilerGenerated]
		set
		{
			CnMn8BOJUrv = value;
		}
	}

	public double SourceStart
	{
		[CompilerGenerated]
		get
		{
			return daGn8GyEGUC;
		}
		[CompilerGenerated]
		set
		{
			daGn8GyEGUC = value;
		}
	}

	public double SourceEnd
	{
		[CompilerGenerated]
		get
		{
			return OnRn8hqrurV;
		}
		[CompilerGenerated]
		set
		{
			OnRn8hqrurV = value;
		}
	}

	public string H8gn8RV1aQr()
	{
		string value = ((!ForX) ? "Y" : "X");
		return $"[{value}] dich({TargetCoordMin:F0}..{TargetCoordMax:F0}) {TargetStart:F0}..{TargetEnd:F0} -> {SourceStart:F0}..{SourceEnd:F0}";
	}

	internal static bool T7MkLJhYFuV00msLt3Dq()
	{
		return IApk0YhYAICJPpcVJO6e == null;
	}
}
