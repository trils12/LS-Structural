using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class StairRebarScheduleRow
{
	[CompilerGenerated]
	private string tfDctZSmsTE = "CT1";

	[CompilerGenerated]
	private int ntuctPYBiVd;

	[CompilerGenerated]
	private string GBbctRoPqnV = "HT_01";

	[CompilerGenerated]
	private List<int> AgZctJhQTA0 = new List<int>();

	[CompilerGenerated]
	private int wwCctDGH2dD;

	[CompilerGenerated]
	private int IAHctb8Modj = 10;

	[CompilerGenerated]
	private int vAictvluCww = 1000;

	[CompilerGenerated]
	private int GWIctB0N2SS = 1;

	[CompilerGenerated]
	private int BRoctGeOVRC = 1;

	[CompilerGenerated]
	private string pskcth3dQEF = string.Empty;

	[CompilerGenerated]
	private List<StairPlanPoint> aHvctw0mEPu = new List<StairPlanPoint>();

	private static object NldTQerL8cw7RvQJuL2T;

	public string ComponentName
	{
		[CompilerGenerated]
		get
		{
			return tfDctZSmsTE;
		}
		[CompilerGenerated]
		set
		{
			tfDctZSmsTE = value;
		}
	}

	public int Mark
	{
		[CompilerGenerated]
		get
		{
			return ntuctPYBiVd;
		}
		[CompilerGenerated]
		set
		{
			ntuctPYBiVd = value;
		}
	}

	public string ShapeBlockName
	{
		[CompilerGenerated]
		get
		{
			return GBbctRoPqnV;
		}
		[CompilerGenerated]
		set
		{
			GBbctRoPqnV = value;
		}
	}

	public List<int> SegmentLengthsMm
	{
		[CompilerGenerated]
		get
		{
			return AgZctJhQTA0;
		}
		[CompilerGenerated]
		set
		{
			AgZctJhQTA0 = value;
		}
	}

	public int AngleDeg
	{
		[CompilerGenerated]
		get
		{
			return wwCctDGH2dD;
		}
		[CompilerGenerated]
		set
		{
			wwCctDGH2dD = value;
		}
	}

	public int DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return IAHctb8Modj;
		}
		[CompilerGenerated]
		set
		{
			IAHctb8Modj = value;
		}
	}

	public int LengthPerBarMm
	{
		[CompilerGenerated]
		get
		{
			return vAictvluCww;
		}
		[CompilerGenerated]
		set
		{
			vAictvluCww = value;
		}
	}

	public int CountPerComponent
	{
		[CompilerGenerated]
		get
		{
			return GWIctB0N2SS;
		}
		[CompilerGenerated]
		set
		{
			GWIctB0N2SS = value;
		}
	}

	public int ComponentCount
	{
		[CompilerGenerated]
		get
		{
			return BRoctGeOVRC;
		}
		[CompilerGenerated]
		set
		{
			BRoctGeOVRC = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return pskcth3dQEF;
		}
		[CompilerGenerated]
		set
		{
			pskcth3dQEF = value;
		}
	}

	public List<StairPlanPoint> PreviewPoints
	{
		[CompilerGenerated]
		get
		{
			return aHvctw0mEPu;
		}
		[CompilerGenerated]
		set
		{
			aHvctw0mEPu = value;
		}
	}

	public int TotalCount => CountPerComponent * ComponentCount;

	public double TotalLengthM => Math.Round((double)LengthPerBarMm * (double)TotalCount / 1000.0, 2);

	public double TotalWeightKg => Math.Round(TotalLengthM * (double)DiameterMm * (double)DiameterMm * 0.006165, 2);

	internal static bool LNikSGrL5WeCopeyqYhZ()
	{
		return NldTQerL8cw7RvQJuL2T == null;
	}
}
