using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class WindPressureZone
{
	[CompilerGenerated]
	private int B48NPRSgpff;

	[CompilerGenerated]
	private string zdJNPJeYHiB;

	[CompilerGenerated]
	private double sfQNPDxsA79;

	[CompilerGenerated]
	private double vwnNPbGPBL3;

	[CompilerGenerated]
	private double jVLNPvoNyVK;

	private static object K8PmTX6EuSDyvQrEGnKv;

	public int ZoneId
	{
		[CompilerGenerated]
		get
		{
			return B48NPRSgpff;
		}
		[CompilerGenerated]
		set
		{
			B48NPRSgpff = value;
		}
	}

	public string ZoneName
	{
		[CompilerGenerated]
		get
		{
			return zdJNPJeYHiB;
		}
		[CompilerGenerated]
		set
		{
			zdJNPJeYHiB = value;
		}
	}

	public double W0
	{
		[CompilerGenerated]
		get
		{
			return sfQNPDxsA79;
		}
		[CompilerGenerated]
		set
		{
			sfQNPDxsA79 = value;
		}
	}

	public double V0
	{
		[CompilerGenerated]
		get
		{
			return vwnNPbGPBL3;
		}
		[CompilerGenerated]
		set
		{
			vwnNPbGPBL3 = value;
		}
	}

	public double W3s10
	{
		[CompilerGenerated]
		get
		{
			return jVLNPvoNyVK;
		}
		[CompilerGenerated]
		set
		{
			jVLNPvoNyVK = value;
		}
	}

	public override string ToString()
	{
		return $"{ZoneName} — W₀ = {W0} kN/m²";
	}

	internal static bool vRF6PY6E1VGQblYWqAKJ()
	{
		return K8PmTX6EuSDyvQrEGnKv == null;
	}
}
