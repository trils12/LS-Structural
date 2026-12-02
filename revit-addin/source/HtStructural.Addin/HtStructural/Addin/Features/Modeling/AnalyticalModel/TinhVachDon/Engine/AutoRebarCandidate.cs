using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public sealed class AutoRebarCandidate
{
	[CompilerGenerated]
	private double TDCNlAeN7Ap;

	[CompilerGenerated]
	private int CmkNlFuVFHM;

	[CompilerGenerated]
	private int D2INlYNvnh2;

	[CompilerGenerated]
	private double ExoNldkvyIS;

	[CompilerGenerated]
	private int AXbNlpAOxh3;

	[CompilerGenerated]
	private double c7KNltZEUKA;

	[CompilerGenerated]
	private int HdkNlz6f4Fu;

	internal static object i8dX9g6g6JIx7tc2EjTw;

	public double DiaPerimeter
	{
		[CompilerGenerated]
		get
		{
			return TDCNlAeN7Ap;
		}
		[CompilerGenerated]
		set
		{
			TDCNlAeN7Ap = value;
		}
	}

	public int CountLong
	{
		[CompilerGenerated]
		get
		{
			return CmkNlFuVFHM;
		}
		[CompilerGenerated]
		set
		{
			CmkNlFuVFHM = value;
		}
	}

	public int CountShort
	{
		[CompilerGenerated]
		get
		{
			return D2INlYNvnh2;
		}
		[CompilerGenerated]
		set
		{
			D2INlYNvnh2 = value;
		}
	}

	public double BoundaryDia
	{
		[CompilerGenerated]
		get
		{
			return ExoNldkvyIS;
		}
		[CompilerGenerated]
		set
		{
			ExoNldkvyIS = value;
		}
	}

	public int BoundaryCount
	{
		[CompilerGenerated]
		get
		{
			return AXbNlpAOxh3;
		}
		[CompilerGenerated]
		set
		{
			AXbNlpAOxh3 = value;
		}
	}

	public double DistributedDia
	{
		[CompilerGenerated]
		get
		{
			return c7KNltZEUKA;
		}
		[CompilerGenerated]
		set
		{
			c7KNltZEUKA = value;
		}
	}

	public int DistributedCount
	{
		[CompilerGenerated]
		get
		{
			return HdkNlz6f4Fu;
		}
		[CompilerGenerated]
		set
		{
			HdkNlz6f4Fu = value;
		}
	}

	public double TXJNlkDexp0(bool bool_0)
	{
		if (!bool_0)
		{
			int num = Math.Max(0, DistributedCount);
			return (double)Math.Max(0, BoundaryCount) * Math.PI * BoundaryDia * BoundaryDia / 4.0 + (double)num * Math.PI * DistributedDia * DistributedDia / 4.0;
		}
		return (double)(2 * CountLong + 2 * Math.Max(0, CountShort - 2)) * Math.PI * DiaPerimeter * DiaPerimeter / 4.0;
	}

	public int EstimatedBarCount(bool perimeter)
	{
		if (!perimeter)
		{
			return BoundaryCount + DistributedCount;
		}
		return 2 * CountLong + 2 * Math.Max(0, CountShort - 2);
	}

	internal static bool GAk2DP6grh13wWSYXukj()
	{
		return i8dX9g6g6JIx7tc2EjTw == null;
	}
}
