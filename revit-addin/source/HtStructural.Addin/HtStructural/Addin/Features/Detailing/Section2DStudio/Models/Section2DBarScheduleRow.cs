using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class Section2DBarScheduleRow
{
	[CompilerGenerated]
	private string sWTCbaUOZRZ = "";

	[CompilerGenerated]
	private string IhPCbKk3B02 = "";

	[CompilerGenerated]
	private string Kw8CbENkPO8 = "";

	[CompilerGenerated]
	private int tJHCb4GShsD;

	[CompilerGenerated]
	private string AcYCboV5iAD = "";

	[CompilerGenerated]
	private string PJSCbkdgGBW = "STRAIGHT";

	[CompilerGenerated]
	private int VBhCbAvidIG;

	[CompilerGenerated]
	private double lXLCbFkvUUu;

	[CompilerGenerated]
	private double JvhCbYHbEfP;

	[CompilerGenerated]
	private double qM2Cbdwq9fM;

	[CompilerGenerated]
	private double o7HCbphskgt;

	[CompilerGenerated]
	private int R9GCbtA8nrA;

	[CompilerGenerated]
	private int tuWCbzxGWa8;

	private static object MlilZ7w4Z5iL0ZuKrd5c;

	public string ElementMark
	{
		[CompilerGenerated]
		get
		{
			return sWTCbaUOZRZ;
		}
		[CompilerGenerated]
		set
		{
			sWTCbaUOZRZ = value;
		}
	}

	public string CategoryDisplay
	{
		[CompilerGenerated]
		get
		{
			return IhPCbKk3B02;
		}
		[CompilerGenerated]
		set
		{
			IhPCbKk3B02 = value;
		}
	}

	public string SectionSize
	{
		[CompilerGenerated]
		get
		{
			return Kw8CbENkPO8;
		}
		[CompilerGenerated]
		set
		{
			Kw8CbENkPO8 = value;
		}
	}

	public int BarPos
	{
		[CompilerGenerated]
		get
		{
			return tJHCb4GShsD;
		}
		[CompilerGenerated]
		set
		{
			tJHCb4GShsD = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return AcYCboV5iAD;
		}
		[CompilerGenerated]
		set
		{
			AcYCboV5iAD = value;
		}
	}

	public string ShapeCode
	{
		[CompilerGenerated]
		get
		{
			return PJSCbkdgGBW;
		}
		[CompilerGenerated]
		set
		{
			PJSCbkdgGBW = value;
		}
	}

	public int DiaMm
	{
		[CompilerGenerated]
		get
		{
			return VBhCbAvidIG;
		}
		[CompilerGenerated]
		set
		{
			VBhCbAvidIG = value;
		}
	}

	public double DimA_Mm
	{
		[CompilerGenerated]
		get
		{
			return lXLCbFkvUUu;
		}
		[CompilerGenerated]
		set
		{
			lXLCbFkvUUu = value;
		}
	}

	public double DimB_Mm
	{
		[CompilerGenerated]
		get
		{
			return JvhCbYHbEfP;
		}
		[CompilerGenerated]
		set
		{
			JvhCbYHbEfP = value;
		}
	}

	public double DimC_Mm
	{
		[CompilerGenerated]
		get
		{
			return qM2Cbdwq9fM;
		}
		[CompilerGenerated]
		set
		{
			qM2Cbdwq9fM = value;
		}
	}

	public double LengthOneMm
	{
		[CompilerGenerated]
		get
		{
			return o7HCbphskgt;
		}
		[CompilerGenerated]
		set
		{
			o7HCbphskgt = value;
		}
	}

	public int BarsPerElement
	{
		[CompilerGenerated]
		get
		{
			return R9GCbtA8nrA;
		}
		[CompilerGenerated]
		set
		{
			R9GCbtA8nrA = value;
		}
	}

	public int ElementCount
	{
		[CompilerGenerated]
		get
		{
			return tuWCbzxGWa8;
		}
		[CompilerGenerated]
		set
		{
			tuWCbzxGWa8 = value;
		}
	}

	public int TotalBars => BarsPerElement * ElementCount;

	public double TotalLengthM => Math.Round((double)TotalBars * LengthOneMm / 1000.0, 2);

	public double UnitWeightKgPerM => Math.Round(0.006165 * (double)DiaMm * (double)DiaMm, 3);

	public double TotalWeightKg => Math.Round(TotalLengthM * UnitWeightKgPerM, 2);

	internal static bool ca9pf2w4PleD98vAfppT()
	{
		return MlilZ7w4Z5iL0ZuKrd5c == null;
	}
}
