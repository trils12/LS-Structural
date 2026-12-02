using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public class SpectrumPoint
{
	[CompilerGenerated]
	private double hcJxliSkmOl;

	[CompilerGenerated]
	private double oaWxleTyV3M;

	[CompilerGenerated]
	private double m4UxllT3tAR;

	private static object exaKve6CWZFYYvAdry8v;

	public double T
	{
		[CompilerGenerated]
		get
		{
			return hcJxliSkmOl;
		}
		[CompilerGenerated]
		set
		{
			hcJxliSkmOl = value;
		}
	}

	public double Se
	{
		[CompilerGenerated]
		get
		{
			return oaWxleTyV3M;
		}
		[CompilerGenerated]
		set
		{
			oaWxleTyV3M = value;
		}
	}

	public double Sd
	{
		[CompilerGenerated]
		get
		{
			return m4UxllT3tAR;
		}
		[CompilerGenerated]
		set
		{
			m4UxllT3tAR = value;
		}
	}

	public double Se_g => Se / 9.81;

	public double Sd_g => Sd / 9.81;

	internal static bool FEDatl6C83Flkc0TGmMw()
	{
		return exaKve6CWZFYYvAdry8v == null;
	}
}
