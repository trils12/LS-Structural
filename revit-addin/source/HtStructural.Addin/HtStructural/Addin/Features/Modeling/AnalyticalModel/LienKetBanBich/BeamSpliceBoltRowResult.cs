using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public sealed class BeamSpliceBoltRowResult : INotifyPropertyChanged
{
	private int csexPpjxAj8;

	private string ybJxPtPRt7E = "";

	private double XSsxPzYWA0L;

	private double IpaxRVCkTgH;

	private double QGcxRnTld6u;

	private double yWTxRsCB7CJ;

	private double MfsxRH7o7p3;

	private double JCFxRUHM3rF;

	private BeamSpliceCheckState GBwxRLMB0sl;

	private bool rojxRCaQeS3;

	private double fnRxRiVL6bg;

	[CompilerGenerated]
	private double hydxReqh2Ll;

	[CompilerGenerated]
	private bool xg3xRl17YUf;

	private static object jYqDbY6lW8OYQLWdqmRW;

	public int RowIndex
	{
		get
		{
			return csexPpjxAj8;
		}
		set
		{
			csexPpjxAj8 = value;
			uvtxPdQOyoj("RowIndex");
		}
	}

	public string PositionName
	{
		get
		{
			return ybJxPtPRt7E;
		}
		set
		{
			ybJxPtPRt7E = value;
			uvtxPdQOyoj("PositionName");
		}
	}

	public double DistYMm
	{
		get
		{
			return XSsxPzYWA0L;
		}
		set
		{
			XSsxPzYWA0L = value;
			uvtxPdQOyoj("DistYMm");
		}
	}

	public double TensionForceKn
	{
		get
		{
			return IpaxRVCkTgH;
		}
		set
		{
			IpaxRVCkTgH = value;
			uvtxPdQOyoj("TensionForceKn");
		}
	}

	public double TensionCapacityKn
	{
		get
		{
			return QGcxRnTld6u;
		}
		set
		{
			QGcxRnTld6u = value;
			uvtxPdQOyoj("TensionCapacityKn");
		}
	}

	public double ShearForceKn
	{
		get
		{
			return yWTxRsCB7CJ;
		}
		set
		{
			yWTxRsCB7CJ = value;
			uvtxPdQOyoj("ShearForceKn");
		}
	}

	public double ShearCapacityKn
	{
		get
		{
			return MfsxRH7o7p3;
		}
		set
		{
			MfsxRH7o7p3 = value;
			uvtxPdQOyoj("ShearCapacityKn");
		}
	}

	public double CombinedRatio
	{
		get
		{
			return JCFxRUHM3rF;
		}
		set
		{
			JCFxRUHM3rF = value;
			uvtxPdQOyoj("CombinedRatio");
		}
	}

	public string CombinedRatioText => $"{JCFxRUHM3rF:F3}";

	public BeamSpliceCheckState State
	{
		get
		{
			return GBwxRLMB0sl;
		}
		set
		{
			GBwxRLMB0sl = value;
			uvtxPdQOyoj("State");
		}
	}

	public string StateText
	{
		get
		{
			if (GBwxRLMB0sl != BeamSpliceCheckState.Pass)
			{
				return "FAIL";
			}
			return "PASS";
		}
	}

	public bool IsGoverning
	{
		get
		{
			return rojxRCaQeS3;
		}
		set
		{
			rojxRCaQeS3 = value;
			uvtxPdQOyoj("IsGoverning");
		}
	}

	public double CoordYMm
	{
		get
		{
			return fnRxRiVL6bg;
		}
		set
		{
			fnRxRiVL6bg = value;
			uvtxPdQOyoj("CoordYMm");
		}
	}

	public double YModel
	{
		[CompilerGenerated]
		get
		{
			return hydxReqh2Ll;
		}
		[CompilerGenerated]
		set
		{
			hydxReqh2Ll = value;
		}
	}

	public bool IsOuterFlange
	{
		[CompilerGenerated]
		get
		{
			return xg3xRl17YUf;
		}
		[CompilerGenerated]
		set
		{
			xg3xRl17YUf = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void uvtxPdQOyoj([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool XXg9g66l8nI8cudnfuu5()
	{
		return jYqDbY6lW8OYQLWdqmRW == null;
	}
}
