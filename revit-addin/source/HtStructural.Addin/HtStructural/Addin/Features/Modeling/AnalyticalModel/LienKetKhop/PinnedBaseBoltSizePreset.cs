using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBaseBoltSizePreset
{
	[CompilerGenerated]
	private string ppkxS7uQL7Z;

	[CompilerGenerated]
	private double bjHxSOasSU5;

	[CompilerGenerated]
	private double DmUxSq2LGnE;

	internal static object PFCL8p6NiCc3TfS7OJj7;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return ppkxS7uQL7Z;
		}
		[CompilerGenerated]
		set
		{
			ppkxS7uQL7Z = value;
		}
	}

	public double DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return bjHxSOasSU5;
		}
		[CompilerGenerated]
		set
		{
			bjHxSOasSU5 = value;
		}
	}

	public double AsaMm2
	{
		[CompilerGenerated]
		get
		{
			return DmUxSq2LGnE;
		}
		[CompilerGenerated]
		set
		{
			DmUxSq2LGnE = value;
		}
	}

	public string DisplayText => $"{Name} (Asa = {AsaMm2:0} mm²)";

	internal static bool IxDkLD6NevIpV79pSQTU()
	{
		return PFCL8p6NiCc3TfS7OJj7 == null;
	}
}
