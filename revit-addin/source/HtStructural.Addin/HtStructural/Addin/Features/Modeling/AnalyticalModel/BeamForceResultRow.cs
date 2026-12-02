using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamForceResultRow
{
	[CompilerGenerated]
	private string NdnNhvdpsQI = string.Empty;

	[CompilerGenerated]
	private string JGcNhBnVUnE = string.Empty;

	[CompilerGenerated]
	private string eulNhG6OuZr = "Story 1";

	[CompilerGenerated]
	private double LMfNhhvWZ01;

	[CompilerGenerated]
	private double svxNhwrHBIg;

	[CompilerGenerated]
	private double SJxNhQdXOES;

	[CompilerGenerated]
	private double iV0Nh6rW1rc;

	[CompilerGenerated]
	private double sDTNhrWuqB5;

	[CompilerGenerated]
	private string ayCNhXNFXlh = "UCOMBO1";

	private static object AkrXgn6kh2dAw49VChHq;

	public string ElementName
	{
		[CompilerGenerated]
		get
		{
			return NdnNhvdpsQI;
		}
		[CompilerGenerated]
		set
		{
			NdnNhvdpsQI = value;
		}
	}

	public string Section
	{
		[CompilerGenerated]
		get
		{
			return JGcNhBnVUnE;
		}
		[CompilerGenerated]
		set
		{
			JGcNhBnVUnE = value;
		}
	}

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return eulNhG6OuZr;
		}
		[CompilerGenerated]
		set
		{
			eulNhG6OuZr = value;
		}
	}

	public double Mleft
	{
		[CompilerGenerated]
		get
		{
			return LMfNhhvWZ01;
		}
		[CompilerGenerated]
		set
		{
			LMfNhhvWZ01 = value;
		}
	}

	public double Mmid
	{
		[CompilerGenerated]
		get
		{
			return svxNhwrHBIg;
		}
		[CompilerGenerated]
		set
		{
			svxNhwrHBIg = value;
		}
	}

	public double Mright
	{
		[CompilerGenerated]
		get
		{
			return SJxNhQdXOES;
		}
		[CompilerGenerated]
		set
		{
			SJxNhQdXOES = value;
		}
	}

	public double Vmax
	{
		[CompilerGenerated]
		get
		{
			return iV0Nh6rW1rc;
		}
		[CompilerGenerated]
		set
		{
			iV0Nh6rW1rc = value;
		}
	}

	public double N
	{
		[CompilerGenerated]
		get
		{
			return sDTNhrWuqB5;
		}
		[CompilerGenerated]
		set
		{
			sDTNhrWuqB5 = value;
		}
	}

	public string GoverningCombo
	{
		[CompilerGenerated]
		get
		{
			return ayCNhXNFXlh;
		}
		[CompilerGenerated]
		set
		{
			ayCNhXNFXlh = value;
		}
	}

	public string MleftDisplay => $"{Mleft:F2}";

	public string MmidDisplay => ((Mmid <= 0.0) ? "" : "+") + $"{Mmid:F2}";

	public string MrightDisplay => $"{Mright:F2}";

	public string VmaxDisplay => $"{Vmax:F2}";

	public string NDisplay => $"{N:F2}";

	internal static bool AZZHFI6kwmiIf10t3oSI()
	{
		return AkrXgn6kh2dAw49VChHq == null;
	}
}
