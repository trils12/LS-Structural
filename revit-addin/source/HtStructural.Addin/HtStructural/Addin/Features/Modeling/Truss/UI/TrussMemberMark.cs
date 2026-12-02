using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public sealed class TrussMemberMark
{
	[CompilerGenerated]
	private string hWNlPyo0Ifv;

	[CompilerGenerated]
	private TrussMemberType YDhlPSMjNdK;

	[CompilerGenerated]
	private string ftMlPWBCuBe;

	[CompilerGenerated]
	private double pnRlP8fn6ay;

	[CompilerGenerated]
	private double bkklP5ETo6H;

	[CompilerGenerated]
	private double BPxlPuEg7KQ;

	[CompilerGenerated]
	private double u4NlP1vjp1r;

	[CompilerGenerated]
	private double BjflP7xf6we;

	[CompilerGenerated]
	private int yFblPOXXSHr;

	[CompilerGenerated]
	private double wyDlPqR0DxP;

	[CompilerGenerated]
	private double eb9lPg8d2Os;

	[CompilerGenerated]
	private List<int> Ki4lPaB7DLN = new List<int>();

	[CompilerGenerated]
	private string M15lPKV1Jlq;

	[CompilerGenerated]
	private bool VwAlPErVTma;

	[CompilerGenerated]
	private int vKylP4JCtUv = 1;

	[CompilerGenerated]
	private double MZdlPoxhvRL;

	internal static object lG0Q2XQhNNhxuwDZk3Di;

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return hWNlPyo0Ifv;
		}
		[CompilerGenerated]
		set
		{
			hWNlPyo0Ifv = value;
		}
	}

	public TrussMemberType Type
	{
		[CompilerGenerated]
		get
		{
			return YDhlPSMjNdK;
		}
		[CompilerGenerated]
		set
		{
			YDhlPSMjNdK = value;
		}
	}

	public string ProfileName
	{
		[CompilerGenerated]
		get
		{
			return ftMlPWBCuBe;
		}
		[CompilerGenerated]
		set
		{
			ftMlPWBCuBe = value;
		}
	}

	public double CutLengthMm
	{
		[CompilerGenerated]
		get
		{
			return pnRlP8fn6ay;
		}
		[CompilerGenerated]
		set
		{
			pnRlP8fn6ay = value;
		}
	}

	public double CutLengthMinMm
	{
		[CompilerGenerated]
		get
		{
			return bkklP5ETo6H;
		}
		[CompilerGenerated]
		set
		{
			bkklP5ETo6H = value;
		}
	}

	public double CutLengthMaxMm
	{
		[CompilerGenerated]
		get
		{
			return BPxlPuEg7KQ;
		}
		[CompilerGenerated]
		set
		{
			BPxlPuEg7KQ = value;
		}
	}

	public double AngleStartDeg
	{
		[CompilerGenerated]
		get
		{
			return u4NlP1vjp1r;
		}
		[CompilerGenerated]
		set
		{
			u4NlP1vjp1r = value;
		}
	}

	public double AngleEndDeg
	{
		[CompilerGenerated]
		get
		{
			return BjflP7xf6we;
		}
		[CompilerGenerated]
		set
		{
			BjflP7xf6we = value;
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return yFblPOXXSHr;
		}
		[CompilerGenerated]
		set
		{
			yFblPOXXSHr = value;
		}
	}

	public double UnitWeightKg
	{
		[CompilerGenerated]
		get
		{
			return wyDlPqR0DxP;
		}
		[CompilerGenerated]
		set
		{
			wyDlPqR0DxP = value;
		}
	}

	public double TotalWeightKg
	{
		[CompilerGenerated]
		get
		{
			return eb9lPg8d2Os;
		}
		[CompilerGenerated]
		set
		{
			eb9lPg8d2Os = value;
		}
	}

	public List<int> MemberIds
	{
		[CompilerGenerated]
		get
		{
			return Ki4lPaB7DLN;
		}
		[CompilerGenerated]
		set
		{
			Ki4lPaB7DLN = value;
		}
	}

	public string GroupKey
	{
		[CompilerGenerated]
		get
		{
			return M15lPKV1Jlq;
		}
		[CompilerGenerated]
		set
		{
			M15lPKV1Jlq = value;
		}
	}

	public bool IsMergedChordRun
	{
		[CompilerGenerated]
		get
		{
			return VwAlPErVTma;
		}
		[CompilerGenerated]
		set
		{
			VwAlPErVTma = value;
		}
	}

	public int SegmentsPerRun
	{
		[CompilerGenerated]
		get
		{
			return vKylP4JCtUv;
		}
		[CompilerGenerated]
		set
		{
			vKylP4JCtUv = value;
		}
	}

	public double FirstAppearXMm
	{
		[CompilerGenerated]
		get
		{
			return MZdlPoxhvRL;
		}
		[CompilerGenerated]
		set
		{
			MZdlPoxhvRL = value;
		}
	}

	public string TypeText => Type switch
	{
		TrussMemberType.VerticalWeb => "Thanh đứng", 
		TrussMemberType.TopChord => "Cánh trên", 
		TrussMemberType.BottomChord => "Cánh dưới", 
		_ => "Thanh xéo", 
	};

	internal static bool iRr2GjQhcgjB2KpFPPeZ()
	{
		return lG0Q2XQhNNhxuwDZk3Di == null;
	}
}
