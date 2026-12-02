using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseComboResult
{
	[CompilerGenerated]
	private string FKdxfsfX5gE = "C1";

	[CompilerGenerated]
	private string ylixfHhMw4E = "Base";

	[CompilerGenerated]
	private string BwUxfULVU36 = "0.00";

	[CompilerGenerated]
	private string BVhxfL1KR3v = "";

	[CompilerGenerated]
	private string QV9xfCbB3RK = "";

	[CompilerGenerated]
	private string EglxfiyZj7s = "";

	[CompilerGenerated]
	private double LRoxfebdTFZ;

	[CompilerGenerated]
	private double IjRxflWZEHM;

	[CompilerGenerated]
	private double adCxfM3UecC;

	[CompilerGenerated]
	private double zUUxf9KZ6r2;

	[CompilerGenerated]
	private double iSXxfxuHokb;

	[CompilerGenerated]
	private double iaKxfmrRohs;

	[CompilerGenerated]
	private double hcqxfjNA3T5;

	[CompilerGenerated]
	private double SkbxfNg2f0d;

	[CompilerGenerated]
	private double XBFxfcjE3Na;

	[CompilerGenerated]
	private double YhuxfTfgPRB;

	[CompilerGenerated]
	private double ngQxf33MG7J;

	[CompilerGenerated]
	private double wktxfZQEX07;

	[CompilerGenerated]
	private string BiIxfPlP2Nv = "Toàn phần";

	private static object sLebLm6jH16QuVl2dx9b;

	public string ColumnName
	{
		[CompilerGenerated]
		get
		{
			return FKdxfsfX5gE;
		}
		[CompilerGenerated]
		set
		{
			FKdxfsfX5gE = value;
		}
	}

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return ylixfHhMw4E;
		}
		[CompilerGenerated]
		set
		{
			ylixfHhMw4E = value;
		}
	}

	public string Location
	{
		[CompilerGenerated]
		get
		{
			return BwUxfULVU36;
		}
		[CompilerGenerated]
		set
		{
			BwUxfULVU36 = value;
		}
	}

	public string SectionText
	{
		[CompilerGenerated]
		get
		{
			return BVhxfL1KR3v;
		}
		[CompilerGenerated]
		set
		{
			BVhxfL1KR3v = value;
		}
	}

	public string PlateText
	{
		[CompilerGenerated]
		get
		{
			return QV9xfCbB3RK;
		}
		[CompilerGenerated]
		set
		{
			QV9xfCbB3RK = value;
		}
	}

	public string ComboName
	{
		[CompilerGenerated]
		get
		{
			return EglxfiyZj7s;
		}
		[CompilerGenerated]
		set
		{
			EglxfiyZj7s = value;
		}
	}

	public double AxialKn
	{
		[CompilerGenerated]
		get
		{
			return LRoxfebdTFZ;
		}
		[CompilerGenerated]
		set
		{
			LRoxfebdTFZ = value;
		}
	}

	public double ShearKn
	{
		[CompilerGenerated]
		get
		{
			return IjRxflWZEHM;
		}
		[CompilerGenerated]
		set
		{
			IjRxflWZEHM = value;
		}
	}

	public double MomentXKnm
	{
		[CompilerGenerated]
		get
		{
			return adCxfM3UecC;
		}
		[CompilerGenerated]
		set
		{
			adCxfM3UecC = value;
		}
	}

	public double BoltTensionKn
	{
		[CompilerGenerated]
		get
		{
			return zUUxf9KZ6r2;
		}
		[CompilerGenerated]
		set
		{
			zUUxf9KZ6r2 = value;
		}
	}

	public double BoltRatio
	{
		[CompilerGenerated]
		get
		{
			return iSXxfxuHokb;
		}
		[CompilerGenerated]
		set
		{
			iSXxfxuHokb = value;
		}
	}

	public string BoltStateText
	{
		get
		{
			if (!(BoltRatio > 1.0))
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string BoltRatioText => $"{BoltRatio:F3}";

	public double BearingStressMpa
	{
		[CompilerGenerated]
		get
		{
			return iaKxfmrRohs;
		}
		[CompilerGenerated]
		set
		{
			iaKxfmrRohs = value;
		}
	}

	public double BearingRatio
	{
		[CompilerGenerated]
		get
		{
			return hcqxfjNA3T5;
		}
		[CompilerGenerated]
		set
		{
			hcqxfjNA3T5 = value;
		}
	}

	public string BearingStateText
	{
		get
		{
			if (!(BearingRatio > 1.0))
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string BearingRatioText => $"{BearingRatio:F3}";

	public double PlateRatio
	{
		[CompilerGenerated]
		get
		{
			return SkbxfNg2f0d;
		}
		[CompilerGenerated]
		set
		{
			SkbxfNg2f0d = value;
		}
	}

	public string PlateStateText
	{
		get
		{
			if (!(PlateRatio > 1.0))
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string PlateRatioText => $"{PlateRatio:F3}";

	public double ShearRatio
	{
		[CompilerGenerated]
		get
		{
			return XBFxfcjE3Na;
		}
		[CompilerGenerated]
		set
		{
			XBFxfcjE3Na = value;
		}
	}

	public string ShearStateText
	{
		get
		{
			if (!(ShearRatio > 1.0))
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string ShearRatioText => $"{ShearRatio:F3}";

	public double FlangeWeldRatio
	{
		[CompilerGenerated]
		get
		{
			return YhuxfTfgPRB;
		}
		[CompilerGenerated]
		set
		{
			YhuxfTfgPRB = value;
		}
	}

	public string FlangeWeldStateText
	{
		get
		{
			if (!(FlangeWeldRatio > 1.0))
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string FlangeWeldRatioText => $"{FlangeWeldRatio:F3}";

	public double WebWeldRatio
	{
		[CompilerGenerated]
		get
		{
			return ngQxf33MG7J;
		}
		[CompilerGenerated]
		set
		{
			ngQxf33MG7J = value;
		}
	}

	public string WebWeldStateText
	{
		get
		{
			if (!(WebWeldRatio > 1.0))
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string WebWeldRatioText => $"{WebWeldRatio:F3}";

	public double MaxRatio
	{
		[CompilerGenerated]
		get
		{
			return wktxfZQEX07;
		}
		[CompilerGenerated]
		set
		{
			wktxfZQEX07 = value;
		}
	}

	public string MaxRatioText => $"{MaxRatio:F3}";

	public string StateText
	{
		get
		{
			if (!(MaxRatio > 1.0))
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string ContactText
	{
		[CompilerGenerated]
		get
		{
			return BiIxfPlP2Nv;
		}
		[CompilerGenerated]
		set
		{
			BiIxfPlP2Nv = value;
		}
	}

	internal static bool chn4Pr6jUAmYm6GZr1PU()
	{
		return sLebLm6jH16QuVl2dx9b == null;
	}
}
