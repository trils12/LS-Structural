using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairGenerationResult
{
	[CompilerGenerated]
	private int KTyeAkf51YQ;

	[CompilerGenerated]
	private int Nr8eAAJ0VcE;

	[CompilerGenerated]
	private int NO0eAFgI88q;

	[CompilerGenerated]
	private int c1qeAYIO4OG;

	[CompilerGenerated]
	private int TSTeAduiGj8;

	[CompilerGenerated]
	private int GVleApMCTvp;

	[CompilerGenerated]
	private int qCeeAtc13WS;

	[CompilerGenerated]
	private bool BtHeAzAp32Q;

	[CompilerGenerated]
	private double qjVeFVshJIk;

	[CompilerGenerated]
	private double Cg6eFn7rGQ1;

	[CompilerGenerated]
	private double YoueFsFHWHY;

	internal static object g5ekuwQPuvSLTOM3X7x5;

	public int ColumnCount
	{
		[CompilerGenerated]
		get
		{
			return KTyeAkf51YQ;
		}
		[CompilerGenerated]
		set
		{
			KTyeAkf51YQ = value;
		}
	}

	public int BeamCount
	{
		[CompilerGenerated]
		get
		{
			return Nr8eAAJ0VcE;
		}
		[CompilerGenerated]
		set
		{
			Nr8eAAJ0VcE = value;
		}
	}

	public int StringerCount
	{
		[CompilerGenerated]
		get
		{
			return NO0eAFgI88q;
		}
		[CompilerGenerated]
		set
		{
			NO0eAFgI88q = value;
		}
	}

	public int ContinuousStringerGroupCount
	{
		[CompilerGenerated]
		get
		{
			return c1qeAYIO4OG;
		}
		[CompilerGenerated]
		set
		{
			c1qeAYIO4OG = value;
		}
	}

	public int PlateGroupCount
	{
		[CompilerGenerated]
		get
		{
			return TSTeAduiGj8;
		}
		[CompilerGenerated]
		set
		{
			TSTeAduiGj8 = value;
		}
	}

	public int RailingGroupCount
	{
		[CompilerGenerated]
		get
		{
			return GVleApMCTvp;
		}
		[CompilerGenerated]
		set
		{
			GVleApMCTvp = value;
		}
	}

	public int DeletedCount
	{
		[CompilerGenerated]
		get
		{
			return qCeeAtc13WS;
		}
		[CompilerGenerated]
		set
		{
			qCeeAtc13WS = value;
		}
	}

	public bool PlacementUpdated
	{
		[CompilerGenerated]
		get
		{
			return BtHeAzAp32Q;
		}
		[CompilerGenerated]
		set
		{
			BtHeAzAp32Q = value;
		}
	}

	public double OriginXInternal
	{
		[CompilerGenerated]
		get
		{
			return qjVeFVshJIk;
		}
		[CompilerGenerated]
		set
		{
			qjVeFVshJIk = value;
		}
	}

	public double OriginYInternal
	{
		[CompilerGenerated]
		get
		{
			return Cg6eFn7rGQ1;
		}
		[CompilerGenerated]
		set
		{
			Cg6eFn7rGQ1 = value;
		}
	}

	public double RotationRad
	{
		[CompilerGenerated]
		get
		{
			return YoueFsFHWHY;
		}
		[CompilerGenerated]
		set
		{
			YoueFsFHWHY = value;
		}
	}

	public int TotalCreated => ColumnCount + BeamCount + StringerCount + PlateGroupCount + RailingGroupCount;

	internal static bool kVxEj6QP18BUvmZCrkkT()
	{
		return g5ekuwQPuvSLTOM3X7x5 == null;
	}
}
