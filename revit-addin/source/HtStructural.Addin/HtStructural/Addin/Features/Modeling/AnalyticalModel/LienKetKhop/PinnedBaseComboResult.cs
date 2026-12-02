using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBaseComboResult
{
	[CompilerGenerated]
	private string uHGxW4hM9cQ = "CT1";

	[CompilerGenerated]
	private string z7dxWotbQCA = "Base";

	[CompilerGenerated]
	private string nh6xWkSQm99 = "0.00";

	[CompilerGenerated]
	private string seUxWATS4N6 = "";

	[CompilerGenerated]
	private string kn2xWFXkU8o = "";

	[CompilerGenerated]
	private string e8FxWYDDCCb;

	[CompilerGenerated]
	private double FjBxWdRBdet;

	[CompilerGenerated]
	private double EvmxWpckv4w;

	[CompilerGenerated]
	private double SkaxWtX0eif;

	[CompilerGenerated]
	private double WdPxWzGaLKI;

	[CompilerGenerated]
	private double UnNx8VARdoE;

	[CompilerGenerated]
	private double FVGx8nMNQiQ;

	[CompilerGenerated]
	private double GmHx8salFRf;

	[CompilerGenerated]
	private double qScx8HBHAvK;

	[CompilerGenerated]
	private double DCOx8UqSB2S;

	[CompilerGenerated]
	private double PTax8Lbpw3S;

	[CompilerGenerated]
	private double B2vx8CwgeXh;

	[CompilerGenerated]
	private double h4wx8ij8neN;

	[CompilerGenerated]
	private double y2Px8edta25;

	[CompilerGenerated]
	private double VVfx8licuX3;

	[CompilerGenerated]
	private double qPlx8MOZxbJ;

	[CompilerGenerated]
	private double SRix89TiImW;

	[CompilerGenerated]
	private double XIyx8xBrIuy;

	[CompilerGenerated]
	private bool Epjx8mCHY9Z;

	[CompilerGenerated]
	private readonly Dictionary<string, double> m7qx8jnDT0t = new Dictionary<string, double>();

	internal static object EnZc8L6N05OXMliSWrHv;

	public string ColumnName
	{
		[CompilerGenerated]
		get
		{
			return uHGxW4hM9cQ;
		}
		[CompilerGenerated]
		set
		{
			uHGxW4hM9cQ = value;
		}
	}

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return z7dxWotbQCA;
		}
		[CompilerGenerated]
		set
		{
			z7dxWotbQCA = value;
		}
	}

	public string Location
	{
		[CompilerGenerated]
		get
		{
			return nh6xWkSQm99;
		}
		[CompilerGenerated]
		set
		{
			nh6xWkSQm99 = value;
		}
	}

	public string SectionText
	{
		[CompilerGenerated]
		get
		{
			return seUxWATS4N6;
		}
		[CompilerGenerated]
		set
		{
			seUxWATS4N6 = value;
		}
	}

	public string PlateText
	{
		[CompilerGenerated]
		get
		{
			return kn2xWFXkU8o;
		}
		[CompilerGenerated]
		set
		{
			kn2xWFXkU8o = value;
		}
	}

	public string ComboName
	{
		[CompilerGenerated]
		get
		{
			return e8FxWYDDCCb;
		}
		[CompilerGenerated]
		set
		{
			e8FxWYDDCCb = value;
		}
	}

	public double AxialKn
	{
		[CompilerGenerated]
		get
		{
			return FjBxWdRBdet;
		}
		[CompilerGenerated]
		set
		{
			FjBxWdRBdet = value;
		}
	}

	public double ShearXKn
	{
		[CompilerGenerated]
		get
		{
			return EvmxWpckv4w;
		}
		[CompilerGenerated]
		set
		{
			EvmxWpckv4w = value;
		}
	}

	public double ShearYKn
	{
		[CompilerGenerated]
		get
		{
			return SkaxWtX0eif;
		}
		[CompilerGenerated]
		set
		{
			SkaxWtX0eif = value;
		}
	}

	public double ShearKn
	{
		[CompilerGenerated]
		get
		{
			return WdPxWzGaLKI;
		}
		[CompilerGenerated]
		set
		{
			WdPxWzGaLKI = value;
		}
	}

	public double MomentXKnm
	{
		[CompilerGenerated]
		get
		{
			return UnNx8VARdoE;
		}
		[CompilerGenerated]
		set
		{
			UnNx8VARdoE = value;
		}
	}

	public double MomentYKnm
	{
		[CompilerGenerated]
		get
		{
			return FVGx8nMNQiQ;
		}
		[CompilerGenerated]
		set
		{
			FVGx8nMNQiQ = value;
		}
	}

	public double BoltTensionKn
	{
		[CompilerGenerated]
		get
		{
			return GmHx8salFRf;
		}
		[CompilerGenerated]
		set
		{
			GmHx8salFRf = value;
		}
	}

	public double BoltRatio
	{
		[CompilerGenerated]
		get
		{
			return qScx8HBHAvK;
		}
		[CompilerGenerated]
		set
		{
			qScx8HBHAvK = value;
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

	public double QMaxMpa
	{
		[CompilerGenerated]
		get
		{
			return DCOx8UqSB2S;
		}
		[CompilerGenerated]
		set
		{
			DCOx8UqSB2S = value;
		}
	}

	public double QMinMpa
	{
		[CompilerGenerated]
		get
		{
			return PTax8Lbpw3S;
		}
		[CompilerGenerated]
		set
		{
			PTax8Lbpw3S = value;
		}
	}

	public double BearingRatio
	{
		[CompilerGenerated]
		get
		{
			return B2vx8CwgeXh;
		}
		[CompilerGenerated]
		set
		{
			B2vx8CwgeXh = value;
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

	public double MaxMomentNmm
	{
		[CompilerGenerated]
		get
		{
			return h4wx8ij8neN;
		}
		[CompilerGenerated]
		set
		{
			h4wx8ij8neN = value;
		}
	}

	public double TReqMm
	{
		[CompilerGenerated]
		get
		{
			return y2Px8edta25;
		}
		[CompilerGenerated]
		set
		{
			y2Px8edta25 = value;
		}
	}

	public double PlateRatio
	{
		[CompilerGenerated]
		get
		{
			return VVfx8licuX3;
		}
		[CompilerGenerated]
		set
		{
			VVfx8licuX3 = value;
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

	public double ShearTransferRatio
	{
		[CompilerGenerated]
		get
		{
			return qPlx8MOZxbJ;
		}
		[CompilerGenerated]
		set
		{
			qPlx8MOZxbJ = value;
		}
	}

	public string ShearStateText
	{
		get
		{
			if (!(ShearTransferRatio > 1.0))
			{
				return "OK";
			}
			return "FAIL";
		}
	}

	public string ShearTransferRatioText => $"{ShearTransferRatio:F3}";

	public double FlangeWeldRatio
	{
		[CompilerGenerated]
		get
		{
			return SRix89TiImW;
		}
		[CompilerGenerated]
		set
		{
			SRix89TiImW = value;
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
			return XIyx8xBrIuy;
		}
		[CompilerGenerated]
		set
		{
			XIyx8xBrIuy = value;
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

	public bool IsPartialContact
	{
		[CompilerGenerated]
		get
		{
			return Epjx8mCHY9Z;
		}
		[CompilerGenerated]
		set
		{
			Epjx8mCHY9Z = value;
		}
	}

	public Dictionary<string, double> Ratios
	{
		[CompilerGenerated]
		get
		{
			return m7qx8jnDT0t;
		}
	}

	public double MaxRatio
	{
		get
		{
			if (Ratios.Count == 0)
			{
				return 0.0;
			}
			return Ratios.Values.Max();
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
		get
		{
			if (!IsPartialContact)
			{
				return "Toan phan";
			}
			return "Mot phan";
		}
	}

	public double mToxWEwYPpi(string string_6)
	{
		if (!Ratios.TryGetValue(string_6, out var value))
		{
			return 0.0;
		}
		return value;
	}

	internal static bool gZx9N66N2IjD06Ho0c2e()
	{
		return EnZc8L6N05OXMliSWrHv == null;
	}
}
