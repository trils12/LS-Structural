using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WallDetailing;

public class WallStory : ObservableObject
{
	[CompilerGenerated]
	private int qmhng3QF1kd;

	[CompilerGenerated]
	private string TxJngZlFM7g;

	[CompilerGenerated]
	private Element c8AngP83y9r;

	[CompilerGenerated]
	private XYZ HslngRpLLSD;

	[CompilerGenerated]
	private XYZ x1xngJofCfO;

	[CompilerGenerated]
	private double SJvngDVYUfp;

	[CompilerGenerated]
	private double TwNngbh0jys;

	[CompilerGenerated]
	private double xsvngvl5aKO;

	[CompilerGenerated]
	private double tb3ngByKxfY;

	[CompilerGenerated]
	private double HuCngGZfBCZ;

	[CompilerGenerated]
	private double LyCnghTZERe;

	[CompilerGenerated]
	private double Xfsngw5Agrg;

	[CompilerGenerated]
	private double e5BngQ2dZXF;

	internal static object gbDNfQhpQm1Y6b87xODW;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return qmhng3QF1kd;
		}
		[CompilerGenerated]
		set
		{
			qmhng3QF1kd = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return TxJngZlFM7g;
		}
		[CompilerGenerated]
		set
		{
			TxJngZlFM7g = value;
		}
	}

	public Element WallElement
	{
		[CompilerGenerated]
		get
		{
			return c8AngP83y9r;
		}
		[CompilerGenerated]
		set
		{
			c8AngP83y9r = value;
		}
	}

	public XYZ BasePoint
	{
		[CompilerGenerated]
		get
		{
			return HslngRpLLSD;
		}
		[CompilerGenerated]
		set
		{
			HslngRpLLSD = value;
		}
	}

	public XYZ TopPoint
	{
		[CompilerGenerated]
		get
		{
			return x1xngJofCfO;
		}
		[CompilerGenerated]
		set
		{
			x1xngJofCfO = value;
		}
	}

	public double SectionB
	{
		[CompilerGenerated]
		get
		{
			return SJvngDVYUfp;
		}
		[CompilerGenerated]
		set
		{
			SJvngDVYUfp = value;
		}
	}

	public double SectionH
	{
		[CompilerGenerated]
		get
		{
			return TwNngbh0jys;
		}
		[CompilerGenerated]
		set
		{
			TwNngbh0jys = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return xsvngvl5aKO;
		}
		[CompilerGenerated]
		set
		{
			xsvngvl5aKO = value;
		}
	}

	public double BeamDepthTop
	{
		[CompilerGenerated]
		get
		{
			return tb3ngByKxfY;
		}
		[CompilerGenerated]
		set
		{
			tb3ngByKxfY = value;
		}
	}

	public double BeamDepthBottom
	{
		[CompilerGenerated]
		get
		{
			return HuCngGZfBCZ;
		}
		[CompilerGenerated]
		set
		{
			HuCngGZfBCZ = value;
		}
	}

	public double ClearHeight => Height - BeamDepthTop;

	public double DrawY
	{
		[CompilerGenerated]
		get
		{
			return LyCnghTZERe;
		}
		[CompilerGenerated]
		set
		{
			LyCnghTZERe = value;
		}
	}

	public double DrawHeight
	{
		[CompilerGenerated]
		get
		{
			return Xfsngw5Agrg;
		}
		[CompilerGenerated]
		set
		{
			Xfsngw5Agrg = value;
		}
	}

	public double DrawSectionY
	{
		[CompilerGenerated]
		get
		{
			return e5BngQ2dZXF;
		}
		[CompilerGenerated]
		set
		{
			e5BngQ2dZXF = value;
		}
	}

	internal static bool N59Zfmhp6EJFhmfv8CIO()
	{
		return gbDNfQhpQm1Y6b87xODW == null;
	}
}
